namespace PRN222.ViewModels
{
    public class MyCapstoneDto
    {
        public GroupInfoDto? Group { get; set; }
        public TopicInfoDto? Topic { get; set; }
        public List<SlotRegistrationInfoDto> RegisteredSlots { get; set; } = new List<SlotRegistrationInfoDto>();
        public SlotRegistrationInfoDto? AcceptedSlot { get; set; }
    }

    public class GroupInfoDto
    {
        public int Id { get; set; }
        public string GroupCode { get; set; } = null!;
        public string Status { get; set; } = null!;
        public List<GroupMemberInfoDto> Members { get; set; } = new List<GroupMemberInfoDto>();
    }

    public class GroupMemberInfoDto
    {
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Status { get; set; } = null!;
    }

    public class TopicInfoDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string ShortDescription { get; set; } = null!;
        public string? DetailDescription { get; set; }
        public string Status { get; set; } = null!;
    }

    public class SlotRegistrationInfoDto
    {
        public int RegistrationId { get; set; }
        public int SlotId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public string Room { get; set; } = null!;
        public string Mode { get; set; } = null!;
        public string Status { get; set; } = null!; // Pending / Accepted / Rejected
        public DateTime RegisteredAt { get; set; }
    }
}
