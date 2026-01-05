using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface IDepartmentService
    {
        // Retrieves the complete list of departments
        Task<IEnumerable<DepartmentModel>> GetAllAsync();

        // Fetches specific department details by unique ID
        Task<DepartmentModel?> GetByIdAsync(int id);

        // Adds a new department record to the database
        Task AddAsync(DepartmentModel model);

        // Updates existing department information
        Task UpdateAsync(DepartmentModel model);

        // Permanently removes a department record
        Task DeleteAsync(int id);
    }
}