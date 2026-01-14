namespace PRN222.Domain.ViewModels
{
    public class SubmitTopicViewModel
    {
        public int TopicId { get; set; }
    }

    public class SubmitTopicResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public List<string> Errors { get; set; } = new List<string>();
    }
}
