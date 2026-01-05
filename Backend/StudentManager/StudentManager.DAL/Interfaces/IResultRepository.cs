using StudentManager.DAL.Entities;

namespace StudentManager.DAL.Interfaces
{
    public interface IResultRepository : IGenericRepository<Result>
    {
        Task<IEnumerable<Result>> GetByStudentIdAsync(int userId);
        Task<IEnumerable<Result>> GetByFacultyIdAsync(int userId);
    }
}