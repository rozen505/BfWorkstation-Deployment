using CommonServices.Models.Charges;
using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;

namespace CommonServices.Services;

public class ChargeService
{
    public SegmentMaterials CalculateSegmentMaterials(
        IReadOnlyCollection<Charge> charges,
        IReadOnlyCollection<Material> materials,
        IReadOnlyCollection<ChargeQuality> chargeQualities,
        IReadOnlyCollection<MaterialQuality> materialQualities)
    {
        var segment = new SegmentMaterials();

        foreach (var charge in charges)
        {
            var material = materials.FirstOrDefault(x => x.Code == charge.MaterialCode);
            if (material == null || !IsIncludedInSiPrediction(material))
            {
                continue;
            }

            // Предпочитаем оперативный анализ материала на дату загрузки,
            // при его отсутствии берём ближайший доступный паспортный состав.
            var quality = ResolveQuality(charge, chargeQualities, materialQualities);
            if (quality == null)
            {
                continue;
            }

            // Содержание хранится в процентах, поэтому масса компонента = расход * % / 100.
            var factor = charge.Weight / 100.0;

            string materialType = material.MaterialType switch
            {
                MaterialType.Pellets => "Pellets",
                MaterialType.Agglomerate => "Sinter",
                MaterialType.Fuel => "Coke",
                _ => "Others"
            };

            var FeMass = factor * quality.Fe;
            var CaOMass = factor * quality.CaO;
            var SiO2Mass = factor * quality.SiO2;
            var Al2O3Mass = factor * quality.Al2O3;
            var MgOMass = factor * quality.MgO;

            segment.Add(materialType, charge.Weight, FeMass, CaOMass, SiO2Mass, Al2O3Mass, MgOMass);

            //Console.WriteLine($"{charge.Date};{charge.Weight};{charge.MaterialCode};{factor * (quality.CaO ?? 0)};{factor * (quality.SiO2 ?? 0)}");
        }

        return segment;
    }

    #region -- Расчет подач

    public List<ReleaseCharge> CalculateBurdenReleases(
        List<Charge> charges,
        IReadOnlyCollection<Material> materials,
        IReadOnlyCollection<ChargeQuality> chargeQualities,
        IReadOnlyCollection<MaterialQuality> materialQualities)
    {
        if (charges == null || charges.Count == 0)
            return [];

        var ordered = charges
            .OrderBy(x => x.Date)
            .ToList();

        var cokeEvents = BuildCokeEvents(ordered);

        if (cokeEvents.Count < 4)
            return [];

        var halfSegments = BuildHalfSegments(ordered, cokeEvents);

        var releases = BuildFullReleases(
            halfSegments,
            materials,
            chargeQualities,
            materialQualities);

        return releases;
    }

    private List<List<Charge>> BuildCokeEvents(List<Charge> charges)
    {
        var result = new List<List<Charge>>();
        List<Charge>? current = null;

        foreach (var c in charges)
        {
            if (IsCoke(c))
            {
                current ??= new List<Charge>();
                current.Add(c);
            }
            else
            {
                if (current != null)
                {
                    result.Add(current);
                    current = null;
                }
            }
        }

        if (current != null)
            result.Add(current);

        return result;
    }

    private List<(DateTime Start, DateTime End, List<Charge> Charges)> BuildHalfSegments(
        List<Charge> charges,
        List<List<Charge>> cokeEvents)
    {
        var halves = new List<(DateTime, DateTime, List<Charge>)>();

        for (int i = 0; i < cokeEvents.Count - 1; i++)
        {
            var start = cokeEvents[i].First().Date;
            var end = cokeEvents[i + 1].First().Date;

            var segmentCharges = charges
                .Where(x => x.Date >= start && x.Date < end)
                .ToList();

            if (segmentCharges.Any())
            {
                halves.Add((start, end, segmentCharges));
            }
        }

        return halves;
    }

    private List<ReleaseCharge> BuildFullReleases(
        List<(DateTime Start, DateTime End, List<Charge> Charges)> halves,
        IReadOnlyCollection<Material> materials,
        IReadOnlyCollection<ChargeQuality> chargeQualities,
        IReadOnlyCollection<MaterialQuality> materialQualities,
        int cokeWindowSize = 5)
    {
        var result = new List<ReleaseCharge>();

        if (halves == null || halves.Count < cokeWindowSize)
            return result;

        for (int i = 0; i + cokeWindowSize - 1 < halves.Count; i += cokeWindowSize)
        {
            var window = halves
                .Skip(i)
                .Take(cokeWindowSize)
                .ToList();

            if (window.Count < cokeWindowSize)
                break;

            var merged = window
                .SelectMany(x => x.Charges)
                .ToList();

            if (merged.Count == 0)
                continue;

            var masses = CalculateSegmentMaterials(
                merged,
                materials,
                chargeQualities,
                materialQualities);

            if (!masses.HasAnyMass)
                continue;

            var dateBeg = window.First().Start;
            var dateEnd = window.Last().End;

            if (dateEnd <= dateBeg)
                continue;

            result.Add(new ReleaseCharge
            {
                FurnaceId = merged.First().FurnanceNumber,
                DateBeg = dateBeg,
                DateEnd = dateEnd,
                SegmentMaterials = masses
            });
        }

        return result;
    }

    private static bool IsCoke(Charge charge)
    {
        return charge.Material?.MaterialType == MaterialType.Fuel;
    }

    #endregion

    private static bool IsIncludedInSiPrediction(Material material)
    {
        return material.MaterialType is MaterialType.Agglomerate
            or MaterialType.Pellets
            or MaterialType.Fluxes
            or MaterialType.MetalAdditives
            or MaterialType.IronOreMaterials
            or MaterialType.Fuel;
    }

    private static MaterialChemistry? ResolveQuality(
        Charge charge,
        IReadOnlyCollection<ChargeQuality> chargeQualities,
        IReadOnlyCollection<MaterialQuality> materialQualities)
    {
        var fromDate = charge.Date.AddHours(-12);

        var chargeQuality = chargeQualities
            .Where(x => x.MaterialCode == charge.MaterialCode &&
                        x.Date <= charge.Date &&
                        x.Date >= fromDate)
            .OrderByDescending(x => x.Date)
            .ToList();

        if (chargeQuality.Count < 3)
        {
            chargeQuality = chargeQualities
                .Where(x => x.MaterialCode == charge.MaterialCode &&
                            x.Date <= charge.Date)
                .OrderByDescending(x => x.Date)
                .Take(3)
                .ToList();
        }

        if (chargeQuality.Count > 0)
        {
            return new MaterialChemistry
            {
                Fe = chargeQuality.Average(x => x.Fe) ?? 0,
                CaO = chargeQuality.Average(x => x.CaO) ?? 0,
                SiO2 = chargeQuality.Average(x => x.SiO2) ?? 0,
                Al2O3 = chargeQuality.Average(x => x.Al2O3) ?? 0,
                MgO = chargeQuality.Average(x => x.MgO) ?? 0
            };
        }

        var materialQuality = materialQualities
            .OrderByDescending(x => x.DateStart)
            .FirstOrDefault(x => x.MaterialCode == charge.MaterialCode && x.DateStart <= charge.Date);

        return materialQuality == null
            ? null
            : new MaterialChemistry
            {
                Fe = materialQuality.Fe,
                CaO = materialQuality.CaO ?? 0,
                SiO2 = materialQuality.SiO2 ?? 0,
                Al2O3 = materialQuality.Al2O3 ?? 0,
                MgO = materialQuality.MgO ?? 0
            };
    }

    public double GetBulkDensity(Material material)
    {
        return material.MaterialType switch
        {
            MaterialType.Agglomerate => 1.7,
            MaterialType.Fuel => 0.47,
            _ => 2.1
        };
    }

    public double GetFurnaceVolume(Furnance furnace)
    {
        return 0.85 * furnace.VPol;
    }
}
