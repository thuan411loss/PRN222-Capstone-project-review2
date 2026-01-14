namespace PRN222.ViewModels
{
    public class ConfirmMembershipViewModel
    {
        public int GroupId { get; set; }
    }

    public class PendingMembershipDto
    {
        public int GroupId { get; set; }
        public string GroupCode { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public int MemberCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ConfirmMembershipResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
    }
}
