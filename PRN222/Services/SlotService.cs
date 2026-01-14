using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.Domain.Entity;
using PRN222.ViewModels;
using System.Text.Json;

namespace PRN222.Services
{
    public class SlotService : ISlotService
    {
        private readonly AppDbContext _context;
        private const int CANCELLATION_DEADLINE_HOURS = 24; // Có thể thay đổi theo yêu cầu

        public SlotService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SlotDto>> GetAvailableSlotsForGroupAsync(int groupId, int currentUserId)
        {
            // 1. Kiểm tra user có phải thành viên của group không
            var isMember = await _context.GroupMembers
                .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == currentUserId && gm.Status == "Confirmed");

            if (!isMember)
            {
                return new List<SlotDto>();
            }

            // 2. Lấy thông tin group và course
            var group = await _context.StudentGroups
                .Include(g => g.Course)
                    .ThenInclude(c => c.Councils)
                        .ThenInclude(council => council.Slots)
                            .ThenInclude(slot => slot.GroupRegistrations)
                .Include(g => g.Topics)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                return new List<SlotDto>();
            }

            // 3. Kiểm tra group có topic được Approved không
            var approvedTopic = group.Topics.FirstOrDefault(t => t.Status == "Approved");
            if (approvedTopic == null)
            {
                return new List<SlotDto>();
            }

            // 4. Lấy council của course
            var council = group.Course.Councils.FirstOrDefault();
            if (council == null)
            {
                return new List<SlotDto>();
            }

            // 5. Lấy các slot đã đăng ký của group
            var registeredSlots = await _context.GroupSlotRegistrations
                .Include(r => r.Slot)
                .Where(r => r.GroupId == groupId && (r.Status == "Pending" || r.Status == "Accepted"))
                .Select(r => new { r.Slot.Date, r.Slot.StartTime })
                .ToListAsync();

            // 6. Tạo danh sách SlotDto
            var slotDtos = council.Slots
                .Where(s => s.Status == "Active")
                .Select(slot =>
                {
                    var currentRegistrations = slot.GroupRegistrations
                        .Count(r => r.Status == "Pending" || r.Status == "Accepted");

                    var isFull = currentRegistrations >= slot.MaxGroup;

                    // Kiểm tra xung đột thời gian
                    var hasTimeConflict = registeredSlots.Any(rs =>
                        rs.Date == slot.Date && rs.StartTime == slot.StartTime);

                    return new SlotDto
                    {
                        Id = slot.Id,
                        Date = slot.Date,
                        StartTime = slot.StartTime,
                        Room = slot.Room,
                        Mode = slot.Mode,
                        MaxGroup = slot.MaxGroup,
                        CurrentRegistrations = currentRegistrations,
                        IsFull = isFull,
                        HasTimeConflict = hasTimeConflict,
                        CouncilName = council.Name,
                        Status = slot.Status
                    };
                })
                .OrderBy(s => s.Date)
                .ThenBy(s => s.StartTime)
                .ToList();

            return slotDtos;
        }

        public async Task<SlotRegistrationResponse> RegisterSlotAsync(int slotId, int currentUserId)
        {
            var response = new SlotRegistrationResponse();

            // 1. Lấy group của user hiện tại (status = Confirmed)
            var groupMember = await _context.GroupMembers
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Topics)
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Course)
                .FirstOrDefaultAsync(gm => gm.UserId == currentUserId && gm.Status == "Confirmed");

            if (groupMember == null)
            {
                response.Success = false;
                response.Message = "Bạn chưa thuộc nhóm nào hoặc chưa confirm membership.";
                return response;
            }

            var group = groupMember.Group;

            // 2. Kiểm tra group có Topic được Approved
            var approvedTopic = group.Topics.FirstOrDefault(t => t.Status == "Approved");
            if (approvedTopic == null)
            {
                response.Success = false;
                response.Message = "Nhóm chưa có Topic được Approved.";
                return response;
            }

            // 3. Kiểm tra nhóm đã đăng ký quá 3 slot chưa (chỉ tính Pending/Accepted)
            var currentRegistrationsCount = await _context.GroupSlotRegistrations
                .CountAsync(r => r.GroupId == group.Id && (r.Status == "Pending" || r.Status == "Accepted"));

            if (currentRegistrationsCount >= 3)
            {
                response.Success = false;
                response.Message = "Nhóm đã đăng ký tối đa 3 slot.";
                return response;
            }

            // 4. Lấy thông tin slot
            var slot = await _context.DefenseSlots
                .Include(s => s.Council)
                .Include(s => s.GroupRegistrations)
                .FirstOrDefaultAsync(s => s.Id == slotId);

            if (slot == null)
            {
                response.Success = false;
                response.Message = "Slot không tồn tại.";
                return response;
            }

            // 5. Kiểm tra slot thuộc đúng Council của Course
            var councilBelongsToCourse = await _context.Councils
                .AnyAsync(c => c.Id == slot.CouncilId && c.CourseId == group.CourseId);

            if (!councilBelongsToCourse)
            {
                response.Success = false;
                response.Message = "Slot không thuộc Council của Course mà nhóm đang học.";
                return response;
            }

            // 6. Kiểm tra slot chưa full (sử dụng transaction để tránh race condition)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Đếm số lượng đăng ký hiện tại
                var currentSlotRegistrations = await _context.GroupSlotRegistrations
                    .CountAsync(r => r.SlotId == slotId && (r.Status == "Pending" || r.Status == "Accepted"));

                if (currentSlotRegistrations >= slot.MaxGroup)
                {
                    response.Success = false;
                    response.Message = "Slot đã đầy.";
                    await transaction.RollbackAsync();
                    return response;
                }

                // 7. Kiểm tra không trùng giờ với slot khác đã đăng ký
                var hasTimeConflict = await _context.GroupSlotRegistrations
                    .Include(r => r.Slot)
                    .AnyAsync(r => r.GroupId == group.Id
                        && (r.Status == "Pending" || r.Status == "Accepted")
                        && r.Slot.Date == slot.Date
                        && r.Slot.StartTime == slot.StartTime);

                if (hasTimeConflict)
                {
                    response.Success = false;
                    response.Message = "Nhóm đã đăng ký slot khác trùng thời gian.";
                    await transaction.RollbackAsync();
                    return response;
                }

                // 8. Tạo đăng ký mới
                var registration = new GroupSlotRegistration
                {
                    GroupId = group.Id,
                    TopicId = approvedTopic.Id,
                    SlotId = slotId,
                    Status = "Pending",
                    RegisteredAt = DateTime.Now
                };

                _context.GroupSlotRegistrations.Add(registration);
                await _context.SaveChangesAsync();

                // 9. Ghi AuditLog
                var auditLog = new AuditLog
                {
                    UserId = currentUserId,
                    Action = "RegisterSlot",
                    EntityName = "GroupSlotRegistration",
                    EntityId = registration.Id,
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(new
                    {
                        GroupId = group.Id,
                        SlotId = slotId,
                        Status = "Pending"
                    }),
                    CreatedAt = DateTime.Now
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                response.Success = true;
                response.Message = "Đăng ký slot thành công.";
                response.RegistrationId = registration.Id;
                return response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                response.Success = false;
                response.Message = $"Lỗi khi đăng ký slot: {ex.Message}";
                return response;
            }
        }

        public async Task<CancelSlotRegistrationResponse> CancelSlotRegistrationAsync(int registrationId, int currentUserId)
        {
            var response = new CancelSlotRegistrationResponse();

            // 1. Tìm registration
            var registration = await _context.GroupSlotRegistrations
                .Include(r => r.Group)
                    .ThenInclude(g => g.Members)
                .Include(r => r.Slot)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy đăng ký.";
                return response;
            }

            // 2. Kiểm tra user có thuộc group không
            var isMember = registration.Group.Members.Any(m => m.UserId == currentUserId && m.Status == "Confirmed");
            if (!isMember)
            {
                response.Success = false;
                response.Message = "Bạn không có quyền hủy đăng ký này.";
                return response;
            }

            // 3. Kiểm tra deadline hủy (X giờ trước thời gian slot)
            var slotDateTime = registration.Slot.Date.ToDateTime(registration.Slot.StartTime);
            var deadlineTime = slotDateTime.AddHours(-CANCELLATION_DEADLINE_HOURS);

            if (DateTime.Now > deadlineTime)
            {
                response.Success = false;
                response.Message = $"Không thể hủy đăng ký. Phải hủy trước {CANCELLATION_DEADLINE_HOURS} giờ so với thời gian slot.";
                return response;
            }

            // 4. Xóa registration
            _context.GroupSlotRegistrations.Remove(registration);
            await _context.SaveChangesAsync();

            // 5. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "CancelSlotRegistration",
                EntityName = "GroupSlotRegistration",
                EntityId = registrationId,
                OldValue = JsonSerializer.Serialize(new
                {
                    GroupId = registration.GroupId,
                    SlotId = registration.SlotId,
                    Status = registration.Status
                }),
                NewValue = "Cancelled",
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = "Hủy đăng ký slot thành công.";
            return response;
        }

        public async Task<MyCapstoneDto?> GetMyCapstoneDataAsync(int currentUserId)
        {
            // 1. Lấy group của user (status = Confirmed)
            var groupMember = await _context.GroupMembers
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Members)
                        .ThenInclude(m => m.User)
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Topics)
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.SlotRegistrations)
                        .ThenInclude(r => r.Slot)
                .FirstOrDefaultAsync(gm => gm.UserId == currentUserId && gm.Status == "Confirmed");

            if (groupMember == null)
            {
                return null;
            }

            var group = groupMember.Group;

            // 2. Lấy topic (ưu tiên Approved)
            var topic = group.Topics
                .OrderByDescending(t => t.Status == "Approved")
                .ThenByDescending(t => t.CreatedAt)
                .FirstOrDefault();

            // 3. Tạo DTO
            var result = new MyCapstoneDto
            {
                Group = new GroupInfoDto
                {
                    Id = group.Id,
                    GroupCode = group.GroupCode,
                    Status = group.Status,
                    Members = group.Members
                        .Where(m => m.Status != "Removed")
                        .Select(m => new GroupMemberInfoDto
                        {
                            Email = m.User.Email,
                            FullName = m.User.FullName,
                            Status = m.Status
                        })
                        .ToList()
                },
                Topic = topic != null ? new TopicInfoDto
                {
                    Id = topic.Id,
                    Title = topic.Title,
                    ShortDescription = topic.ShortDescription,
                    DetailDescription = topic.DetailDescription,
                    Status = topic.Status
                } : null,
                RegisteredSlots = group.SlotRegistrations
                    .Select(r => new SlotRegistrationInfoDto
                    {
                        RegistrationId = r.Id,
                        SlotId = r.SlotId,
                        Date = r.Slot.Date,
                        StartTime = r.Slot.StartTime,
                        Room = r.Slot.Room,
                        Mode = r.Slot.Mode,
                        Status = r.Status,
                        RegisteredAt = r.RegisteredAt
                    })
                    .OrderBy(r => r.Date)
                    .ThenBy(r => r.StartTime)
                    .ToList(),
                AcceptedSlot = group.SlotRegistrations
                    .Where(r => r.Status == "Accepted")
                    .Select(r => new SlotRegistrationInfoDto
                    {
                        RegistrationId = r.Id,
                        SlotId = r.SlotId,
                        Date = r.Slot.Date,
                        StartTime = r.Slot.StartTime,
                        Room = r.Slot.Room,
                        Mode = r.Slot.Mode,
                        Status = r.Status,
                        RegisteredAt = r.RegisteredAt
                    })
                    .FirstOrDefault()
            };

            return result;
        }
    }
}
