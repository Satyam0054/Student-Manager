using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.DAL.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(AppDbContext context) : base(context) { }

        // GetAll for dropdowns/simpler lists
        public override async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Student
                .Include(s => s.Department)
                .ToListAsync();
        }

        //  GetById for editing
        public override async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Student
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.StudentID == id);
        }

        //  The Pagination Logic
        public async Task<(IEnumerable<Student> Data, int Total)> GetPagedStudentsAsync(int page, int pageSize, string search)
        {
            
            var query = _context.Student.Include(s => s.Department).AsQueryable();

            //  FILTERING (Search)
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(s => s.Name.ToLower().Contains(search) ||
                                         s.Email.ToLower().Contains(search));
            }

            // COUNTING (Total records *before* slicing)
            int totalCount = await query.CountAsync();

            // PAGING (Skip and Take)
            var data = await query
                .OrderBy(s => s.StudentID) // SQL requires OrderBy before Skip
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }
    }
}