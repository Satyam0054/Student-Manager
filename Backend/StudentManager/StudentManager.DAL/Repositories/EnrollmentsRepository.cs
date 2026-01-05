using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.DAL.Repositories
{
    public class EnrollmentsRepository : GenericRepository<Enrollments>, IEnrollmentsRepository
    {
        public EnrollmentsRepository(AppDbContext context) : base(context) { }

        public override async Task<IEnumerable<Enrollments>> GetAllAsync()
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();
        }

        public override async Task<Enrollments?> GetByIdAsync(int id)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.EnrollmentID == id);
        }

        

        public async Task<IEnumerable<Enrollments>> GetByStudentIdAsync(int userId)
        {
            //  Get the User's Email using the UserID
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return new List<Enrollments>(); // User not found

            //  Find the REAL Student ID using that Email
            var student = await _context.Student.FirstOrDefaultAsync(s => s.Email == user.Email);
            if (student == null) return new List<Enrollments>(); // Student profile not found

            //  Fetch enrollments using the correct Student ID
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.StudentID == student.StudentID)
                .ToListAsync();
        }

        public async Task<IEnumerable<Enrollments>> GetByFacultyIdAsync(int userId)
        {
            //  Get the User's Email using the UserID
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return new List<Enrollments>();

            //  Find the REAL Faculty ID using that Email
            var faculty = await _context.Faculty.FirstOrDefaultAsync(f => f.Email == user.Email);
            if (faculty == null) return new List<Enrollments>();

            //  Fetch enrollments where the Course is taught by this Faculty
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.Course != null && e.Course.FacultyID == faculty.FacultyID)
                .ToListAsync();
        }

        
        public async Task<int?> GetStudentIdByUserIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            var student = await _context.Student.FirstOrDefaultAsync(s => s.Email == user.Email);
            return student?.StudentID;
        }
    }
}