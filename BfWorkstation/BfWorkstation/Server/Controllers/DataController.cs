using CommonServices.NpgDbEntities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Models;
using Server.Models.DataModels;
using Server.Models.MaterialModels;
using Server.Services;
using SlagSolverLibrary;
using UBFBaseLibrary;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class DataController : ControllerBase
    {
        private readonly DataAccessService _dataAccessService;
        private readonly MaterialService _materialService;

        public DataController(DataAccessService dataAccessService, MaterialService materialService)
        {
            _dataAccessService = dataAccessService;
            _materialService = materialService;
        }

        [HttpPost]
        public async Task<JsonResult> GetCastIronChemicals([FromBody] FilterParams filterParams)
        {
            return new(await _dataAccessService.GetPaginatedCastIronData(filterParams));
        }

        [HttpPost]
        public async Task<JsonResult> GetSlagChemicals([FromBody] FilterParams filterParams)
        {
            return new(await _dataAccessService.GetPaginatedSlagData(filterParams));
        }

        [HttpPost]
        public async Task<JsonResult> GetASU([FromBody] FilterParams filterParams)
        {
            return new(await _dataAccessService.GetAvgFurnanceDataPaginated(filterParams));
        }

        [HttpPost]
        public async Task<JsonResult> Info([FromBody] FurnaceDateFilter filter)
        {
            var slag = await _dataAccessService.GetAvgSlagData(filter);
            var slagSolver = new SlagSolver();

            var slagData = slag.CaO == null || slag.SiO2 == null || slag.Al2O3 == null || slag.MgO == null
                ? null
                : slagSolver.Solve(slag.CaO, slag.SiO2, slag.Al2O3, slag.MgO);

            var charge = await _materialService.GetMaterialCharge(filter);
            var shihta = await _materialService.GetShihtaSummary(filter);
            var asu = await _dataAccessService.GetAvgAsuData(filter);
            var castIron = await _dataAccessService.GetAvgCastIronData(filter);

            var response = new
            {
                charge,
                shihta,
                asu,
                castIron,
                slag = slag,
                slagData = slagData
            };

            return new JsonResult(response);
        }



        [HttpPost]
        public async Task<IActionResult> Infos([FromBody] FurnaceMultiFilter filter)
        {
            if (filter.Filter.Count == 0 || filter.Filter.Count > 3)
            {
                return BadRequest();
            }

            var response = new DataInfoResponse();

            foreach (var item in filter.Filter)
            {
                var slag = await _dataAccessService.GetAvgSlagData(item);
                var slagSolver = new SlagSolver();

                var slagData = slag.CaO == null || slag.SiO2 == null || slag.Al2O3 == null || slag.MgO == null
                    ? null
                    : slagSolver.Solve(slag.CaO, slag.SiO2, slag.Al2O3, slag.MgO);

                var charge = await _materialService.GetMaterialCharge(item);
                var shihta = await _materialService.GetShihtaSummary(item);
                var asu = await _dataAccessService.GetAvgAsuData(item);
                var castIron = await _dataAccessService.GetAvgCastIronData(item);

                response.Items.Add(new DataInfoItem
                {
                    Charges = charge,
                    Shihta = shihta,
                    Asu = asu,
                    CastIron = castIron,
                    Slag = slag,
                    SlagData = slagData
                });
            }

            return new JsonResult(response);
        }

        [HttpGet]
        public async Task<JsonResult> GetFurnancesCodes()
        {
            return new(await _dataAccessService.GetFurnances());
        }
    }
}
