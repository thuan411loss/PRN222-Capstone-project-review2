using PRN222.ViewModels;

namespace PRN222.Services
{
    public interface IMonitoringService
    {
        Task<DashboardViewModel> GetDashboardStatsAsync();
        Task<List<LogDetailsDto>> SearchLogsAsync(LogSearchViewModel model);
    }
}
