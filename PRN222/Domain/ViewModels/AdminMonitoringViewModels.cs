namespace PRN222.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalGroups { get; set; }
        public int ApprovedTopics { get; set; }
        public int PendingTopics { get; set; }
        public int RejectedTopics { get; set; }
        public List<CourseGroupCountDto> GroupsPerCourse { get; set; } = new();
        public int TotalSlots { get; set; }
        public int FullSlots { get; set; }
        public int AvailableSlots { get; set; }
    }

    public class CourseGroupCountDto
    {
        public string CourseCode { get; set; } = null!;
        public int GroupCount { get; set; }
    }

    public class LogSearchViewModel
    {
        public int? UserId { get; set; }
        public string? Action { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class LogDetailsDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public int EntityId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
