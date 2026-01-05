using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface IFacultyService
    {
        // Retrieves the complete list of faculty members
        Task<IEnumerable<FacultyModel>> GetAllAsync();

        // Fetches specific faculty details by unique ID
        Task<FacultyModel?> GetByIdAsync(int id);

        // Adds a new faculty record to the database
        Task AddAsync(FacultyModel model);

        // Updates existing faculty information
        Task UpdateAsync(FacultyModel model);

        // Permanently removes a faculty record
        Task DeleteAsync(int id);
    }
}