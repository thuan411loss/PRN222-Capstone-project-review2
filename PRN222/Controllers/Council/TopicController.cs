using Microsoft.AspNetCore.Mvc;
using PRN222.Services;
using PRN222.ViewModels;

namespace PRN222.Controllers.Council
{
    [ApiController]
    [Route("api/council/topic")]
    public class TopicController : ControllerBase
    {
        private readonly ICouncilTopicService _topicService;

        public TopicController(ICouncilTopicService topicService)
        {
            _topicService = topicService;
        }

        /// <summary>
        /// Lấy danh sách topic với Status = "Sent" để duyệt
        /// </summary>
        [HttpGet("index/{councilId}")]
        public async Task<IActionResult> Index(int councilId)
        {
            var topics = await _topicService.GetTopicsForReviewAsync(councilId);
            return Ok(topics);
        }

        /// <summary>
        /// Xem chi tiết topic để review
        /// </summary>
        [HttpGet("review/{topicId}")]
        public async Task<IActionResult> Review(int topicId)
        {
            var result = await _topicService.GetTopicReviewDetailsAsync(topicId);

            if (result == null)
            {
                return NotFound(new { message = "Không tìm thấy topic." });
            }

            return Ok(result);
        }

        /// <summary>
        /// Phê duyệt topic
        /// </summary>
        [HttpPost("approve")]
        public async Task<IActionResult> Approve([FromBody] ApproveTopicViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _topicService.ApproveTopicAsync(model.TopicId, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Từ chối topic với comment
        /// </summary>
        [HttpPost("reject")]
        public async Task<IActionResult> Reject([FromBody] RejectTopicViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _topicService.RejectTopicAsync(model.TopicId, model.Comment, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Yêu cầu chỉnh sửa topic với comment
        /// </summary>
        [HttpPost("need-edit")]
        public async Task<IActionResult> NeedEdit([FromBody] NeedEditTopicViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _topicService.NeedEditTopicAsync(model.TopicId, model.Comment, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
