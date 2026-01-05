using StudentManager.DAL.Entities;

namespace StudentManager.DAL.Interfaces
{
    // Inherits standard CRUD methods specifically for the Courses entity
    public interface ICoursesRepository : IGenericRepository<Courses>
    {
        // Retrieves paginated course data and total count using a custom result type
        Task<(IEnumerable<CourseSpResult> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string searchText);
    }
}