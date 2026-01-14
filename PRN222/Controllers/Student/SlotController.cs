using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Student
{
    [ApiController]
    [Route("api/student/slot")]
    public class SlotController : ControllerBase
    {
        private readonly ISlotService _slotService;

        public SlotController(ISlotService slotService)
        {
            _slotService = slotService;
        }

        /// <summary>
        /// Lấy danh sách slot khả dụng cho nhóm
        /// </summary>
        [HttpGet("available/{groupId}")]
        public async Task<IActionResult> GetAvailableSlots(int groupId)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var slots = await _slotService.GetAvailableSlotsForGroupAsync(groupId, currentUserId);
            return Ok(slots);
        }

        /// <summary>
        /// Đăng ký slot bảo vệ
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterSlot([FromBody] SlotRegistrationViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.RegisterSlotAsync(model.SlotId, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Hủy đăng ký slot
        /// </summary>
        [HttpPost("cancel")]
        public async Task<IActionResult> CancelSlotRegistration([FromBody] CancelSlotRegistrationViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.CancelSlotRegistrationAsync(model.RegistrationId, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Lấy thông tin My Capstone của sinh viên
        /// </summary>
        [HttpGet("my-capstone")]
        public async Task<IActionResult> GetMyCapstone()
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.GetMyCapstoneDataAsync(currentUserId);

            if (result == null)
            {
                return NotFound(new { message = "Bạn chưa thuộc nhóm nào hoặc chưa confirm membership." });
            }

            return Ok(result);
        }
    }
}
