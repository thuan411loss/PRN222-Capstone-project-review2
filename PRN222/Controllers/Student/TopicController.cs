using Microsoft.AspNetCore.Mvc;
using PRN222.Domain.ViewModels;
using PRN222.Services;

namespace PRN222.Controllers.Student
{
    [ApiController]
    [Route("api/student/topic")]
    public class TopicController : ControllerBase
    {
        private readonly ITopicService _topicService;

        public TopicController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        /// <summary>
        /// Tạo đề tài mới (Draft hoặc Submit to Council)
        /// </summary>
        /// <param name="model">Thông tin đề tài</param>
        /// <returns>Kết quả tạo đề tài</returns>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateTopicViewModel model)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _topicService.CreateTopicAsync(model, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Submit đề tài đã tạo (Draft/NeedEdit) lên hội đồng
        /// </summary>
        /// <param name="id">Topic ID</param>
        /// <returns>Kết quả submit</returns>
        [HttpPost("{id}/submit")]
        public async Task<IActionResult> Submit(int id)
        {
            // TODO: Lấy currentUserId từ authentication
            int currentUserId = 1;

            var result = await _topicService.SubmitTopicAsync(id, currentUserId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
