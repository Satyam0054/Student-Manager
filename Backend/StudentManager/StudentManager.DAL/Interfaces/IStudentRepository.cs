using StudentManager.DAL.Entities;

namespace StudentManager.DAL.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        
        Task<(IEnumerable<Student> Data, int Total)> GetPagedStudentsAsync(int page, int pageSize, string search);
    }
}