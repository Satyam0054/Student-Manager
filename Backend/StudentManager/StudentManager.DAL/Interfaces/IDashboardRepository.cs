using StudentManager.DAL.Entities; 

namespace StudentManager.DAL.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardData> GetStatsAsync();
    }
}