using Microsoft.AspNetCore.Mvc;
using PRN222.Services;

namespace PRN222.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IMonitoringService _monitoringService;

        public DashboardController(IMonitoringService monitoringService)
        {
            _monitoringService = monitoringService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _monitoringService.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
}
