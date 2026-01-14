using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/exception")]
    public class ExceptionController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public ExceptionController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("change-council")]
        public async Task<IActionResult> ChangeCouncil(ChangeCouncilViewModel model)
        {
            int adminId = 1;
            var result = await _adminService.ChangeCouncilForGroupAsync(model, adminId);
            return result ? Ok() : BadRequest();
        }

        [HttpPost("force-change-slot")]
        public async Task<IActionResult> ForceChangeSlot(AdminChangeSlotViewModel model)
        {
            int adminId = 1;
            var result = await _adminService.ForceChangeSlotAsync(model, adminId);
            return result ? Ok() : BadRequest();
        }
    }
}
