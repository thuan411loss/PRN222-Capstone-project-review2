using PRN222.ViewModels;

namespace PRN222.Services
{
    public interface IAdminService
    {
        // Configuration
        Task<int> CreateSemesterAsync(CreateSemesterViewModel model, int adminId);
        Task<int> CreateCourseAsync(CreateCourseViewModel model, int adminId);
        Task<int> CreateCouncilAsync(CreateCouncilViewModel model, int adminId);
        Task<bool> AddCouncilMemberAsync(AddCouncilMemberViewModel model, int adminId);

        // Exceptions
        Task<bool> ChangeCouncilForGroupAsync(ChangeCouncilViewModel model, int adminId);
        Task<bool> ForceChangeSlotAsync(AdminChangeSlotViewModel model, int adminId);
    }
}
