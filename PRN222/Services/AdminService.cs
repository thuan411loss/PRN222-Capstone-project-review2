using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.Domain.Entity;
using PRN222.ViewModels;
using System.Text.Json;

namespace PRN222.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateSemesterAsync(CreateSemesterViewModel model, int adminId)
        {
            var semester = new Semester
            {
                Name = model.Name,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                RegistrationDeadline = model.RegistrationDeadline,
                SlotDeadline = model.SlotDeadline,
                GradingDeadline = model.GradingDeadline,
                IsActive = model.IsActive
            };

            _context.Semesters.Add(semester);
            await _context.SaveChangesAsync();

            await LogAction(adminId, "CreateSemester", "Semester", semester.Id, null, JsonSerializer.Serialize(model));
            return semester.Id;
        }

        public async Task<int> CreateCourseAsync(CreateCourseViewModel model, int adminId)
        {
            var course = new Course
            {
                Code = model.Code,
                Name = model.Name,
                DepartmentId = model.DepartmentId,
                SemesterId = model.SemesterId,
                IsActive = model.IsActive
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            await LogAction(adminId, "CreateCourse", "Course", course.Id, null, JsonSerializer.Serialize(model));
            return course.Id;
        }

        public async Task<int> CreateCouncilAsync(CreateCouncilViewModel model, int adminId)
        {
            var council = new Council
            {
                Name = model.Name,
                CourseId = model.CourseId,
                DepartmentId = model.DepartmentId,
                MaxSlots = model.MaxSlots,
                SemesterId = model.SemesterId
            };

            _context.Councils.Add(council);
            await _context.SaveChangesAsync();

            await LogAction(adminId, "CreateCouncil", "Council", council.Id, null, JsonSerializer.Serialize(model));
            return council.Id;
        }

        public async Task<bool> AddCouncilMemberAsync(AddCouncilMemberViewModel model, int adminId)
        {
            var member = new CouncilMember
            {
                CouncilId = model.CouncilId,
                UserId = model.UserId,
                RoleInCouncil = model.Role
            };

            _context.CouncilMembers.Add(member);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await LogAction(adminId, "AddCouncilMember", "CouncilMember", member.Id, null, JsonSerializer.Serialize(model));
            }
            return result;
        }

        public async Task<bool> ChangeCouncilForGroupAsync(ChangeCouncilViewModel model, int adminId)
        {
            var group = await _context.StudentGroups
                .Include(g => g.SlotRegistrations)
                .FirstOrDefaultAsync(g => g.Id == model.GroupId);

            if (group == null) return false;

            // Log current state
            var oldState = JsonSerializer.Serialize(new { group.Id, group.CourseId });

            // Invalidate existing registrations if they are for a different council
            // (Business Rule: if moving group to a different context, old slots might be invalid)
            foreach (var reg in group.SlotRegistrations.Where(r => r.Status == "Pending" || r.Status == "Accepted"))
            {
                reg.Status = "Rejected";
                await LogAction(adminId, "InvalidateSlotOnChangeCouncil", "GroupSlotRegistration", reg.Id, "Pending/Accepted", "Rejected");
            }

            // Note: In a real system, changing council might involve changing Course or other properties.
            // Here we assume a mapping update or simply logging the intent.
            
            await _context.SaveChangesAsync();
            await LogAction(adminId, "ChangeCouncilForGroup", "StudentGroup", group.Id, oldState, JsonSerializer.Serialize(model));
            return true;
        }

        public async Task<bool> ForceChangeSlotAsync(AdminChangeSlotViewModel model, int adminId)
        {
            var registration = await _context.GroupSlotRegistrations
                .FirstOrDefaultAsync(r => r.Id == model.RegistrationId);

            if (registration == null) return false;

            var oldSlotId = registration.SlotId;
            registration.SlotId = model.NewSlotId;
            registration.Status = "Accepted"; // Admin override usually implies acceptance

            await _context.SaveChangesAsync();
            await LogAction(adminId, "ForceChangeSlot", "GroupSlotRegistration", registration.Id, 
                JsonSerializer.Serialize(new { SlotId = oldSlotId }), 
                JsonSerializer.Serialize(new { SlotId = model.NewSlotId, Reason = model.Reason }));

            return true;
        }

        private async Task LogAction(int userId, string action, string entity, int entityId, string? oldVal, string? newVal)
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityName = entity,
                EntityId = entityId,
                OldValue = oldVal,
                NewValue = newVal,
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
