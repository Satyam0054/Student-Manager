using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentsRepository _repo;

        // Injects repository for database operations
        public EnrollmentService(IEnrollmentsRepository repo) { _repo = repo; }

        public async Task<IEnumerable<EnrollmentModel>> GetAllAsync()
        {
            var entities = await _repo.GetAllAsync();
            // Projects all entities to models using the helper method
            return entities.Select(MapToModel);
        }

        public async Task<EnrollmentModel?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            // Returns null if not found, otherwise maps to model
            return e == null ? null : MapToModel(e);
        }

        // --- FILTERED GET METHODS ---

        public async Task<IEnumerable<EnrollmentModel>> GetByStudentIdAsync(int studentId)
        {
            // Fetches enrollments specific to a student (Repository handles internal ID resolution)
            var entities = await _repo.GetByStudentIdAsync(studentId);
            return entities.Select(MapToModel);
        }

        public async Task<IEnumerable<EnrollmentModel>> GetByFacultyIdAsync(int facultyId)
        {
            // Fetches enrollments for all courses taught by the faculty member
            var entities = await _repo.GetByFacultyIdAsync(facultyId);
            return entities.Select(MapToModel);
        }

        // ---------------------------

        public async Task AddAsync(EnrollmentModel m)
        {
            // --- ID TRANSLATION LOGIC ---
            // Frontend sends UserID; we must resolve the actual StudentID (Primary Key) before saving
            if (m.StudentID.HasValue)
            {
                var realStudentId = await _repo.GetStudentIdByUserIdAsync(m.StudentID.Value);

                if (realStudentId == null)
                {
                    // Throws error if User exists but has no linked Student profile (Data integrity check)
                    throw new Exception("Student profile not found for this user. Please check if Emails match in User and Student tables.");
                }

                // Swaps UserID with the correct StudentID for database insertion
                m.StudentID = realStudentId;
            }
            // ---------------------------------------------

            var entity = new Enrollments
            {
                StudentID = m.StudentID,
                CourseID = m.CourseID,
                EnrollmentStatus = m.EnrollmentStatus,
                DateOfEnrollment = m.DateOfEnrollment
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(EnrollmentModel m) =>
            // Updates existing enrollment record
            await _repo.UpdateAsync(new Enrollments
            {
                EnrollmentID = m.EnrollmentID,
                StudentID = m.StudentID,
                CourseID = m.CourseID,
                EnrollmentStatus = m.EnrollmentStatus,
                DateOfEnrollment = m.DateOfEnrollment
            });

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);

        // Helper to centralize mapping and handle null navigation properties (Student/Course names)
        private EnrollmentModel MapToModel(Enrollments e)
        {
            return new EnrollmentModel
            {
                EnrollmentID = e.EnrollmentID,
                StudentID = e.StudentID,
                CourseID = e.CourseID,
                EnrollmentStatus = e.EnrollmentStatus,
                DateOfEnrollment = e.DateOfEnrollment,
                StudentName = e.Student != null ? e.Student.Name : "N/A",
                CourseName = e.Course != null ? e.Course.CourseName : "N/A"
            };
        }
    }
}