namespace PRN222.Domain.Entity
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; } = null!; // TopicApproved / SlotAccepted / ...
        public string Content { get; set; } = null!;
        public string? RelatedEntityType { get; set; } // Topic / Slot / Group ...
        public int? RelatedEntityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }

        public AppUser User { get; set; } = null!;
    }
}
