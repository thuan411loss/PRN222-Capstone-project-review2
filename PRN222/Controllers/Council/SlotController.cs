using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Council
{
    [ApiController]
    [Route("api/council/slot")]
    public class SlotController : ControllerBase
    {
        private readonly ICouncilSlotService _slotService;

        public SlotController(ICouncilSlotService slotService)
        {
            _slotService = slotService;
        }

        /// <summary>
        /// Lấy danh sách slot theo Council
        /// </summary>
        [HttpGet("index/{councilId}")]
        public async Task<IActionResult> Index(int councilId)
        {
            var slots = await _slotService.GetSlotsByCouncilAsync(councilId);
            return Ok(slots);
        }

        /// <summary>
        /// Tạo slot mới
        /// </summary>
        [HttpPost("create/{councilId}")]
        public async Task<IActionResult> Create(int councilId, [FromBody] CreateSlotViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.CreateSlotAsync(model, councilId, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Xem chi tiết slot với danh sách group đăng ký
        /// </summary>
        [HttpGet("details/{slotId}")]
        public async Task<IActionResult> Details(int slotId)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.GetSlotDetailsAsync(slotId, currentUserId);

            if (result == null)
            {
                return NotFound(new { message = "Không tìm thấy slot." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Chấp nhận đăng ký của nhóm (tự động reject các đăng ký khác của nhóm)
        /// </summary>
        [HttpPost("approve-registration")]
        public async Task<IActionResult> ApproveRegistration([FromBody] ApproveRegistrationViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.ApproveRegistrationAsync(model.RegistrationId, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Từ chối đăng ký của nhóm
        /// </summary>
        [HttpPost("reject-registration")]
        public async Task<IActionResult> RejectRegistration([FromBody] RejectRegistrationViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _slotService.RejectRegistrationAsync(model.RegistrationId, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
