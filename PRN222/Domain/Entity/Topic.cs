namespace PRN222.Domain.Entity
{
    public class Topic
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string ShortDescription { get; set; } = null!;
        public string? DetailDescription { get; set; }
        public string Status { get; set; } = null!; // Draft / Sent / Approved / Rejected / NeedEdit
        public DateTime CreatedAt { get; set; }

        public StudentGroup Group { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public ICollection<GroupSlotRegistration> SlotRegistrations { get; set; } = new List<GroupSlotRegistration>();
    }
}
