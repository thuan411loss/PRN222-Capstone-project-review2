using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/semester")]
    public class SemesterController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public SemesterController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSemesterViewModel model)
        {
            int adminId = 1; // Simulation
            var id = await _adminService.CreateSemesterAsync(model, adminId);
            return Ok(new { Id = id });
        }
    }
}
