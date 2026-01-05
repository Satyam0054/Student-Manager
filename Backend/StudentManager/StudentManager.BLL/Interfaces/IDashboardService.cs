using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface IDashboardService
    {
        // Asynchronously retrieves aggregated statistics (counts) for the dashboard view
        Task<DashboardModel> GetDashboardStatsAsync();
    }
}