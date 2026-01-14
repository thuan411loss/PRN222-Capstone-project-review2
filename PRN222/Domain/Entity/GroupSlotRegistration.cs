namespace PRN222.Domain.Entity
{
    public class GroupSlotRegistration
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int TopicId { get; set; }
        public int SlotId { get; set; }
        public string Status { get; set; } = null!; // Pending / Accepted / Rejected
        public DateTime RegisteredAt { get; set; }

        public StudentGroup Group { get; set; } = null!;
        public Topic Topic { get; set; } = null!;
        public DefenseSlot Slot { get; set; } = null!;
    }
}
