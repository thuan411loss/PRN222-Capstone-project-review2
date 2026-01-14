namespace PRN222.ViewModels
{
    public class SlotDetailsDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public string Room { get; set; } = null!;
        public string Mode { get; set; } = null!;
        public int MaxGroup { get; set; }
        public string Status { get; set; } = null!;
        public string CouncilName { get; set; } = null!;
        public List<GroupRegistrationDto> Registrations { get; set; } = new List<GroupRegistrationDto>();
    }

    public class GroupRegistrationDto
    {
        public int RegistrationId { get; set; }
        public int GroupId { get; set; }
        public string GroupCode { get; set; } = null!;
        public string TopicTitle { get; set; } = null!;
        public string RegistrationStatus { get; set; } = null!; // Pending / Accepted / Rejected
        public DateTime RegisteredAt { get; set; }
        public List<string> MemberEmails { get; set; } = new List<string>();
    }
}
