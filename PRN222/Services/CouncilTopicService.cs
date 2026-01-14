using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.Domain.Entity;
using PRN222.ViewModels;
using System.Text.Json;

namespace PRN222.Services
{
    public class CouncilTopicService : ICouncilTopicService
    {
        private readonly AppDbContext _context;

        public CouncilTopicService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TopicReviewListDto>> GetTopicsForReviewAsync(int councilId)
        {
            // Lấy CourseId từ Council
            var council = await _context.Councils
                .FirstOrDefaultAsync(c => c.Id == councilId);

            if (council == null)
            {
                return new List<TopicReviewListDto>();
            }

            // Lấy các topic có Status = "Sent" trong Course của Council
            var topics = await _context.Topics
                .Include(t => t.Group)
                .Where(t => t.CourseId == council.CourseId && t.Status == "Sent")
                .Select(t => new TopicReviewListDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    ShortDescription = t.ShortDescription,
                    GroupCode = t.Group.GroupCode,
                    CreatedAt = t.CreatedAt,
                    Status = t.Status
                })
                .OrderBy(t => t.CreatedAt)
                .ToListAsync();

            return topics;
        }

        public async Task<TopicReviewDetailsDto?> GetTopicReviewDetailsAsync(int topicId)
        {
            var topic = await _context.Topics
                .Include(t => t.Group)
                    .ThenInclude(g => g.Members)
                        .ThenInclude(m => m.User)
                .Include(t => t.Group)
                    .ThenInclude(g => g.Course)
                .FirstOrDefaultAsync(t => t.Id == topicId);

            if (topic == null)
            {
                return null;
            }

            var details = new TopicReviewDetailsDto
            {
                Id = topic.Id,
                Title = topic.Title,
                ShortDescription = topic.ShortDescription,
                DetailDescription = topic.DetailDescription,
                Status = topic.Status,
                CreatedAt = topic.CreatedAt,
                Group = new GroupInfoForReviewDto
                {
                    Id = topic.Group.Id,
                    GroupCode = topic.Group.GroupCode,
                    CourseName = topic.Group.Course.Name,
                    Members = topic.Group.Members
                        .Where(m => m.Status == "Confirmed")
                        .Select(m => new MemberInfoDto
                        {
                            UserId = m.UserId,
                            Email = m.User.Email,
                            FullName = m.User.FullName,
                            Status = m.Status
                        })
                        .ToList()
                }
            };

            return details;
        }

        public async Task<TopicReviewResponse> ApproveTopicAsync(int topicId, int currentUserId)
        {
            var response = new TopicReviewResponse();

            // 1. Tìm topic
            var topic = await _context.Topics
                .Include(t => t.Group)
                    .ThenInclude(g => g.Members)
                .FirstOrDefaultAsync(t => t.Id == topicId);

            if (topic == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy topic.";
                return response;
            }

            // 2. Kiểm tra status
            if (topic.Status != "Sent")
            {
                response.Success = false;
                response.Message = $"Topic không ở trạng thái Sent. Trạng thái hiện tại: {topic.Status}.";
                return response;
            }

            // 3. Set status = Approved
            var oldStatus = topic.Status;
            topic.Status = "Approved";
            await _context.SaveChangesAsync();

            // 4. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "ApproveTopic",
                EntityName = "Topic",
                EntityId = topic.Id,
                OldValue = oldStatus,
                NewValue = "Approved",
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);

            // 5. Gửi notification đến tất cả thành viên của group
            var confirmedMembers = topic.Group.Members
                .Where(m => m.Status == "Confirmed")
                .ToList();

            foreach (var member in confirmedMembers)
            {
                var notification = new Notification
                {
                    UserId = member.UserId,
                    Type = "TopicApproved",
                    Content = $"Topic '{topic.Title}' của nhóm {topic.Group.GroupCode} đã được phê duyệt.",
                    RelatedEntityType = "Topic",
                    RelatedEntityId = topic.Id,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = $"Đã phê duyệt topic. Đã gửi thông báo đến {confirmedMembers.Count} thành viên.";
            return response;
        }

        public async Task<TopicReviewResponse> RejectTopicAsync(int topicId, string comment, int currentUserId)
        {
            var response = new TopicReviewResponse();

            // 1. Tìm topic
            var topic = await _context.Topics
                .Include(t => t.Group)
                    .ThenInclude(g => g.Members)
                .FirstOrDefaultAsync(t => t.Id == topicId);

            if (topic == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy topic.";
                return response;
            }

            // 2. Kiểm tra status
            if (topic.Status != "Sent")
            {
                response.Success = false;
                response.Message = $"Topic không ở trạng thái Sent. Trạng thái hiện tại: {topic.Status}.";
                return response;
            }

            // 3. Set status = Rejected
            var oldStatus = topic.Status;
            topic.Status = "Rejected";
            await _context.SaveChangesAsync();

            // 4. Ghi AuditLog với comment
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "RejectTopic",
                EntityName = "Topic",
                EntityId = topic.Id,
                OldValue = oldStatus,
                NewValue = JsonSerializer.Serialize(new { Status = "Rejected", Comment = comment }),
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);

            // 5. Gửi notification đến tất cả thành viên của group với comment
            var confirmedMembers = topic.Group.Members
                .Where(m => m.Status == "Confirmed")
                .ToList();

            foreach (var member in confirmedMembers)
            {
                var notification = new Notification
                {
                    UserId = member.UserId,
                    Type = "TopicRejected",
                    Content = $"Topic '{topic.Title}' của nhóm {topic.Group.GroupCode} đã bị từ chối. Lý do: {comment}",
                    RelatedEntityType = "Topic",
                    RelatedEntityId = topic.Id,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = $"Đã từ chối topic. Đã gửi thông báo đến {confirmedMembers.Count} thành viên.";
            return response;
        }

        public async Task<TopicReviewResponse> NeedEditTopicAsync(int topicId, string comment, int currentUserId)
        {
            var response = new TopicReviewResponse();

            // 1. Tìm topic
            var topic = await _context.Topics
                .Include(t => t.Group)
                    .ThenInclude(g => g.Members)
                .FirstOrDefaultAsync(t => t.Id == topicId);

            if (topic == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy topic.";
                return response;
            }

            // 2. Kiểm tra status
            if (topic.Status != "Sent")
            {
                response.Success = false;
                response.Message = $"Topic không ở trạng thái Sent. Trạng thái hiện tại: {topic.Status}.";
                return response;
            }

            // 3. Set status = NeedEdit
            var oldStatus = topic.Status;
            topic.Status = "NeedEdit";
            await _context.SaveChangesAsync();

            // 4. Ghi AuditLog với comment
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "NeedEditTopic",
                EntityName = "Topic",
                EntityId = topic.Id,
                OldValue = oldStatus,
                NewValue = JsonSerializer.Serialize(new { Status = "NeedEdit", Comment = comment }),
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);

            // 5. Gửi notification đến tất cả thành viên của group với comment
            var confirmedMembers = topic.Group.Members
                .Where(m => m.Status == "Confirmed")
                .ToList();

            foreach (var member in confirmedMembers)
            {
                var notification = new Notification
                {
                    UserId = member.UserId,
                    Type = "TopicNeedEdit",
                    Content = $"Topic '{topic.Title}' của nhóm {topic.Group.GroupCode} cần chỉnh sửa. Góp ý: {comment}",
                    RelatedEntityType = "Topic",
                    RelatedEntityId = topic.Id,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = $"Đã yêu cầu chỉnh sửa topic. Đã gửi thông báo đến {confirmedMembers.Count} thành viên.";
            return response;
        }
    }
}
