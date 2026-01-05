using StudentManager.DAL.Entities;

namespace StudentManager.DAL.Interfaces
{
    public interface IEnrollmentsRepository : IGenericRepository<Enrollments>
    {
        Task<IEnumerable<Enrollments>> GetByStudentIdAsync(int userId);
        Task<IEnumerable<Enrollments>> GetByFacultyIdAsync(int userId);

        // --- NEW HELPER METHOD ---
        Task<int?> GetStudentIdByUserIdAsync(int userId);
    }
}