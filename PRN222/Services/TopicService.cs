using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.Domain.Entity;
using PRN222.Domain.ViewModels;
using System.Text.Json;

namespace PRN222.Services
{
    public class TopicService : ITopicService
    {
        private readonly AppDbContext _context;

        public TopicService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CreateTopicResponse> CreateTopicAsync(CreateTopicViewModel model, int currentUserId)
        {
            var response = new CreateTopicResponse();
            var errors = new List<string>();

            // 1. Validate required fields
            if (string.IsNullOrWhiteSpace(model.Title))
                errors.Add("Title không được để trống.");
            if (string.IsNullOrWhiteSpace(model.ShortDescription))
                errors.Add("ShortDescription không được để trống.");

            if (errors.Any())
            {
                response.Success = false;
                response.Message = "Dữ liệu không hợp lệ.";
                response.Errors = errors;
                return response;
            }

            // 2. Kiểm tra Group tồn tại
            var group = await _context.StudentGroups
                .Include(g => g.Course)
                    .ThenInclude(c => c.Semester)
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == model.GroupId);

            if (group == null)
            {
                response.Success = false;
                response.Message = "Nhóm không tồn tại.";
                return response;
            }

            // 3. Kiểm tra currentUser có phải thành viên của nhóm không
            var isMember = group.Members.Any(m => m.UserId == currentUserId && m.Status == "Confirmed");
            if (!isMember)
            {
                response.Success = false;
                response.Message = "Bạn không phải thành viên của nhóm này.";
                return response;
            }

            // 4. Nếu SubmitToCouncil = true, validate các điều kiện submit
            if (model.SubmitToCouncil)
            {
                // Kiểm tra deadline đăng ký đề tài
                if (DateTime.Now > group.Course.Semester.RegistrationDeadline)
                {
                    response.Success = false;
                    response.Message = "Đã quá deadline đăng ký đề tài.";
                    return response;
                }

                // Kiểm tra nhóm đã đủ số thành viên hợp lệ (5-7)
                var confirmedMemberCount = group.Members.Count(m => m.Status == "Confirmed");
                if (confirmedMemberCount < 5 || confirmedMemberCount > 7)
                {
                    response.Success = false;
                    response.Message = $"Nhóm phải có từ 5-7 thành viên đã confirm. Hiện tại: {confirmedMemberCount}";
                    return response;
                }

                // Kiểm tra chưa có Topic nào của Group trong Course có Status Active (Sent/Approved/NeedEdit)
                var activeStatuses = new[] { "Sent", "Approved", "NeedEdit" };
                var hasActiveTopic = await _context.Topics
                    .AnyAsync(t => t.GroupId == model.GroupId 
                        && t.CourseId == model.CourseId 
                        && activeStatuses.Contains(t.Status));

                if (hasActiveTopic)
                {
                    response.Success = false;
                    response.Message = "Nhóm đã có đề tài đang hoạt động (Sent/Approved/NeedEdit).";
                    return response;
                }
            }

            // 5. Tạo Topic
            var topic = new Topic
            {
                GroupId = model.GroupId,
                CourseId = model.CourseId,
                Title = model.Title,
                ShortDescription = model.ShortDescription,
                DetailDescription = model.DetailDescription,
                Status = model.SubmitToCouncil ? "Sent" : "Draft",
                CreatedAt = DateTime.Now
            };

            _context.Topics.Add(topic);
            await _context.SaveChangesAsync();

            // 6. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "CreateTopic",
                EntityName = "Topic",
                EntityId = topic.Id,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(new { topic.Title, topic.Status }),
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            // 7. Nếu submit to council, tạo notification cho các thành viên
            if (model.SubmitToCouncil)
            {
                await CreateNotificationsForGroupAsync(group.Id, "TopicSubmitted", 
                    $"Đề tài '{topic.Title}' đã được gửi đến hội đồng.", "Topic", topic.Id);
            }

            response.Success = true;
            response.Message = model.SubmitToCouncil ? "Tạo và gửi đề tài thành công." : "Lưu nháp đề tài thành công.";
            response.TopicId = topic.Id;
            return response;
        }

        public async Task<SubmitTopicResponse> SubmitTopicAsync(int topicId, int currentUserId)
        {
            var response = new SubmitTopicResponse();

            // 1. Tìm Topic
            var topic = await _context.Topics
                .Include(t => t.Group)
                    .ThenInclude(g => g.Course)
                        .ThenInclude(c => c.Semester)
                .Include(t => t.Group)
                    .ThenInclude(g => g.Members)
                .FirstOrDefaultAsync(t => t.Id == topicId);

            if (topic == null)
            {
                response.Success = false;
                response.Message = "Đề tài không tồn tại.";
                return response;
            }

            // 2. Kiểm tra currentUser có phải thành viên của nhóm không
            var isMember = topic.Group.Members.Any(m => m.UserId == currentUserId && m.Status == "Confirmed");
            if (!isMember)
            {
                response.Success = false;
                response.Message = "Bạn không có quyền submit đề tài này.";
                return response;
            }

            // 3. Kiểm tra Topic đang ở trạng thái Draft hoặc NeedEdit
            if (topic.Status != "Draft" && topic.Status != "NeedEdit")
            {
                response.Success = false;
                response.Message = $"Chỉ có thể submit đề tài ở trạng thái Draft hoặc NeedEdit. Hiện tại: {topic.Status}";
                return response;
            }

            // 4. Kiểm tra deadline đăng ký đề tài
            if (DateTime.Now > topic.Group.Course.Semester.RegistrationDeadline)
            {
                response.Success = false;
                response.Message = "Đã quá deadline đăng ký đề tài.";
                return response;
            }

            // 5. Kiểm tra nhóm đã đủ số thành viên hợp lệ (5-7)
            var confirmedMemberCount = topic.Group.Members.Count(m => m.Status == "Confirmed");
            if (confirmedMemberCount < 5 || confirmedMemberCount > 7)
            {
                response.Success = false;
                response.Message = $"Nhóm phải có từ 5-7 thành viên đã confirm. Hiện tại: {confirmedMemberCount}";
                return response;
            }

            // 6. Kiểm tra chưa có Topic nào khác của Group trong Course có Status Active
            var activeStatuses = new[] { "Sent", "Approved" };
            var hasOtherActiveTopic = await _context.Topics
                .AnyAsync(t => t.GroupId == topic.GroupId 
                    && t.CourseId == topic.CourseId 
                    && t.Id != topicId
                    && activeStatuses.Contains(t.Status));

            if (hasOtherActiveTopic)
            {
                response.Success = false;
                response.Message = "Nhóm đã có đề tài khác đang hoạt động.";
                return response;
            }

            // 7. TODO (Phase 2): Kiểm tra số lần gửi lại tối đa 2 lần nếu bị Reject
            // Có thể thêm field SubmitCount vào Topic entity
            // if (topic.SubmitCount >= 2) { ... }

            // 8. Set Status = Sent
            topic.Status = "Sent";
            await _context.SaveChangesAsync();

            // 9. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "SubmitTopic",
                EntityName = "Topic",
                EntityId = topic.Id,
                OldValue = "Draft/NeedEdit",
                NewValue = "Sent",
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            // 10. Tạo notification cho các thành viên
            await CreateNotificationsForGroupAsync(topic.GroupId, "TopicSubmitted", 
                $"Đề tài '{topic.Title}' đã được gửi đến hội đồng.", "Topic", topic.Id);

            response.Success = true;
            response.Message = "Submit đề tài thành công.";
            return response;
        }

        // Helper method: Tạo notification cho tất cả thành viên của nhóm
        private async Task CreateNotificationsForGroupAsync(int groupId, string type, string content, 
            string? relatedEntityType, int? relatedEntityId)
        {
            var members = await _context.GroupMembers
                .Where(gm => gm.GroupId == groupId && gm.Status == "Confirmed")
                .ToListAsync();

            foreach (var member in members)
            {
                var notification = new Notification
                {
                    UserId = member.UserId,
                    Type = type,
                    Content = content,
                    RelatedEntityType = relatedEntityType,
                    RelatedEntityId = relatedEntityId,
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();
        }
    }
}
