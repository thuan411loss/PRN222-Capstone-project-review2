namespace PRN222.Domain.Entity
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!; // Student / Council / Admin
        public int? DepartmentId { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
        public ICollection<CouncilMember> CouncilMembers { get; set; } = new List<CouncilMember>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
