using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.Domain.Entity;
using PRN222.ViewModels;
using System.Text.Json;

namespace PRN222.Services
{
    public class GroupService : IGroupService
    {
        private readonly AppDbContext _context;

        public GroupService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CreateGroupResponse> CreateGroupAsync(CreateGroupViewModel model, int currentUserId)
        {
            var response = new CreateGroupResponse();
            var errors = new List<string>();

            // 1. Kiểm tra Course tồn tại và lấy thông tin Semester
            var course = await _context.Courses
                .Include(c => c.Semester)
                .FirstOrDefaultAsync(c => c.Id == model.CourseId);

            if (course == null)
            {
                response.Success = false;
                response.Message = "Course không tồn tại.";
                return response;
            }

            // 2. Kiểm tra deadline tạo nhóm
            if (DateTime.Now > course.Semester.RegistrationDeadline)
            {
                response.Success = false;
                response.Message = "Đã quá deadline tạo nhóm.";
                return response;
            }

            // 3. Kiểm tra GroupCode đã tồn tại chưa
            var existingGroup = await _context.StudentGroups
                .FirstOrDefaultAsync(g => g.CourseId == model.CourseId && g.GroupCode == model.GroupCode);

            if (existingGroup != null)
            {
                response.Success = false;
                response.Message = "GroupCode đã tồn tại trong Course này.";
                return response;
            }

            // 4. Validate số lượng thành viên (5-7)
            if (model.MemberIdentifiers.Count < 5 || model.MemberIdentifiers.Count > 7)
            {
                response.Success = false;
                response.Message = "Số lượng thành viên phải từ 5 đến 7 người.";
                return response;
            }

            // 5. Tìm các user theo MSSV hoặc Email
            var users = await _context.AppUsers
                .Where(u => model.MemberIdentifiers.Contains(u.Email))
                .ToListAsync();

            if (users.Count != model.MemberIdentifiers.Count)
            {
                response.Success = false;
                response.Message = "Một số thành viên không tồn tại trong hệ thống.";
                response.Errors = model.MemberIdentifiers
                    .Except(users.Select(u => u.Email))
                    .ToList();
                return response;
            }

            // 6. Kiểm tra từng sinh viên chưa thuộc nhóm nào trong Course (status Confirmed)
            foreach (var user in users)
            {
                var existingMembership = await _context.GroupMembers
                    .Include(gm => gm.Group)
                    .Where(gm => gm.UserId == user.Id 
                        && gm.Group.CourseId == model.CourseId 
                        && gm.Status == "Confirmed")
                    .FirstOrDefaultAsync();

                if (existingMembership != null)
                {
                    errors.Add($"{user.Email} đã thuộc nhóm {existingMembership.Group.GroupCode}.");
                }
            }

            if (errors.Any())
            {
                response.Success = false;
                response.Message = "Một số thành viên đã thuộc nhóm khác.";
                response.Errors = errors;
                return response;
            }

            // 7. Tạo Group
            var group = new StudentGroup
            {
                CourseId = model.CourseId,
                GroupCode = model.GroupCode,
                Status = "Active",
                CreatedAt = DateTime.Now
            };

            _context.StudentGroups.Add(group);
            await _context.SaveChangesAsync();

            // 8. Tạo GroupMember với Status = Pending
            foreach (var user in users)
            {
                var groupMember = new GroupMember
                {
                    GroupId = group.Id,
                    UserId = user.Id,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };
                _context.GroupMembers.Add(groupMember);
            }

            await _context.SaveChangesAsync();

            // 9. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = currentUserId,
                Action = "CreateGroup",
                EntityName = "StudentGroup",
                EntityId = group.Id,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(new { group.GroupCode, MemberCount = users.Count }),
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = "Tạo nhóm thành công.";
            response.GroupId = group.Id;
            return response;
        }

        public async Task<List<PendingMembershipDto>> GetPendingMembershipsAsync(int userId)
        {
            var pendingMemberships = await _context.GroupMembers
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Course)
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Members)
                .Where(gm => gm.UserId == userId && gm.Status == "Pending")
                .Select(gm => new PendingMembershipDto
                {
                    GroupId = gm.GroupId,
                    GroupCode = gm.Group.GroupCode,
                    CourseName = gm.Group.Course.Name,
                    MemberCount = gm.Group.Members.Count,
                    CreatedAt = gm.CreatedAt
                })
                .ToListAsync();

            return pendingMemberships;
        }

        public async Task<ConfirmMembershipResponse> ConfirmMembershipAsync(int userId, int groupId)
        {
            var response = new ConfirmMembershipResponse();

            // 1. Tìm GroupMember
            var groupMember = await _context.GroupMembers
                .Include(gm => gm.Group)
                    .ThenInclude(g => g.Course)
                .FirstOrDefaultAsync(gm => gm.UserId == userId && gm.GroupId == groupId);

            if (groupMember == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy membership.";
                return response;
            }

            if (groupMember.Status == "Confirmed")
            {
                response.Success = false;
                response.Message = "Bạn đã confirm nhóm này rồi.";
                return response;
            }

            // 2. Kiểm tra user đã confirm nhóm khác trong cùng Course chưa
            var confirmedInCourse = await _context.GroupMembers
                .Include(gm => gm.Group)
                .Where(gm => gm.UserId == userId 
                    && gm.Group.CourseId == groupMember.Group.CourseId 
                    && gm.Status == "Confirmed")
                .FirstOrDefaultAsync();

            if (confirmedInCourse != null)
            {
                response.Success = false;
                response.Message = $"Bạn đã confirm nhóm {confirmedInCourse.Group.GroupCode} rồi.";
                return response;
            }

            // 3. Confirm membership
            groupMember.Status = "Confirmed";
            await _context.SaveChangesAsync();

            // 4. Ghi AuditLog
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = "ConfirmMembership",
                EntityName = "GroupMember",
                EntityId = groupMember.Id,
                OldValue = "Pending",
                NewValue = "Confirmed",
                CreatedAt = DateTime.Now
            };
            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            response.Success = true;
            response.Message = "Confirm membership thành công.";
            return response;
        }

        public async Task<EditGroupResponse> EditGroupAsync(EditGroupViewModel model, int currentUserId)
        {
            var response = new EditGroupResponse();
            var errors = new List<string>();

            // 1. Tìm Group
            var group = await _context.StudentGroups
                .Include(g => g.Course)
                    .ThenInclude(c => c.Semester)
                .Include(g => g.Members)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(g => g.Id == model.GroupId);

            if (group == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy nhóm.";
                return response;
            }

            // 2. Kiểm tra deadline
            if (DateTime.Now > group.Course.Semester.RegistrationDeadline)
            {
                response.Success = false;
                response.Message = "Đã quá deadline chỉnh sửa nhóm.";
                return response;
            }

            // 3. Kiểm tra currentUser có quyền edit không (phải là thành viên của nhóm)
            var isMember = group.Members.Any(m => m.UserId == currentUserId);
            if (!isMember)
            {
                response.Success = false;
                response.Message = "Bạn không có quyền chỉnh sửa nhóm này.";
                return response;
            }

            // 4. Xóa members
            foreach (var userIdToRemove in model.MembersToRemove)
            {
                var memberToRemove = group.Members.FirstOrDefault(m => m.UserId == userIdToRemove);
                if (memberToRemove != null)
                {
                    memberToRemove.Status = "Removed";
                    
                    // Ghi AuditLog
                    var auditLog = new AuditLog
                    {
                        UserId = currentUserId,
                        Action = "RemoveMember",
                        EntityName = "GroupMember",
                        EntityId = memberToRemove.Id,
                        OldValue = JsonSerializer.Serialize(new { memberToRemove.User.Email }),
                        NewValue = "Removed",
                        CreatedAt = DateTime.Now
                    };
                    _context.AuditLogs.Add(auditLog);
                }
            }

            // 5. Thêm members mới
            if (model.MembersToAdd.Any())
            {
                var usersToAdd = await _context.AppUsers
                    .Where(u => model.MembersToAdd.Contains(u.Email))
                    .ToListAsync();

                if (usersToAdd.Count != model.MembersToAdd.Count)
                {
                    errors.Add("Một số thành viên không tồn tại trong hệ thống.");
                }

                foreach (var user in usersToAdd)
                {
                    // Kiểm tra user đã thuộc nhóm khác chưa
                    var existingMembership = await _context.GroupMembers
                        .Include(gm => gm.Group)
                        .Where(gm => gm.UserId == user.Id 
                            && gm.Group.CourseId == group.CourseId 
                            && gm.Status == "Confirmed")
                        .FirstOrDefaultAsync();

                    if (existingMembership != null)
                    {
                        errors.Add($"{user.Email} đã thuộc nhóm {existingMembership.Group.GroupCode}.");
                        continue;
                    }

                    var newMember = new GroupMember
                    {
                        GroupId = group.Id,
                        UserId = user.Id,
                        Status = "Pending",
                        CreatedAt = DateTime.Now
                    };
                    _context.GroupMembers.Add(newMember);

                    // Ghi AuditLog
                    var auditLog = new AuditLog
                    {
                        UserId = currentUserId,
                        Action = "AddMember",
                        EntityName = "GroupMember",
                        EntityId = newMember.Id,
                        OldValue = null,
                        NewValue = JsonSerializer.Serialize(new { user.Email }),
                        CreatedAt = DateTime.Now
                    };
                    _context.AuditLogs.Add(auditLog);
                }
            }

            await _context.SaveChangesAsync();

            // 6. Validate số lượng thành viên (5-7) sau khi edit
            var activeMemberCount = await _context.GroupMembers
                .CountAsync(gm => gm.GroupId == group.Id && gm.Status != "Removed");

            if (activeMemberCount < 5 || activeMemberCount > 7)
            {
                errors.Add($"Số lượng thành viên phải từ 5 đến 7 người. Hiện tại: {activeMemberCount}");
            }

            if (errors.Any())
            {
                response.Success = false;
                response.Message = "Chỉnh sửa nhóm có lỗi.";
                response.Errors = errors;
                return response;
            }

            response.Success = true;
            response.Message = "Chỉnh sửa nhóm thành công.";
            return response;
        }
    }
}
