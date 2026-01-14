using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.Domain.Entity;
using PRN222.ViewModels;
using System.Text.Json;

namespace PRN222.Services
{
    public class CouncilSlotService : ICouncilSlotService
    {
        private readonly AppDbContext _context;

        public CouncilSlotService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SlotListDto>> GetSlotsByCouncilAsync(int councilId)
        {
            var slots = await _context.DefenseSlots
                .Include(s => s.GroupRegistrations)
                .Where(s => s.CouncilId == councilId)
                .Select(s => new SlotListDto
                {
                    Id = s.Id,
                    Date = s.Date,
                    StartTime = s.StartTime,
                    Room = s.Room,
                    Mode = s.Mode,
                    MaxGroup = s.MaxGroup,
                    RegistrationCount = s.GroupRegistrations.Count(r => r.Status == "Pending" || r.Status == "Accepted"),
                    Status = s.Status
                })
                .OrderBy(s => s.Date)
                .ThenBy(s => s.StartTime)
                .ToListAsync();

            return slots;
        }

        public async Task<CreateSlotResponse> CreateSlotAsync(CreateSlotViewModel model, int councilId, int currentUserId)
        {
            var response = new CreateSlotResponse();

            // 1. Kiểm tra council tồn tại
            var council = await _context.Councils.FindAsync(councilId);
            if (council == null)
            {
                response.Success = false;
                response.Message = "Council không tồn tại.";
                return response;
            }

            // 2. Tạo slot mới
            var slot = new DefenseSlot
            {
                CouncilId = councilId,
                Date = model.Date,
                StartTime = model.StartTime,
                Room = model.Room,
                Mode = model.Mode,
                MaxGroup = model.MaxGroup,
                Status = "Active"
            };

            _context.DefenseSlots.Add(slot);
            await _context.SaveChangesAsync();

            // 3. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "CreateSlot",
                EntityName = "DefenseSlot",
                EntityId = slot.Id,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(new
                {
                    CouncilId = councilId,
                    Date = model.Date,
                    StartTime = model.StartTime,
                    Room = model.Room,
                    Mode = model.Mode,
                    MaxGroup = model.MaxGroup
                }),
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = "Tạo slot thành công.";
            response.SlotId = slot.Id;
            return response;
        }

        public async Task<SlotDetailsDto?> GetSlotDetailsAsync(int slotId, int currentUserId)
        {
            var slot = await _context.DefenseSlots
                .Include(s => s.Council)
                .Include(s => s.GroupRegistrations)
                    .ThenInclude(r => r.Group)
                        .ThenInclude(g => g.Members)
                            .ThenInclude(m => m.User)
                .Include(s => s.GroupRegistrations)
                    .ThenInclude(r => r.Topic)
                .FirstOrDefaultAsync(s => s.Id == slotId);

            if (slot == null)
            {
                return null;
            }

            var slotDetails = new SlotDetailsDto
            {
                Id = slot.Id,
                Date = slot.Date,
                StartTime = slot.StartTime,
                Room = slot.Room,
                Mode = slot.Mode,
                MaxGroup = slot.MaxGroup,
                Status = slot.Status,
                CouncilName = slot.Council.Name,
                Registrations = slot.GroupRegistrations
                    .Select(r => new GroupRegistrationDto
                    {
                        RegistrationId = r.Id,
                        GroupId = r.GroupId,
                        GroupCode = r.Group.GroupCode,
                        TopicTitle = r.Topic.Title,
                        RegistrationStatus = r.Status,
                        RegisteredAt = r.RegisteredAt,
                        MemberEmails = r.Group.Members
                            .Where(m => m.Status == "Confirmed")
                            .Select(m => m.User.Email)
                            .ToList()
                    })
                    .OrderBy(r => r.RegisteredAt)
                    .ToList()
            };

            return slotDetails;
        }

        public async Task<RegistrationActionResponse> ApproveRegistrationAsync(int registrationId, int currentUserId)
        {
            var response = new RegistrationActionResponse();

            // 1. Tìm registration
            var registration = await _context.GroupSlotRegistrations
                .Include(r => r.Group)
                .Include(r => r.Slot)
                    .ThenInclude(s => s.Council)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy đăng ký.";
                return response;
            }

            // 2. Kiểm tra registration đang ở trạng thái Pending
            if (registration.Status != "Pending")
            {
                response.Success = false;
                response.Message = $"Đăng ký đã được xử lý với trạng thái: {registration.Status}.";
                return response;
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 3. Set registration này thành Accepted
                registration.Status = "Accepted";

                // 4. Ghi AuditLog cho Accept
                var acceptLog = new AuditLog
                {
                    UserId = currentUserId,
                    Action = "ApproveRegistration",
                    EntityName = "GroupSlotRegistration",
                    EntityId = registration.Id,
                    OldValue = "Pending",
                    NewValue = "Accepted",
                    CreatedAt = DateTime.Now
                };
                _context.AuditLogs.Add(acceptLog);

                // 5. Reject tất cả các registration khác của cùng Group trong cùng Course
                var otherRegistrations = await _context.GroupSlotRegistrations
                    .Include(r => r.Slot)
                        .ThenInclude(s => s.Council)
                    .Where(r => r.GroupId == registration.GroupId
                        && r.Id != registrationId
                        && r.Status == "Pending"
                        && r.Slot.Council.CourseId == registration.Slot.Council.CourseId)
                    .ToListAsync();

                foreach (var otherReg in otherRegistrations)
                {
                    otherReg.Status = "Rejected";

                    // Ghi AuditLog cho mỗi rejection
                    var rejectLog = new AuditLog
                    {
                        UserId = currentUserId,
                        Action = "AutoRejectRegistration",
                        EntityName = "GroupSlotRegistration",
                        EntityId = otherReg.Id,
                        OldValue = "Pending",
                        NewValue = "Rejected",
                        CreatedAt = DateTime.Now
                    };
                    _context.AuditLogs.Add(rejectLog);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                response.Success = true;
                response.Message = $"Đã chấp nhận đăng ký. {otherRegistrations.Count} đăng ký khác của nhóm đã bị từ chối.";
                return response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                response.Success = false;
                response.Message = $"Lỗi khi xử lý: {ex.Message}";
                return response;
            }
        }

        public async Task<RegistrationActionResponse> RejectRegistrationAsync(int registrationId, int currentUserId)
        {
            var response = new RegistrationActionResponse();

            // 1. Tìm registration
            var registration = await _context.GroupSlotRegistrations
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy đăng ký.";
                return response;
            }

            // 2. Kiểm tra registration đang ở trạng thái Pending
            if (registration.Status != "Pending")
            {
                response.Success = false;
                response.Message = $"Đăng ký đã được xử lý với trạng thái: {registration.Status}.";
                return response;
            }

            // 3. Set status thành Rejected
            var oldStatus = registration.Status;
            registration.Status = "Rejected";
            await _context.SaveChangesAsync();

            // 4. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "RejectRegistration",
                EntityName = "GroupSlotRegistration",
                EntityId = registration.Id,
                OldValue = oldStatus,
                NewValue = "Rejected",
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = "Đã từ chối đăng ký.";
            return response;
        }
    }
}
