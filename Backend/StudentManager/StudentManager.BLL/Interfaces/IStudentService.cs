using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface IStudentService
    {
        // Standard CRUD

        // Retrieves the complete list of students
        Task<IEnumerable<StudentModel>> GetAllAsync();

        // Fetches specific student details by unique ID
        Task<StudentModel?> GetByIdAsync(int id);

        // Registers a new student in the system
        Task AddAsync(StudentModel student);

        // Updates existing student information
        Task UpdateAsync(StudentModel student);

        // Permanently removes a student record
        Task DeleteAsync(int id);

       
        // Retrieves a specific page of students with search filtering and total count
        Task<PagedResult<StudentModel>> GetPagedAsync(int page, int pageSize, string search);
    }
}