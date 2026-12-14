using AutoMapper;
using AutoMapper.QueryableExtensions;
using CommonServices.DbContexts;
using CommonServices.Extension;
using CommonServices.NpgDbEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.DTOs;
using Server.DTOs;
using Server.Models;
using Server.Models.MaterialModels;
using UBFBaseLibrary;
using UBFBaseLibrary.Enums;
using UBFBaseLibrary.Models;
using UBFCalculationLibrary;
using static System.Net.WebRequestMethods;

namespace Server.Services;

public class MaterialService
{
    private readonly NpgContext _npgContext;
    private readonly IMapper _mapper;

    public MaterialService(NpgContext npgContext, IMapper mapper)
    {
        _npgContext = npgContext;
        _mapper = mapper;
    }

    private async Task<List<MaterialChargeFurnace>> GetMaterialChargeFurnace(FurnaceDateFilter filter)
    {
        var query = _npgContext.Charges
            .Where(x => x.FurnanceNumber == filter.FurnanceNumber && x.Date >= filter.From && x.Date < filter.To)
            .AsQueryable();

        if (filter.ExcludedDates != null)
            query = query.Where(x => !filter.ExcludedDates.Contains(DateOnly.FromDateTime(x.Date.Date))).AsQueryable();

        var result = await query.GroupBy(x => x.MaterialCode)
            .Select(x => new MaterialChargeFurnace
            {
                Weight = x.Sum(s => s.Weight),
                MaterialId = x.Key,
            })
            .ToListAsync();

        return result;
    }

    public async Task<List<MaterialChargeFurnace>> GetMaterialCharge(FurnaceDateFilter filter)
    {
        var result = await GetMaterialChargeFurnace(filter);

        var materialIds = result
            .Select(x => x.MaterialId)
            .ToList();

        var materials = await _npgContext.Materials
            .Where(x => materialIds.Contains(x.Code))
            .ToListAsync();

        // --- ПОЛУЧАЕМ ОБЩУЮ МАССУ ЧУГУНА ДЛЯ РАСЧЁТА УДЕЛЬНОГО РАСХОДА

        var totalChugunWeight = await _npgContext.CastIronOutputs
           .Where(x => x.StartedAt >= filter.From
               && x.StoppedAt < filter.To
               && x.FurnanceNumber == filter.FurnanceNumber)
           .SumAsync(x => x.ChugunWeight);

        foreach (var item in result)
        {
            var material = materials.First(m => m.Code == item.MaterialId);

            // Основные данные материала должны заполняться
            // независимо от наличия химанализа
            item.MaterialName = material?.Name;

            item.MaterialType = material!.MaterialType;

            // Удельный расход, кг/т чугуна
            item.UdWeight = totalChugunWeight > 0 ? item.Weight / (double)totalChugunWeight : 0d;

            var quality = await GetMaterialQuality(
                filter.From,
                filter.To ?? DateTime.Now,
                item.MaterialId
            );

            item.Fe = quality.Fe;
            item.CaO = quality.CaO;
            item.SiO2 = quality.SiO2;
            item.Al2O3 = quality.Al2O3;
            item.MgO = quality.MgO ?? 0;
            item.S = quality.S;
            item.P = quality.P;
            item.Mn = quality.Mn;
            item.MnO = quality.MnO;
            item.TiO2 = quality.TiO2;
        }

        return result;
    }

    public async Task<UBF_ShihtaSummary> GetShihtaSummary(FurnaceDateFilter filter)
    {
        var charges = await GetMaterialChargeFurnace(filter);
        var shihta = await GetUbfShihta(filter, charges);

        var summary = new UBF_ShihtaSummary(shihta);
        return summary;
    }

    private async Task<UBF_Shihta> GetUbfShihta(FurnaceDateFilter filter, List<MaterialChargeFurnace> charges)
    {
        var materialIds = charges
            .Select(x => x.MaterialId)
            .ToList();

        var materials = await _npgContext.Materials
            .Where(x => materialIds.Contains(x.Code))
            .ToListAsync();

        var shihta = new UBF_Shihta();

        var chuguns = await _npgContext.CastIronOutputs
            .Where(x =>
                x.FurnanceNumber == filter.FurnanceNumber &&
                x.StartedAt >= filter.From &&
                x.StoppedAt < filter.To
            )
            .ToListAsync();
        var chugun = _mapper.Map<UBF_Chugun>(chuguns.GetAverage());

        foreach (var item in charges)
        {
            var material = materials.FirstOrDefault(m => m.Code == item.MaterialId);
            var quality = await GetMaterialQuality(filter.From, filter.To ?? DateTime.Now, item.MaterialId);

            if (material?.MaterialType == MaterialType.Fuel || material?.MaterialType == MaterialType.Ashes)
            {
                shihta.Koks.Add(new UBF_KoksComponent
                {
                    Massa = item.Weight / 1000.0,
                    Name = material?.Name,
                    Zola = 12.5,
                    Letuchie = 1,
                    Vlaga = 1,
                    Sera = 0.4,
                    ZolaCaO = quality.CaO.GetValueOrDefault(0) * 12.5,
                    ZolaSiO2 = quality.SiO2.GetValueOrDefault(0) * 12.5,
                    ZolaMgO = quality.MgO.GetValueOrDefault(0) * 12.5,
                    ZolaAl2O3 = quality.Al2O3.GetValueOrDefault(0) * 12.5,
                    ZolaFe = quality.Fe.GetValueOrDefault(0) * 12.5,
                });
            }
            else
            {
                shihta.Components.Add(new UBF_ShihtaComponent
                {
                    Type = GetUBFMaterialType(material?.MaterialType ?? MaterialType.MetalAdditives),
                    Massa = item.Weight / 1000.0,
                    Name = material?.Name,
                    Fe = quality.Fe.GetValueOrDefault(0),
                    CaO = quality.CaO.GetValueOrDefault(0),
                    SiO2 = quality.SiO2.GetValueOrDefault(0),
                    Al2O3 = quality.Al2O3.GetValueOrDefault(0),
                    MgO = quality.MgO.GetValueOrDefault(0),
                    S = quality.S.GetValueOrDefault(0),
                    P = quality.P.GetValueOrDefault(0),
                    MnO = quality.MnO.GetValueOrDefault(0),
                    TiO2 = quality.TiO2.GetValueOrDefault(0)
                });
            }
        }

        var power = 0.0;

        foreach (var component in shihta.Components)
        {
            power += UBF_Functions.GetTheorChugunMassa(component, chugun);
        }

        foreach (var component in shihta.Koks)
        {
            power += UBF_Functions.GetTheorChugunMassa(component, chugun);
        }

        foreach (var component in shihta.Components)
        {
            component.Rashod = component.Massa * 1000 / power;
        }

        foreach (var component in shihta.Koks)
        {
            component.Rashod = component.Massa * 1000 / power;
        }

        return shihta;
    }

    public async Task<ChargeQuality> GetMaterialQuality(DateTime startDate, DateTime endDate, int materialId)
    {
        var chargeQualities = await _npgContext.ChargeQualities
            .Where(x => x.MaterialCode == materialId && x.Date >= startDate && x.Date <= endDate)
            .ToListAsync();

        if (chargeQualities.Count == 0)
        {
            chargeQualities = await _npgContext.ChargeQualities
                .Where(x => x.MaterialCode == materialId && x.Date < startDate)
                .OrderByDescending(x => x.Date)
                .Take(10)
                .ToListAsync();
        }

        if (chargeQualities.Count == 0)
        {
            chargeQualities = await _npgContext.MaterialQualities
                .Where(x => x.MaterialCode == materialId && x.DateStart < startDate)
                .OrderByDescending(x => x.DateStart)
                .ProjectTo<ChargeQuality>(_mapper.ConfigurationProvider)
                .Take(1)
                .ToListAsync();
        }

        if (chargeQualities.Count == 0)
        {
            return null;
        }

        var averageQuality = _mapper.Map<ChargeQuality>(chargeQualities);
        return averageQuality;
    }

    private UBF_ShihtaComponentType GetUBFMaterialType(MaterialType type) => type switch
    {
        MaterialType.Agglomerate => UBF_ShihtaComponentType.Aglomerat,
        MaterialType.Pellets => UBF_ShihtaComponentType.Okatishi,
        MaterialType.Fluxes => UBF_ShihtaComponentType.Flux,
        _ => UBF_ShihtaComponentType.Metallodobavki
    };

    public async Task<BalanceDto> GetBalance(
        FurnaceDateFilter filter,
        string component)
    {
        var charges = await GetMaterialCharge(filter);

        var castIron = await _npgContext.CastIronOutputs
            .Where(x =>
                x.FurnanceNumber == filter.FurnanceNumber &&
                x.StartedAt >= filter.From &&
                x.StoppedAt < filter.To)
            .ToListAsync();

        var slag = await _npgContext.SlagOutputs
            .Where(x =>
                x.FurnanceNumber == filter.FurnanceNumber &&
                x.StartedAt >= filter.From &&
                x.StoppedAt < filter.To)
            .ToListAsync();

        var result = new BalanceDto();

        // -----------------------------
        // ПРИХОД ИЗ ШИХТЫ
        // -----------------------------
        foreach (var item in charges)
        {
            double content = component switch
            {
                "Fe" => item.Fe ?? 0d,
                "S" => item.S ?? 0d,
                "CaO" => item.CaO ?? 0d,
                _ => 0d
            };

            // кг компонента / т чугуна
            double chargeContribution = item.UdWeight * content / 100.0;

            result.Income.Add(new BalanceItemDto
            {
                MaterialName = item.MaterialName ?? "-",
                Value = chargeContribution
            });

            result.IncomeTotal += chargeContribution;
        }

        // -----------------------------
        // РАСХОД ТОЛЬКО С ЧУГУНОМ
        // -----------------------------

        double totalCastIron = castIron.Sum(x => x.ChugunWeight ?? 0d);

        double componentC = castIron.Average(x => x.C) ?? 0;
        double componentSi = castIron.Average(x => x.Si) ?? 0;
        double componentMn = castIron.Average(x => x.Mn) ?? 0;
        double componentS = castIron.Average(x => x.S) ?? 0;
        double componentP = castIron.Average(x => x.P) ?? 0;
        double componentCr = castIron.Average(x => x.Cr) ?? 0;
        double componentTi = castIron.Average(x => x.Ti) ?? 0;
        double componentV = castIron.Average(x => x.V) ?? 0;
        double componentNi = castIron.Average(x => x.Ni) ?? 0;
        double componentCu = castIron.Average(x => x.Cu) ?? 0;

        double contentPercent = component switch
        {
            "Fe" => Math.Max(
                0d,
                100d 
                - componentC 
                - componentSi 
                - componentMn 
                - componentS 
                - componentP 
                - componentCr 
                - componentTi 
                - componentV 
                - componentNi 
                - componentCu
            ),

            "S" => componentS,

            // В модели чугуна содержания CaO нет.
            // Поэтому на данном этапе расход CaO с чугуном = 0.
            "CaO" => 0d,

            _ => 0d
        };

        // не возвращать эту статью для CaO

        result.Expense.Add(new BalanceItemDto 
        {
            MaterialName = "Расход с чугуном",
            Value = contentPercent * 10
        });

        # region -- Расчет шлака

        var chugun = new UBF_Chugun
        {
            C = componentC,
            Si = componentSi,
            Mn = componentMn,
            S = componentS,
            P = componentP,
            Cr = componentCr,
            Ti = componentTi,
            V = componentV,
            Ni = componentNi,
            Cu = componentCu
        };

        var slagContent = new UBF_Slag
        {
            CaO = slag.Average(x => x.CaO) ?? 0,
            SiO2 = slag.Average(x => x.SiO2) ?? 0,
            Al2O3 = slag.Average(x => x.Al2O3) ?? 0,
            MgO = slag.Average(x => x.MgO) ?? 0,
            FeO = slag.Average(x => x.FeO) ?? 0,
            S = slag.Average(x => x.S) ?? 0,
            MnO = slag.Average(x => x.MnO) ?? 0,
            TiO2 = slag.Average(x => x.TiO2) ?? 0
        };

        var shihta = await GetUbfShihta(filter, charges);
        var shihtaSummury = new UBF_ShihtaSummary(shihta);

        var slagMode = new SlagMode
        {
            BaseChugun = chugun,
            BaseSlag = slagContent,
            BaseKoks = shihtaSummury.KoksAvg,
            BaseShihta = shihta.Components
        };
        slagMode.SetPartOfZhRM(shihta.Components);

        #endregion

        double FeOToFeFactor = 56.0 / 72.0;

        double? value = component switch
        {
            "CaO" => slagMode.MassOfOxSlagCaO,
            "S" => slagMode.MassOfOxSlagS,
            "Fe" => slagMode.MassOfOxSlagFeO * FeOToFeFactor,
            _ => null
        };

        if (value.HasValue)
        {
            result.Expense.Add(new BalanceItemDto
            {
                MaterialName = "Расход со шлаком",
                Value = value.Value
            });
        }

        result.ExpenseTotal = result.Expense.Sum(x => x.Value);

        return result;
    }
}
