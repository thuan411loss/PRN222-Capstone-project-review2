using PRN222.ViewModels;

namespace PRN222.Services
{
    public interface ISlotService
    {
        Task<List<SlotDto>> GetAvailableSlotsForGroupAsync(int groupId, int currentUserId);
        Task<SlotRegistrationResponse> RegisterSlotAsync(int slotId, int currentUserId);
        Task<CancelSlotRegistrationResponse> CancelSlotRegistrationAsync(int registrationId, int currentUserId);
        Task<MyCapstoneDto?> GetMyCapstoneDataAsync(int currentUserId);
    }
}
