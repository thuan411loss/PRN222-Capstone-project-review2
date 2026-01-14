namespace PRN222.ViewModels
{
    public class CreateGroupViewModel
    {
        public int CourseId { get; set; }
        public string GroupCode { get; set; } = null!;
        public List<string> MemberIdentifiers { get; set; } = new List<string>(); // MSSV hoặc Email
    }

    public class CreateGroupResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public int? GroupId { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
