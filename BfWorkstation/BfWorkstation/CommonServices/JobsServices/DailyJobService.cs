using CommonServices.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommonServices.JobsServices
{
    public class DailyJobService : AbstractJobService<DailyJobService>
    {
        public DailyJobService(NpgContext npgContext,
            SqlServerFantomContext fantomContext,
            SqlServerIntegratorContext integratorContext,
            ILogger<DailyJobService> logger) : base(npgContext, fantomContext, integratorContext, logger) { }

        public async Task CheckMaterials()
        {
            await DeleteUnnecessaryAsync();
            await AddNewAsync();
        }

        private async Task DeleteUnnecessaryAsync()
        {
            var srcMaterials = await _fantomContext.Materials.ToListAsync();
            var actualMaterials = await _npgContext.Materials.ToListAsync();

            var oddMaterials = actualMaterials.Where(x => !srcMaterials.Any(xx => xx.Code == x.Code));

            _npgContext.Materials.RemoveRange(oddMaterials);
            await _npgContext.SaveChangesAsync();

            _logger.LogInformation("Лишние материалы удалены");
        }

        private async Task AddNewAsync()
        {
            var srcMaterials = await _fantomContext.Materials.ToListAsync();
            var actualMaterials = await _npgContext.Materials.ToListAsync();

            var newMaterials = srcMaterials.Where(x => !actualMaterials.Any(xx => xx.Code == x.Code));

            var newNpgMatrerials = newMaterials.Select(x => new NpgDbEntities.Material
            {
                Code = x.Code,
                Name = x.Name,
                MaterialType = x.MaterialType
            });

            await _npgContext.Materials.AddRangeAsync(newNpgMatrerials);
            await _npgContext.SaveChangesAsync();

            _logger.LogInformation("Новые материалы добавлены");
        }
    }
}