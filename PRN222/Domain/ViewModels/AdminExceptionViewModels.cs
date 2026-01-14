namespace PRN222.ViewModels
{
    public class ChangeCouncilViewModel
    {
        public int GroupId { get; set; }
        public int NewCouncilId { get; set; }
    }

    public class AdminChangeSlotViewModel
    {
        public int RegistrationId { get; set; }
        public int NewSlotId { get; set; }
        public string Reason { get; set; } = null!;
    }
}
