using StudentManager.BLL.Models;

namespace StudentManager.BLL.Interfaces
{
    public interface IEnrollmentService
    {
        // Retrieves the complete list of all enrollments in the system
        Task<IEnumerable<EnrollmentModel>> GetAllAsync();

        // Fetches details of a single enrollment record by its ID
        Task<EnrollmentModel?> GetByIdAsync(int id);

        

        // Retrieves all courses associated with a specific student ID
        Task<IEnumerable<EnrollmentModel>> GetByStudentIdAsync(int studentId);

        // Retrieves all student enrollments for courses taught by a specific faculty member
        Task<IEnumerable<EnrollmentModel>> GetByFacultyIdAsync(int facultyId);

        

        // Creates a new enrollment record (registers a student for a course)
        Task AddAsync(EnrollmentModel model);

        // Updates existing enrollment details (e.g., status change)
        Task UpdateAsync(EnrollmentModel model);

        // Permanently removes an enrollment record (unenrolls student)
        Task DeleteAsync(int id);
    }
}