using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.DAL.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;
        public DashboardRepository(AppDbContext context) { _context = context; }

        public async Task<DashboardData> GetStatsAsync()
        {
            return new DashboardData
            {
                
                StudentCount = await _context.Student.CountAsync(),
                CourseCount = await _context.Courses.CountAsync(),
                FacultyCount = await _context.Faculty.CountAsync(),
                DeptCount = await _context.Department.CountAsync()
            };
        }
    }
}