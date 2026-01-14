namespace PRN222.ViewModels
{
    public class SlotDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public string Room { get; set; } = null!;
        public string Mode { get; set; } = null!; // Online / Offline
        public int MaxGroup { get; set; }
        public int CurrentRegistrations { get; set; }
        public bool IsFull { get; set; }
        public bool HasTimeConflict { get; set; }
        public string CouncilName { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
