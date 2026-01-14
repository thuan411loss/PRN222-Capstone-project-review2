namespace PRN222.ViewModels
{
    public class CreateSlotViewModel
    {
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public string Room { get; set; } = null!;
        public string Mode { get; set; } = null!; // Online / Offline
        public int MaxGroup { get; set; }
    }
}
