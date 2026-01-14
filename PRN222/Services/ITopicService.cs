using PRN222.Domain.ViewModels;

namespace PRN222.Services
{
    public interface ITopicService
    {
        Task<CreateTopicResponse> CreateTopicAsync(CreateTopicViewModel model, int currentUserId);
        Task<SubmitTopicResponse> SubmitTopicAsync(int topicId, int currentUserId);
    }
}
