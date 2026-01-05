using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.DAL.Repositories
{
    public class FacultyRepository : GenericRepository<Faculty>, IFacultyRepository
    {
        public FacultyRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Faculty>> GetAllAsync()
        {
            return await _context.Faculty
                .Include(f => f.Department)
                .ToListAsync();
        }

        public override async Task<Faculty?> GetByIdAsync(int id)
        {
            return await _context.Faculty
                .Include(f => f.Department)
                .FirstOrDefaultAsync(f => f.FacultyID == id);
        }
    }
}