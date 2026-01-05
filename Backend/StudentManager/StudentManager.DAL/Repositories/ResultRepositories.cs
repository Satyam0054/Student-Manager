using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.DAL.Repositories
{
    public class ResultRepository : GenericRepository<Result>, IResultRepository
    {
        public ResultRepository(AppDbContext context) : base(context) { }

        public override async Task<IEnumerable<Result>> GetAllAsync()
        {
            return await _context.Result
                .Include(r => r.Enrollment).ThenInclude(e => e.Student)
                .Include(r => r.Enrollment).ThenInclude(e => e.Course)
                .ToListAsync();
        }

        public override async Task<Result?> GetByIdAsync(int id)
        {
            return await _context.Result
                .Include(r => r.Enrollment).ThenInclude(e => e.Student)
                .Include(r => r.Enrollment).ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(r => r.ResultID == id);
        }

        public async Task<IEnumerable<Result>> GetByStudentIdAsync(int userId)
        {
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return new List<Result>();

            var student = await _context.Student.FirstOrDefaultAsync(s => s.Email == user.Email);
            if (student == null) return new List<Result>();

            //  Fetch Results for this Student
            return await _context.Result
                .Include(r => r.Enrollment).ThenInclude(e => e.Student)
                .Include(r => r.Enrollment).ThenInclude(e => e.Course)
                .Where(r => r.Enrollment != null && r.Enrollment.StudentID == student.StudentID)
                .ToListAsync();
        }

        public async Task<IEnumerable<Result>> GetByFacultyIdAsync(int userId)
        {
           
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return new List<Result>();

            
            var faculty = await _context.Faculty.FirstOrDefaultAsync(f => f.Email == user.Email);
            if (faculty == null) return new List<Result>();

            //  Fetch Results for courses taught by this Faculty
            return await _context.Result
                .Include(r => r.Enrollment).ThenInclude(e => e.Student)
                .Include(r => r.Enrollment).ThenInclude(e => e.Course)
                .Where(r => r.Enrollment != null &&
                            r.Enrollment.Course != null &&
                            r.Enrollment.Course.FacultyID == faculty.FacultyID)
                .ToListAsync();
        }
    }
}