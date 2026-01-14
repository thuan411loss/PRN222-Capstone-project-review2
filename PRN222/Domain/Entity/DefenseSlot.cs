namespace PRN222.Domain.Entity
{
    public class DefenseSlot
    {
        public int Id { get; set; }
        public int CouncilId { get; set; }
        public DateOnly Date { get; set; }      // hoặc DateTime nếu bạn muốn
        public TimeOnly StartTime { get; set; } // hoặc DateTime
        public string Room { get; set; } = null!;
        public string Mode { get; set; } = null!; // Online / Offline
        public int MaxGroup { get; set; }
        public string Status { get; set; } = null!; // Active / Closed / Cancelled ...

        public Council Council { get; set; } = null!;
        public ICollection<GroupSlotRegistration> GroupRegistrations { get; set; } = new List<GroupSlotRegistration>();
    }
}
