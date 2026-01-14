namespace PRN222.Domain.Entity
{
    public class AuditLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }          // có thể null nếu job hệ thống
        public string Action { get; set; } = null!; // CreateGroup / UpdateTopic / RegisterSlot ...
        public string EntityName { get; set; } = null!; // "StudentGroup", "Topic" ...
        public int? EntityId { get; set; }
        public string? OldValue { get; set; }     // JSON
        public string? NewValue { get; set; }     // JSON
        public DateTime CreatedAt { get; set; }

        public AppUser? User { get; set; }
    }
}
