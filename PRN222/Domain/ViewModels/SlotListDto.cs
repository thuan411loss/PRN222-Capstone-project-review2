namespace PRN222.ViewModels
{
    public class SlotListDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public string Room { get; set; } = null!;
        public string Mode { get; set; } = null!;
        public int MaxGroup { get; set; }
        public int RegistrationCount { get; set; }
        public string Status { get; set; } = null!;
    }
}
