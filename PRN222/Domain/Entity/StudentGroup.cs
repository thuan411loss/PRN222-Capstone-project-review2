namespace PRN222.Domain.Entity
{
    public class StudentGroup
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string GroupCode { get; set; } = null!;
        public string Status { get; set; } = null!; // Active / Cancelled
        public DateTime CreatedAt { get; set; }

        public Course Course { get; set; } = null!;
        public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
        public ICollection<Topic> Topics { get; set; } = new List<Topic>();
        public ICollection<GroupSlotRegistration> SlotRegistrations { get; set; } = new List<GroupSlotRegistration>();
    }
}
