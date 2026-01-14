using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/course")]
    public class CourseController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public CourseController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCourseViewModel model)
        {
            int adminId = 1; 
            var id = await _adminService.CreateCourseAsync(model, adminId);
            return Ok(new { Id = id });
        }
    }
}
