namespace PRN222.Domain.Entity
{
    public class GroupMember
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; } = null!; // Pending / Confirmed / Removed
        public DateTime CreatedAt { get; set; }

        public StudentGroup Group { get; set; } = null!;
        public AppUser User { get; set; } = null!;
    }
}
