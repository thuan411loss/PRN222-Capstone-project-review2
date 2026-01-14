using PRN222.ViewModels;

namespace PRN222.Services
{
    public interface ICouncilTopicService
    {
        Task<List<TopicReviewListDto>> GetTopicsForReviewAsync(int councilId);
        Task<TopicReviewDetailsDto?> GetTopicReviewDetailsAsync(int topicId);
        Task<TopicReviewResponse> ApproveTopicAsync(int topicId, int currentUserId);
        Task<TopicReviewResponse> RejectTopicAsync(int topicId, string comment, int currentUserId);
        Task<TopicReviewResponse> NeedEditTopicAsync(int topicId, string comment, int currentUserId);
    }
}
