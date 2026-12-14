using CommonServices.DbContexts;
using Microsoft.Extensions.Logging;

namespace CommonServices.JobsServices
{
    public abstract class AbstractJobService<T>
    {
        protected readonly NpgContext _npgContext;
        protected readonly SqlServerFantomContext _fantomContext;
        protected readonly SqlServerIntegratorContext _integratorContext;
        protected readonly ILogger<T> _logger;

        public AbstractJobService(NpgContext npgContext, SqlServerFantomContext fantomContext, SqlServerIntegratorContext integratorContext, ILogger<T> logger)
        {
            _npgContext = npgContext;
            _fantomContext = fantomContext;
            _integratorContext = integratorContext;
            _logger = logger;
        }
    }
}
