using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Student
{
    [ApiController]
    [Route("api/student/group")]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        /// <summary>
        /// Tạo nhóm mới
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateGroupViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication (hiện tại hardcode)
            int currentUserId = 1; // Thay bằng User.FindFirst(ClaimTypes.NameIdentifier)?.Value

            var result = await _groupService.CreateGroupAsync(model, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách nhóm đang pending cho user hiện tại
        /// </summary>
        [HttpGet("pending-memberships")]
        public async Task<IActionResult> GetPendingMemberships()
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _groupService.GetPendingMembershipsAsync(currentUserId);
            return Ok(result);
        }

        /// <summary>
        /// Confirm membership vào 1 nhóm
        /// </summary>
        [HttpPost("confirm-membership")]
        public async Task<IActionResult> ConfirmMembership([FromBody] ConfirmMembershipViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _groupService.ConfirmMembershipAsync(currentUserId, model.GroupId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Chỉnh sửa thành viên nhóm (thêm/xóa)
        /// </summary>
        [HttpPut("{id}/edit")]
        public async Task<IActionResult> Edit(int id, [FromBody] EditGroupViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            // Đảm bảo GroupId từ route khớp với model
            model.GroupId = id;

            var result = await _groupService.EditGroupAsync(model, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
