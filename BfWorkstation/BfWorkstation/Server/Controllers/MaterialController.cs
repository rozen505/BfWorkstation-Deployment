using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class MaterialController : ControllerBase
    {
        private readonly DataAccessService _dataAccessService;
        private readonly MaterialService _materialService;

        public MaterialController(DataAccessService dataAccessService, MaterialService materialService)
        {
            _dataAccessService = dataAccessService;
            _materialService = materialService;
        }
        [HttpPost]
        public async Task<IActionResult> FeBalance([FromBody] FurnaceDateFilter filter)
        {
            return Ok(await _materialService.GetBalance(filter, "Fe"));
        }

        [HttpPost]
        public async Task<IActionResult> SBalance([FromBody] FurnaceDateFilter filter)
        {
            return Ok(await _materialService.GetBalance(filter, "S"));
        }

        [HttpPost]
        public async Task<IActionResult> CaOBalance([FromBody] FurnaceDateFilter filter)
        {
            return Ok(await _materialService.GetBalance(filter, "CaO"));
        }

    }
}
