using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/log")]
    public class LogController : ControllerBase
    {
        private readonly IMonitoringService _monitoringService;

        public LogController(IMonitoringService monitoringService)
        {
            _monitoringService = monitoringService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] LogSearchViewModel model)
        {
            var logs = await _monitoringService.SearchLogsAsync(model);
            return Ok(logs);
        }
    }
}
