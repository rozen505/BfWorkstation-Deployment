using CommonServices.DbContexts;
using CommonServices.NpgDbEntities;
using CommonServices.SqlServerDbEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommonServices.JobsServices
{
    public class OnceIn5MinutesJobService : AbstractJobService<OnceIn5MinutesJobService>
    {
        private const int MINUTE_INTERVAL = 5;

        private const int DAYS_BACK_TO_CHECK = -1;

        private readonly List<int> _parameters = new()
        {
            1, 2, 3, 4, 7, 8, 9, 12, 19, 20, 21, 22, 24, 25, 26, 27, 28, 31, 32, 33, 34, 35, 36, 15,
        };

        public OnceIn5MinutesJobService(NpgContext npgContext,
            SqlServerFantomContext fantomContext,
            SqlServerIntegratorContext integratorContext,
            ILogger<OnceIn5MinutesJobService> logger) : base(npgContext, fantomContext, integratorContext, logger) { }

        public async Task FetchAllFurnancesAsync(DateTime? fetchFrom = null, DateTime? fetchTo = null)
        {
            var furnances = await _npgContext.Furnances
                .AsNoTracking()
                .Select(x => x.FurnanceNumber)
                .ToListAsync();

            foreach (var furnanceNum in furnances)
            {
                try
                {
                    await FetchAllFurnancesFiveMinutes(furnanceNum, fetchFrom, fetchTo);
                    await FetchAllFurnancesOutput(furnanceNum, fetchFrom);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Ошибка обновления данных печи {furnanceNum}");
                }
            }
        }

        private async Task UpdateTest()
        {
            var stopDate = new DateTime(2024, 9, 1, 0, 0, 0);

            var furnances = await _npgContext.Furnances.
                Select(x => x.FurnanceNumber)
                .ToListAsync();

            foreach (var furnanceNum in furnances)
            {
                if (furnanceNum < 10) continue;

                for (DateTime ds = new(2024, 1, 1, 0, 0, 0); ds < stopDate; ds = ds.AddHours(1))
                {
                    var datas = await _integratorContext.AvgValuesPerHours
                            .AsNoTracking()
                            .Where(x => _parameters.Contains(x.ParameterCode)
                                && x.FurnanceID == furnanceNum
                                && x.Timer == ds)
                            .ToListAsync();

                    if (datas.Count == 0) continue;

                    for (int i = 0; i < 12; i++)
                    {
                        var currentDate = new DateTime(ds.Year, ds.Month, ds.Day, ds.Hour, i * 5, 0);

                        var exist = await _npgContext.AvgFurnancesData.AnyAsync(x => x.FurnanceID == furnanceNum && x.StartedAt == currentDate && x.Period == PeriodType.FiveMinutes);

                        if (exist) continue;

                        var npgData = GetAvgDataPerFurnance(datas, furnanceNum, currentDate, PeriodType.FiveMinutes);

                        await ValidateAddAvgDataPerFurnance(npgData);
                    }

                    _logger.LogInformation($"Данные за период {ds} по печи {furnanceNum} обработаны");

                    await _npgContext.SaveChangesAsync();
                }
            }
        }

        #region Output

        private async Task FetchAllFurnancesOutput(int furnanceNum, DateTime? fetchFrom = null)
        {
            var lastRecord = await _npgContext.AvgFurnancesData
                .AsNoTracking()
                .Where(x => x.FurnanceID == furnanceNum)
                .OrderByDescending(x => x.StartedAt)
                .FirstOrDefaultAsync(x => x.Period == PeriodType.Output);

            var furnanceOutputs = (await _npgContext.CastIronOutputs
                .AsNoTracking()
                .Where(x => x.FurnanceNumber == furnanceNum)
                .OrderBy(x => x.StartedAt)
                .ToListAsync())
                .SkipWhile(x => x.StartedAt <= (fetchFrom ?? (lastRecord != null
                    ? lastRecord.StartedAt
                    : DateTime.Today.AddDays(DAYS_BACK_TO_CHECK))))
                .ToList();

            var data = await _integratorContext.AvgValuesPerMinutes
                .AsNoTracking()
                .Where(x => x.FurnanceID == furnanceNum && x.Timer >= furnanceOutputs[0].StartedAt && x.Timer < furnanceOutputs.Last().StartedAt)
                .ToListAsync();

            for (var i = 0; i < furnanceOutputs.Count; i++)
            {
                if (i == furnanceOutputs.Count - 1) // Скип последней записи
                    continue;

                var npgData = FetchOutput(furnanceOutputs, data, furnanceNum, i);

                if (npgData != null)
                    await _npgContext.AvgFurnancesData.AddAsync(npgData);
            }

            await _npgContext.SaveChangesAsync();

            _logger.LogInformation($"Средние данные для {furnanceNum} печи по выпускам получены");
        }

        private AvgDataPerFurnance? FetchOutput(List<CastIronOutput> newOutputs, List<AvgValuesPerMinute> data, int furnanceNum, int i)
        {
            var currOutput = newOutputs[i];
            var nextOutput = newOutputs[i + 1];

            if (nextOutput.StartedAt - currOutput.StartedAt < TimeSpan.FromMinutes(1))
                return null;

            var furnanceData = data
                .Where(x => x.FurnanceID == furnanceNum
                    && x.Timer >= currOutput.StartedAt
                    && x.Timer < nextOutput.StartedAt
                    && _parameters.Contains(x.ParameterCode))
                .ToList();

            return GetAvgDataPerFurnance(furnanceData, furnanceNum, currOutput.StartedAt, PeriodType.Output);
        }

        #endregion

        #region Five Minutes

        private async Task FetchAllFurnancesFiveMinutes(int furnanceId, DateTime? fetchFrom = null, DateTime? fetchTo = null)
        {
            var now = DateTime.Now;

            var lastRecord = _npgContext.AvgFurnancesData
                .AsNoTracking()
                .Where(x => x.FurnanceID == furnanceId)
                .OrderByDescending(x => x.StartedAt)
                .FirstOrDefault();

            var fetchFromExact = fetchFrom?.RoundTime(MINUTE_INTERVAL) ?? lastRecord switch
            {
                var date when date == null || date.StartedAt - now >= TimeSpan.FromDays(1) => now.AddDays(DAYS_BACK_TO_CHECK).RoundTime(MINUTE_INTERVAL),
                _ => lastRecord.StartedAt.RoundTime(MINUTE_INTERVAL)
            };

            var data = await _integratorContext.AvgValuesPerMinutes
                .AsNoTracking()
                .Where(x => x.FurnanceID == furnanceId && x.Timer >= fetchFromExact && x.Timer <= now)
                .ToListAsync();

            var fetchToExact = fetchTo ?? data
                .OrderByDescending(x => x.Timer)
                .Select(x => x.Timer)
                .FirstOrDefault()
                .AddMinutes(-MINUTE_INTERVAL);

            var from = fetchFromExact;

            while (from < fetchToExact)
            {
                try
                {
                    await FetchIntervalAsync(from, furnanceId, data);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка получения данных");
                }

                from = from.AddMinutes(MINUTE_INTERVAL);
            }

            await _npgContext.SaveChangesAsync();

            _logger.LogInformation($"Средние данные для печи {furnanceId} получены");
        }

        private async Task FetchIntervalAsync(DateTime from, int furnanceId, List<AvgValuesPerMinute> src)
        {
            var to = from.AddMinutes(MINUTE_INTERVAL);

            var data = src
                .Where(x => x.FurnanceID == furnanceId && x.Timer >= from && x.Timer < to && _parameters.Contains(x.ParameterCode))
                .ToList();

            if (await _npgContext.AvgFurnancesData.AnyAsync(x => x.FurnanceID == furnanceId && x.StartedAt == from && x.Period == PeriodType.FiveMinutes))
                return;

            var npgData = GetAvgDataPerFurnance(data, furnanceId, from, PeriodType.FiveMinutes);

            await ValidateAddAvgDataPerFurnance(npgData);
        }

        #endregion

        private async Task ValidateAddAvgDataPerFurnance(AvgDataPerFurnance data)
        {
            if (data.CommonPresDiff == null
                && data.CoulterGas1Temp == null
                && data.CoulterGas2Temp == null
                && data.CoulterGas3Temp == null
                && data.CoulterGas4Temp == null
                && data.CoulterGasPres == null
                && data.CoulterGasOutput == null
                && data.CoulterGasCO == null
                && data.CoulterGasCO2 == null
                && data.CoulterGasH2 == null
                && data.HotBlastRashod == null
                && data.HotBlastTemp == null
                && data.HotBlastSteamFlow == null
                && data.HotBlastO2 == null
                && data.HotBlastPres == null
                && data.NaturalGasFlow == null
                && data.FillLevelEast == null
                && data.FillLevelWest == null
                && data.PeripheralGas1Temp == null
                && data.PeripheralGas2Temp == null
                && data.PeripheralGas3Temp == null
                && data.PeripheralGas4Temp == null
                && data.PeripheralGas5Temp == null
                && data.PeripheralGas6Temp == null)
                return;

            await _npgContext.AvgFurnancesData.AddAsync(data);
        }

        private AvgDataPerFurnance GetAvgDataPerFurnance<T>(List<T> data, int furnaceId, DateTime startedAt, PeriodType periodType) where T : IAvgValues
        {
            /* 1 - Расход холодного дутья
              * 2  Давление горячего дутья
              * 3  Температура горячего дутья
              * 4  Расход природного газа
              * 7  Содержание кислорода в дутье
              * 8  Расход пара на увлажнение
              * 9  Перепад давлений общий
              * 12  Давление колошникового газа
              * 19  Температура колошникового газа 1
              * 20  Температура колошникового газа 2
              * 21  Температура колошникового газа 3
              * 22  Температура колошникового газа 4
              * 24  Уровень засыпи (запад)
              * 25  Уровень засыпи (восток)
              * 26  Содержание CO в колошниковом газе
              * 27  Содержание CO2 в колошниковом газе
              * 28  Содержание H2 в колошниковом газе
              * 31  Температура периферийных газов 1
              * 32  Температура периферийных газов 2
              * 33  Температура периферийных газов 3
              * 34  Температура периферийных газов 4
              * 35  Температура периферийных газов 5
              * 36  Температура периферийных газов 6
              * 15  Выход колошникового газа
            */

            return new AvgDataPerFurnance
            {
                FurnanceID = furnaceId,
                StartedAt = startedAt,
                Period = periodType,
                CommonPresDiff = data.GetAvgParameterValue(9),
                CoulterGas1Temp = data.GetAvgParameterValue(19),
                CoulterGas2Temp = data.GetAvgParameterValue(20),
                CoulterGas3Temp = data.GetAvgParameterValue(21),
                CoulterGas4Temp = data.GetAvgParameterValue(22),
                CoulterGasPres = data.GetAvgParameterValue(12),
                CoulterGasOutput = data.GetAvgParameterValue(15),
                CoulterGasCO = data.GetAvgParameterValue(26),
                CoulterGasCO2 = data.GetAvgParameterValue(27),
                CoulterGasH2 = data.GetAvgParameterValue(28),
                // Hot blast
                HotBlastRashod = data.GetAvgParameterValue(1),
                HotBlastTemp = data.GetAvgParameterValue(3),
                HotBlastSteamFlow = data.GetAvgParameterValue(8),
                HotBlastO2 = data.GetAvgParameterValue(7),
                HotBlastPres = data.GetAvgParameterValue(2),
                NaturalGasFlow = data.GetAvgParameterValue(4),
                //
                FillLevelEast = data.GetAvgParameterValue(25),
                FillLevelWest = data.GetAvgParameterValue(24),
                PeripheralGas1Temp = data.GetAvgParameterValue(31),
                PeripheralGas2Temp = data.GetAvgParameterValue(32),
                PeripheralGas3Temp = data.GetAvgParameterValue(33),
                PeripheralGas4Temp = data.GetAvgParameterValue(34),
                PeripheralGas5Temp = data.GetAvgParameterValue(35),
                PeripheralGas6Temp = data.GetAvgParameterValue(36),
            };
        }
    }
}
