using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface ICourseService
    {
        

        // Retrieves complete list of courses without filtering
        Task<IEnumerable<CourseModel>> GetAllAsync();

        // Fetches a single course details by its unique identifier
        Task<CourseModel?> GetByIdAsync(int id);

        // Persists a new course record to the database
        Task AddAsync(CourseModel model);

        // Modifies details of an existing course
        Task UpdateAsync(CourseModel model);

        // Removes a course record permanently
        Task DeleteAsync(int id);

        
        // Retrieves a specific page of courses with search filtering and total count for pagination
        Task<(IEnumerable<CourseModel> Courses, int TotalCount)> GetPagedAsync(int page, int pageSize, string searchText);
    }
}