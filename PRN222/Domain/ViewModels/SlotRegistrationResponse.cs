namespace PRN222.ViewModels
{
    public class SlotRegistrationResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public int? RegistrationId { get; set; }
        public List<string>? Errors { get; set; }
    }
}
