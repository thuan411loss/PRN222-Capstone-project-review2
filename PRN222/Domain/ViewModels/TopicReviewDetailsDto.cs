namespace PRN222.ViewModels
{
    public class TopicReviewDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string ShortDescription { get; set; } = null!;
        public string? DetailDescription { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        
        public GroupInfoForReviewDto Group { get; set; } = null!;
    }

    public class GroupInfoForReviewDto
    {
        public int Id { get; set; }
        public string GroupCode { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public List<MemberInfoDto> Members { get; set; } = new List<MemberInfoDto>();
    }

    public class MemberInfoDto
    {
        public int UserId { get; set; }
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
