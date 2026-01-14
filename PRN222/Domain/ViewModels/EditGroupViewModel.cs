namespace PRN222.ViewModels
{
    public class EditGroupViewModel
    {
        public int GroupId { get; set; }
        public List<string> MembersToAdd { get; set; } = new List<string>(); // MSSV hoặc Email
        public List<int> MembersToRemove { get; set; } = new List<int>(); // UserId
    }

    public class EditGroupResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public List<string> Errors { get; set; } = new List<string>();
    }
}
