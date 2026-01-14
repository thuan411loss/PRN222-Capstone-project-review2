using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/council")]
    public class CouncilController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public CouncilController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCouncilViewModel model)
        {
            int adminId = 1;
            var id = await _adminService.CreateCouncilAsync(model, adminId);
            return Ok(new { Id = id });
        }

        [HttpPost("add-member")]
        public async Task<IActionResult> AddMember(AddCouncilMemberViewModel model)
        {
            int adminId = 1;
            var result = await _adminService.AddCouncilMemberAsync(model, adminId);
            return result ? Ok() : BadRequest();
        }
    }
}
