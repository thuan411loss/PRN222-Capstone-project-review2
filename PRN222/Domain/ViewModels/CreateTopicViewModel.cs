namespace PRN222.Domain.ViewModels
{
    public class CreateTopicViewModel
    {
        public int GroupId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string ShortDescription { get; set; } = null!;
        public string? DetailDescription { get; set; }
        public bool SubmitToCouncil { get; set; } // true = Sent, false = Draft
    }

    public class CreateTopicResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public int? TopicId { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
