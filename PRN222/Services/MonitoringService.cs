using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Context;
using PRN222.ViewModels;

namespace PRN222.Services
{
    public class MonitoringService : IMonitoringService
    {
        private readonly AppDbContext _context;

        public MonitoringService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetDashboardStatsAsync()
        {
            var totalGroups = await _context.StudentGroups.CountAsync();
            var topics = await _context.Topics.ToListAsync();
            
            var groupsPerCourse = await _context.Courses
                .Select(c => new CourseGroupCountDto
                {
                    CourseCode = c.Code,
                    GroupCount = c.StudentGroups.Count
                }).ToListAsync();

            var totalSlots = await _context.DefenseSlots.CountAsync();
            var slots = await _context.DefenseSlots
                .Include(s => s.GroupRegistrations)
                .ToListAsync();

            var fullSlots = slots.Count(s => s.GroupRegistrations.Count(r => r.Status == "Accepted") >= s.MaxGroup);

            return new DashboardViewModel
            {
                TotalGroups = totalGroups,
                ApprovedTopics = topics.Count(t => t.Status == "Approved"),
                PendingTopics = topics.Count(t => t.Status == "Sent"),
                RejectedTopics = topics.Count(t => t.Status == "Rejected"),
                GroupsPerCourse = groupsPerCourse,
                TotalSlots = totalSlots,
                FullSlots = fullSlots,
                AvailableSlots = totalSlots - fullSlots
            };
        }

        public async Task<List<LogDetailsDto>> SearchLogsAsync(LogSearchViewModel model)
        {
            var query = _context.AuditLogs
                .Include(l => l.User)
                .AsQueryable();

            if (model.UserId.HasValue)
                query = query.Where(l => l.UserId == model.UserId.Value);

            if (!string.IsNullOrEmpty(model.Action))
                query = query.Where(l => l.Action.Contains(model.Action));

            if (model.FromDate.HasValue)
                query = query.Where(l => l.CreatedAt >= model.FromDate.Value);

            if (model.ToDate.HasValue)
                query = query.Where(l => l.CreatedAt <= model.ToDate.Value);

            return await query
                .OrderByDescending(l => l.CreatedAt)
                .Select(l => new LogDetailsDto
                {
                    Id = l.Id,
                    UserName = l.User != null ? l.User.FullName : "System",
                    Action = l.Action,
                    EntityName = l.EntityName,
                    EntityId = l.EntityId ?? 0,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    CreatedAt = l.CreatedAt
                }).ToListAsync();
        }
    }
}
