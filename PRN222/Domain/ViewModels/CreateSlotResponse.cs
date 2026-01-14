namespace PRN222.ViewModels
{
    public class CreateSlotResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public int? SlotId { get; set; }
    }
}
