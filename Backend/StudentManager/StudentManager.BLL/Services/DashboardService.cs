using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repo;
        public DashboardService(IDashboardRepository repo) { _repo = repo; }

        public async Task<DashboardModel> GetDashboardStatsAsync()
        {
            // 1. Get raw data from DAL
            var data = await _repo.GetStatsAsync();

            // 2. Map to BLL Model
            return new DashboardModel
            {
                TotalStudents = data.StudentCount,
                TotalCourses = data.CourseCount,
                TotalFaculties = data.FacultyCount,
                TotalDepartments = data.DeptCount
            };
        }
    }
}