using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface IResultService
    {
        // Retrieves the complete list of all exam results
        Task<IEnumerable<ResultModel>> GetAllAsync();

        // Fetches specific result details by unique ID
        Task<ResultModel?> GetByIdAsync(int id);

        // Retrieves all exam results associated with a specific student
        Task<IEnumerable<ResultModel>> GetByStudentIdAsync(int userId);

        // Retrieves results for all students in courses taught by this faculty
        Task<IEnumerable<ResultModel>> GetByFacultyIdAsync(int userId);

        // Adds a new exam result/grade to the database
        Task AddAsync(ResultModel model);

        // Updates an existing result (e.g., modifying a grade)
        Task UpdateAsync(ResultModel model);

        // Permanently removes a result record
        Task DeleteAsync(int id);
    }
}