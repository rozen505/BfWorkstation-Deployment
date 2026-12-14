using CommonServices.DbContexts;
using CommonServices.JobsServices;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CommonServices.Jobs
{
    public class Hourly : AbstractJob
    {
        public static readonly JobKey Key = new("Hourly");

        private readonly HourlyJobService _hourlyJobService;

        public Hourly(ILogger<HourlyJobService> logger, NpgContext npgContext) : base(npgContext)
        {
            _hourlyJobService = new(_npgContext, _fantomContext, _integratorContext, logger);
        }

        public override async Task Execute(IJobExecutionContext context)
        {
            if (_isBusy)
                return;

            _isBusy = true;
            try
            {
                await _hourlyJobService.UpdateDbDataAsync();
            }
            finally
            {
                _isBusy = false;
            }
        }
    }
}
