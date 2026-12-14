using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Buffers.Text;
using UBFBaseLibrary.Models;

namespace CommonServices.JobsServices
{
    public class HourlyJobService : AbstractJobService<HourlyJobService>
    {
        public HourlyJobService(NpgContext npgContext,
            SqlServerFantomContext fantomContext,
            SqlServerIntegratorContext integratorContext,
            ILogger<HourlyJobService> logger) : base(npgContext, fantomContext, integratorContext, logger) { }


        public async Task UpdateDbDataAsync(DateTime? fetchFrom = null, DateTime? fetchTo = null)
        {
            if (fetchFrom >= DateTime.Now)
                return;

            var now = DateTime.Today;
            var yesterday = DateTime.Today.AddDays(-1);
            var tommorow = DateTime.Today.AddDays(1);

            var dateStart = fetchFrom?.ToString("yyyy-MM-dd") ?? yesterday.ToString("yyyy-MM-dd");
            var dateEnd = fetchTo?.ToString("yyyy-MM-dd") ?? now.ToString("yyyy-MM-dd");

            _logger.LogInformation("Контексты созданы");

            var furnances = await GetFurnances();

            _logger.LogInformation("Печи добавлены");

            try
            {
                await UpdateCokeQualityAsync(fetchFrom ?? yesterday, fetchTo ?? tommorow);
                await UpdateChargeQualityAsync(dateStart, dateEnd);

                foreach (var furnance in furnances)
                {
                    await UpdateCastIronAsync(dateStart, dateEnd, furnance);
                    await UpdateSlagAsync(dateStart, dateEnd, furnance);
                    await UpdateChargeAsync(dateStart, dateEnd, furnance);

                    await UpdateVipuskInfoAsync(dateStart, dateEnd, furnance);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            await _npgContext.SaveChangesAsync();
            _logger.LogInformation($"Данные сохранены");
        }

        /// <summary>
        /// Обновить химические анализы шихтовых материалов
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        private async Task UpdateChargeQualityAsync(string from, string to)
        {
            _logger.LogInformation($"Начато обновление хим. состава шихты c {from} по {to}");

            var chargeQualityData = await _fantomContext.ChargeQualities
                .FromSqlRaw($"exec [dbo].SEL_ShihtaQuality_UGTU @DateBeg = '{from}', @DateEnd = '{to}', @type = 1")
                .ToListAsync();

            var newChargeQualities = chargeQualityData
                .Where(x => !_npgContext.ChargeQualities.Any(xx => x.Date == xx.Date
                    && x.MaterialCode == xx.MaterialCode
                    && x.Fe == xx.Fe
                    && x.CaO == xx.CaO
                    && x.SiO2 == xx.SiO2
                    && x.Al2O3 == xx.Al2O3
                    && x.MgO == xx.MgO))
                .Select(x => new ChargeQuality
                {
                    Date = x.Date,
                    MaterialCode = x.MaterialCode,
                    Fe = x.Fe,
                    FeO = x.FeO,
                    S = x.S,
                    SiO2 = x.SiO2,
                    CaO = x.CaO,
                    MgO = x.MgO,
                    Al2O3 = x.Al2O3,
                    TiO2 = x.TiO2,
                    Osn = x.Osn,
                    P = x.P,
                    Zn = x.Zn,
                    Cr = x.Cr,
                    CaF2 = x.CaF2,
                    MnO = x.MnO,
                    Mn = x.Mn,
                    H2O = x.H2O,
                    P_15 = x.P_15,
                    P_10_15 = x.P_10_15,
                    P_5_10 = x.P_5_10,
                    P_0_5 = x.P_0_5
                });

            await _npgContext.ChargeQualities.AddRangeAsync(newChargeQualities);

            _logger.LogInformation($"Данные по качеству шихты c {from} по {to} обновлены");
        }

        /// <summary>
        /// Обновить химические анализы кокса
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        private async Task UpdateCokeQualityAsync(DateTime from, DateTime to)
        {
            _logger.LogInformation($"Начато обновление хим. состава кокса c {from} по {to}");

            var cokeMaterialIds = new int[] { 31, 201, 300, 302 };

            var cokeQualityData = await _fantomContext.AnShihtaAvgs
                .Where(x => x.DateSh >= from && x.DateSh <= to)
                .Where(x => cokeMaterialIds.Contains(x.MaterialCode))
                .ToListAsync();

            var newChargeQualities = cokeQualityData
                .Where(x => !_npgContext.ChargeQualities.Any(xx => x.DateSh.AddHours((x.Smena - 1) * 8) == xx.Date
                    && x.MaterialCode == xx.MaterialCode))
                .Select(x => new ChargeQuality
                {
                    Date = x.DateSh.AddHours((x.Smena - 1) * 8),
                    MaterialCode = x.MaterialCode,
                    Fe = x.Fe,
                    S = x.S,
                    SiO2 = x.SiO2,
                    CaO = x.CaO,
                    MgO = x.MgO,
                    Al2O3 = x.Al2O3,
                    TiO2 = x.TiO2,
                    Cr = x.Cr,
                    C = x.C,
                    MnO = x.MnO,
                    Mn = x.Mn,
                    H2O = x.H2O,
                    Letuch = x.Letuch,
                    Zola = x.Zola
                });

            await _npgContext.ChargeQualities.AddRangeAsync(newChargeQualities);
            await _npgContext.SaveChangesAsync();

            _logger.LogInformation($"Данные по качеству кокса c {from} по {to} обновлены");
        }

        private async Task UpdateChargeAsync(string from, string now, Furnance furnance)
        {
            var chargeData = await _fantomContext.Charges
                .FromSqlRaw($"exec [dbo].SEL_SHihtaASUTP_UGTU @DateBeg = '{from}', @DateEnd = '{now}', @NPech = {furnance.FurnanceNumber}")
                .ToListAsync();

            var newCharges = chargeData
                .Where(x => !_npgContext.Charges.Any(xx => x.Date == xx.Date && x.FurnanceNumber == xx.FurnanceNumber && x.MaterialCode == xx.MaterialCode))
                .Select(x => new Charge
                {
                    Date = x.Date,
                    FurnanceNumber = x.FurnanceNumber,
                    MaterialCode = x.MaterialCode,
                    Weight = x.Weight
                });

            await _npgContext.Charges.AddRangeAsync(newCharges);

            _logger.LogInformation($"Данные по шихте для печи {furnance.FurnanceNumber} загружены");
        }

        private async Task UpdateSlagAsync(string yesterday, string now, Furnance furnance)
        {
            var slagData = (await _fantomContext.SlagOutputViews
                        .FromSqlRaw($"exec [dbo].[ARM_DOC_H1_H2_WEB] @DateBeg = '{yesterday}', @DateEnd = '{now}', @NPech = {furnance.FurnanceNumber}, @type = 0")
                        .ToListAsync())
                        .Where(x => x.StoppedAt != null)
                        .ToList();

            foreach (var output in slagData)
            {
                var existSlag = await _npgContext.SlagOutputs.FirstOrDefaultAsync(x => x.OutputNumber == output.OutputNumber && x.StartedAt == output.StartedAt);

                if (existSlag != null)
                {
                    existSlag.StoppedAt = output.StoppedAt!.Value;
                    existSlag.S = UBF_Extensions.NullIfNil(output.S);
                    existSlag.SiO2 = UBF_Extensions.NullIfNil(output.SiO2);
                    existSlag.TiO2 = output.TiO2;
                    existSlag.Al2O3 = UBF_Extensions.NullIfNil(output.Al2O3);
                    existSlag.CaO = UBF_Extensions.NullIfNil(output.CaO);
                    existSlag.FeO = UBF_Extensions.NullIfNil(output.FeO);
                    existSlag.K2O = output.K2O;
                    existSlag.MgO = UBF_Extensions.NullIfNil(output.MgO);
                    existSlag.MnO = UBF_Extensions.NullIfNil(output.MnO);
                    existSlag.NaO = output.NaO;
                    existSlag.Base1 = output.Base1;
                    existSlag.Base2 = output.Base2;
                    existSlag.Base3 = output.Base3;
                    existSlag.TiO2_Ti = output.TiO2_Ti;
                    existSlag.NaO_And_K2O = output.NaO_And_K2O;

                    _npgContext.SlagOutputs.Update(existSlag);

                }
                else
                {
                    var npgModel = new SlagOutput
                    {
                        FurnanceNumber = output.FurnanceNumber,
                        OutputNumber = output.OutputNumber,
                        StartedAt = output.StartedAt,
                        StoppedAt = output.StoppedAt!.Value,
                        S = UBF_Extensions.NullIfNil(output.S),
                        SiO2 = UBF_Extensions.NullIfNil(output.SiO2),
                        TiO2 = output.TiO2,
                        Al2O3 = UBF_Extensions.NullIfNil(output.Al2O3),
                        CaO = UBF_Extensions.NullIfNil(output.CaO),
                        FeO = UBF_Extensions.NullIfNil(output.FeO),
                        K2O = output.K2O,
                        MgO = UBF_Extensions.NullIfNil(output.MgO),
                        MnO = UBF_Extensions.NullIfNil(output.MnO),
                        NaO = output.NaO,
                        Base1 = output.Base1,
                        Base2 = output.Base2,
                        Base3 = output.Base3,
                        TiO2_Ti = output.TiO2_Ti,
                        NaO_And_K2O = output.NaO_And_K2O
                    };

                    await _npgContext.SlagOutputs.AddAsync(npgModel);
                }
            }

            await _npgContext.SaveChangesAsync();

            _logger.LogInformation($"Данные по шлаку для печи {furnance.FurnanceNumber} загружены");
        }

        /// <summary>
        /// Обновление информации по выпускам: масса чугуна, т и масса шлака, т
        /// </summary>
        /// <param name="dateBeg"></param>
        /// <param name="dateEnd"></param>
        /// <param name="furnance"></param>
        /// <returns></returns>
        private async Task UpdateVipuskInfoAsync(string dateBeg, string dateEnd, Furnance furnance)
        {
            var vipuskDatas = (await _fantomContext.VipuskInfoViews
                        .FromSqlRaw($"exec [dbo].[WEB_Vipusk_SEL] @DateBeg = '{dateBeg}', @DateEnd = '{dateEnd}', @NPech = {furnance.FurnanceNumber}, @type = 2")
                        .ToListAsync())
                        .Where(x => x.StoppedAt != null)
                        .ToList();

            foreach (var vipusk in vipuskDatas)
            {
                if (vipusk.ChugunWeight != null)
                {
                    var castIron = await _npgContext.CastIronOutputs
                        .FirstOrDefaultAsync(x => x.StartedAt == vipusk.StartedAt
                            && x.FurnanceNumber == furnance.FurnanceNumber 
                            && x.OutputNumber == vipusk.OutputNumber);

                    if (castIron != null)
                    {
                        castIron.ChugunWeight = Convert.ToDouble(vipusk.ChugunWeight.GetValueOrDefault(0));

                        _npgContext.CastIronOutputs.Update(castIron);
                    }
                }

                if (vipusk.SlagWeight != null)
                {
                    var slag = await _npgContext.SlagOutputs
                        .FirstOrDefaultAsync(x => x.StartedAt == vipusk.StartedAt
                            && x.FurnanceNumber == furnance.FurnanceNumber 
                            && x.OutputNumber == vipusk.OutputNumber);

                    if (slag != null)
                    {
                        slag.SlagWeight = Convert.ToDouble(vipusk.SlagWeight.GetValueOrDefault(0));

                        _npgContext.SlagOutputs.Update(slag);
                    }
                }

                await _npgContext.SaveChangesAsync();
            }
        }

        private async Task UpdateCastIronAsync(string dateBeg, string dateEnd, Furnance furnance)
        {
            var castIronData = (await _fantomContext.CastIronOutputViews
                        .FromSqlRaw($"exec [dbo].[ARM_DOC_H1_H2_WEB] @DateBeg = '{dateBeg}', @DateEnd = '{dateEnd}', @NPech = {furnance.FurnanceNumber}, @type = 1")
                        .ToListAsync())
                        .Where(x => x.StoppedAt != null)
                        .ToList();

            foreach (var output in castIronData)
            {
                var exist = await _npgContext.CastIronOutputs.FirstOrDefaultAsync(x => x.OutputNumber == output.OutputNumber && x.StartedAt == output.StartedAt);

                if (exist != null)
                {
                    if (exist.Si == null)
                    {
                        var ii = 0;
                    }

                    exist.StoppedAt = output.StoppedAt!.Value;
                    exist.Si = UBF_Extensions.NullIfNil(output.Si);
                    exist.Mn = UBF_Extensions.NullIfNil(output.Mn);
                    exist.S = UBF_Extensions.NullIfNil(output.S);
                    exist.P = UBF_Extensions.NullIfNil(output.P);
                    exist.C = UBF_Extensions.NullIfNil(output.C);
                    exist.Cr = output.Cr;
                    exist.Ti = UBF_Extensions.NullIfNil(output.Ti);
                    exist.V = output.V;
                    exist.Ni = output.Ni;
                    exist.Cu = output.Cu;

                    _npgContext.CastIronOutputs.Update(exist);
                }
                else
                {
                    var npgModel = new CastIronOutput
                    {
                        FurnanceNumber = output.FurnanceNumber,
                        OutputNumber = output.OutputNumber,
                        StartedAt = output.StartedAt,
                        StoppedAt = output.StoppedAt!.Value,
                        Si = UBF_Extensions.NullIfNil(output.Si),
                        Mn = UBF_Extensions.NullIfNil(output.Mn),
                        S = UBF_Extensions.NullIfNil(output.S),
                        P = UBF_Extensions.NullIfNil(output.P),
                        C = UBF_Extensions.NullIfNil(output.C),
                        Cr = output.Cr,
                        Ti = UBF_Extensions.NullIfNil(output.Ti),
                        V = output.V,
                        Ni = output.Ni,
                        Cu = output.Cu
                    };

                    await _npgContext.CastIronOutputs.AddAsync(npgModel);
                }
            }

            await _npgContext.SaveChangesAsync();

            _logger.LogInformation($"Данные по чугуну для печи {furnance.FurnanceNumber} загружены");
        }

        private async Task<IEnumerable<Furnance>> GetFurnances()
        {
            IEnumerable<Furnance> furnances = new List<Furnance>();

            try
            {
                furnances = await _npgContext.Furnances.AnyAsync()
                    ? await _npgContext.Furnances.ToListAsync()
                    : (await _fantomContext.Furnances.ToListAsync())
                        .Select(x => new Furnance
                        {
                            FurnanceName = x.FurnanceName,
                            FurnanceNumber = x.FurnanceNumber,
                            UnitNumber = x.UnitNumber,
                            UnitNumberFe = x.UnitNumberFe,
                            Resource = x.Resource
                        });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            if (!await _npgContext.Furnances.AnyAsync())
                await _npgContext.Furnances.AddRangeAsync(furnances);

            _logger.LogInformation("Печи получены");

            return furnances;
        }
    }
}
