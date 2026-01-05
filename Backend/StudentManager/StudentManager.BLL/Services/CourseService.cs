using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICoursesRepository _repo;

        // Injects the course repository to handle database interactions
        public CourseService(ICoursesRepository repo) { _repo = repo; }

        public async Task<IEnumerable<CourseModel>> GetAllAsync()
        {
            // Fetches all entities and projects them into models, handling potential null Faculty references
            var entities = await _repo.GetAllAsync();
            return entities.Select(e => new CourseModel
            {
                CourseID = e.CourseID,
                CourseCode = e.CourseCode,
                CourseName = e.CourseName,
                FacultyID = e.FacultyID,
                FacultyName = e.Faculty != null ? e.Faculty.Name : "N/A"
            });
        }

        public async Task<CourseModel?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            // Returns null immediately if the course does not exist
            if (e == null) return null;

            // Maps the found entity to a CourseModel
            return new CourseModel
            {
                CourseID = e.CourseID,
                CourseCode = e.CourseCode,
                CourseName = e.CourseName,
                FacultyID = e.FacultyID,
                FacultyName = e.Faculty != null ? e.Faculty.Name : "N/A"
            };
        }

        // --- NEW METHOD START: IMPLEMENTS SEARCH VIA STORED PROCEDURE ---
        public async Task<(IEnumerable<CourseModel> Courses, int TotalCount)> GetPagedAsync(int page, int pageSize, string searchText)
        {
            // 1. Calls the repository to execute the Stored Procedure for server-side pagination
            var result = await _repo.GetPagedAsync(page, pageSize, searchText);

            // 2. Maps the raw SP result types to the standard CourseModel
            var mappedCourses = result.Items.Select(x => new CourseModel
            {
                CourseID = x.CourseID,
                CourseCode = x.CourseCode,
                CourseName = x.CourseName,
                FacultyID = x.FacultyID,
                FacultyName = x.FacultyName, // Already joined in SP
                TotalCount = x.TotalCount    // Passed from SP
            });

            // Returns a Tuple containing the list of courses and the total record count
            return (mappedCourses, result.TotalCount);
        }
        // --- NEW METHOD END ---

        public async Task AddAsync(CourseModel m)
        {
            // Converts the model back to an entity for database insertion
            var entity = new Courses
            {
                CourseID = m.CourseID,
                CourseCode = m.CourseCode,
                CourseName = m.CourseName,
                FacultyID = m.FacultyID
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(CourseModel m) => await _repo.UpdateAsync(new Courses { CourseID = m.CourseID, CourseCode = m.CourseCode, CourseName = m.CourseName, FacultyID = m.FacultyID });

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }
}