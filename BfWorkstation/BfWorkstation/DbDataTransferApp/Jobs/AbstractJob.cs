using CommonServices.DbContexts;
using Quartz;

namespace CommonServices.Jobs;

public abstract class AbstractJob : IJob
{
    protected NpgContext _npgContext;
    
    protected SqlServerFantomContext _fantomContext = new();

    protected SqlServerIntegratorContext _integratorContext = new();

    protected static bool _isBusy = false;

    public AbstractJob(NpgContext npgContext)
    {
        _npgContext = npgContext;
    }

    public abstract Task Execute(IJobExecutionContext context);
}
