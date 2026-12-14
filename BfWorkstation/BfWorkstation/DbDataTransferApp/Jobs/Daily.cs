using CommonServices.DbContexts;
using CommonServices.JobsServices;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CommonServices.Jobs
{
    public class Daily : AbstractJob
    {
        public static readonly JobKey Key = new("Daily");

        private readonly DailyJobService _dailyJobService;

        public Daily(ILogger<DailyJobService> logger, NpgContext npgContext) : base(npgContext)
        {
            _dailyJobService = new(_npgContext, _fantomContext, _integratorContext, logger);
        }

        public override async Task Execute(IJobExecutionContext context)
        {
            await _dailyJobService.CheckMaterials();
        }
    }
}
