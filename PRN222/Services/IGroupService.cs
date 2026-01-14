using PRN222.Domain.Entity;
using PRN222.ViewModels;

namespace PRN222.Services
{
    public interface IGroupService
    {
        Task<CreateGroupResponse> CreateGroupAsync(CreateGroupViewModel model, int currentUserId);
        Task<List<PendingMembershipDto>> GetPendingMembershipsAsync(int userId);
        Task<ConfirmMembershipResponse> ConfirmMembershipAsync(int userId, int groupId);
        Task<EditGroupResponse> EditGroupAsync(EditGroupViewModel model, int currentUserId);
    }
}
