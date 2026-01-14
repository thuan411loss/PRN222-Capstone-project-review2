using PRN222.ViewModels;

namespace PRN222.Services
{
    public interface ICouncilSlotService
    {
        Task<List<SlotListDto>> GetSlotsByCouncilAsync(int councilId);
        Task<CreateSlotResponse> CreateSlotAsync(CreateSlotViewModel model, int councilId, int currentUserId);
        Task<SlotDetailsDto?> GetSlotDetailsAsync(int slotId, int currentUserId);
        Task<RegistrationActionResponse> ApproveRegistrationAsync(int registrationId, int currentUserId);
        Task<RegistrationActionResponse> RejectRegistrationAsync(int registrationId, int currentUserId);
    }
}
