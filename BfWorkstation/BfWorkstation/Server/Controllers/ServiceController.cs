using CommonServices.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Server.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class ServiceController(NpgContext context) : ControllerBase
{
    private readonly NpgContext _context = context;

    /// <summary>
    /// Удаление дубликатов ChargeQuality
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> ChargeQuality()
    {
        var duplicates = _context.ChargeQualities
            .AsNoTracking()
            .AsEnumerable()
            .GroupBy(x => new
            {
                x.MaterialCode,
                x.Date,
                x.Fe,
                x.FeO,
                x.S,
                x.SiO2,
                x.CaO,
                x.MgO,
                x.Al2O3,
                x.TiO2,
                x.Zn,
                x.Cr
            })
            .Where(g => g.Count() > 1)
            .SelectMany(g => g.Skip(1))
            .ToList();
        var duplicatesIds = duplicates.Select(x => x.ID).ToList();

        var chunks = duplicatesIds.Chunk(100).ToList();

        foreach (var chunk in chunks)
        {
            await _context.ChargeQualities
                .Where(x => chunk.Contains(x.ID))
                .ExecuteDeleteAsync();
        }

        return Ok(duplicates.Count);
    }
}