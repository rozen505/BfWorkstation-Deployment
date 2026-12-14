using CommonServices.DbContexts;
using CommonServices.JobsServices;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CommonServices.Jobs
{
    public class OnceIn5Minutes : AbstractJob
    {
        public static readonly JobKey Key = new("OnceIn5Minutes");

        private readonly OnceIn5MinutesJobService _in5MinutesJobService;

        public OnceIn5Minutes(ILogger<OnceIn5MinutesJobService> logger, NpgContext npgContext) : base(npgContext)
        {
            _in5MinutesJobService = new(_npgContext, _fantomContext, _integratorContext, logger);
        }

        public override async Task Execute(IJobExecutionContext context)
        {
            if (_isBusy)
                return;

            _isBusy = true;
            try
            {
                await _in5MinutesJobService.FetchAllFurnancesAsync();
            }
            finally
            {
                _isBusy = false;
            }
        }
    }
}
