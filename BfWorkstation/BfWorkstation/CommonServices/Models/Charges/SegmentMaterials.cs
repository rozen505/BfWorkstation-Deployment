using System.Numerics;

namespace CommonServices.Models.Charges;

public class SegmentMaterials
{
    public List<SegmentMasses> Masses { get; set; } = new()
    {
        new SegmentMasses { MaterialType = "Sinter" },
        new SegmentMasses { MaterialType = "Pellets" },
        new SegmentMasses { MaterialType = "Coke" },
        new SegmentMasses { MaterialType = "Others" },
    };

    public bool HasAnyMass => Masses.Any(x => x.HasAnyMass);

    public void Add(string materialType, 
        double mass,
        double FeMass,
        double CaOMass,
        double SiO2Mass,
        double Al2O3Mass,
        double MgOMass)
    {

        var masses = Masses.FirstOrDefault(x => x.MaterialType == materialType)
            ?? Masses.First(x => x.MaterialType == "Others");

        masses.Mass += mass;
        masses.FeMass += FeMass;
        masses.CaOMass += CaOMass;
        masses.SiO2Mass += SiO2Mass;
        masses.Al2O3Mass += Al2O3Mass;
        masses.MgOMass += MgOMass;
    }
}