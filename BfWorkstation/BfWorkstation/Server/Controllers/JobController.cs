using CommonServices.JobsServices;
using Microsoft.AspNetCore.Mvc;
using Server.DTOs;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class JobController : ControllerBase
    {
        private readonly HourlyJobService _hourlyJobService;
        private readonly OnceIn5MinutesJobService _in5MinutesJobService;

        public JobController(HourlyJobService hourlyJobService, OnceIn5MinutesJobService in5MinutesJobService)
        {
            _hourlyJobService = hourlyJobService;
            _in5MinutesJobService = in5MinutesJobService;
        }

        [HttpPost]
        public async Task<IActionResult> FetchAvgFurnanceData(TimeIntervalDTO timeInterval)
        {
            var now = DateTime.Now;

            if (timeInterval.From >= now || (timeInterval.To != null && (timeInterval.To >= now || timeInterval.To <= timeInterval.From)))
                return BadRequest(new { Message = "Incorrect time interval provided, check it and try again."});

            await _in5MinutesJobService.FetchAllFurnancesAsync(timeInterval.From, timeInterval.To ?? DateTime.Now);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDbData(TimeIntervalDTO timeInterval)
        {
            var now = DateTime.Now;

            if (timeInterval.From >= now || (timeInterval.To != null && (timeInterval.To >= now || timeInterval.To <= timeInterval.From)))
                return BadRequest(new { Message = "Incorrect time interval provided, check it and try again." });

            //var start = new DateTime(2024, 8, 1, 0, 0, 0);

            //while(true)
            //{
            //    var end = start.AddMonths(1) > DateTime.Now ? DateTime.Now : start.AddMonths(1);

            //    await _hourlyJobService.UpdateDbDataAsync(start, end);

            //    start = start.AddMonths(1);

            //    if (start >= DateTime.Now) break;
            //}


            await _hourlyJobService.UpdateDbDataAsync(timeInterval.From, timeInterval.To ?? DateTime.Now);
            return Ok();
        }
    }
}