namespace PRN222.Domain.Entity
{
    public class CouncilMember
    {
        public int Id { get; set; }
        public int CouncilId { get; set; }
        public int UserId { get; set; }
        public string RoleInCouncil { get; set; } = null!; // Chair / Member / Secretary

        public Council Council { get; set; } = null!;
        public AppUser User { get; set; } = null!;
    }
}
