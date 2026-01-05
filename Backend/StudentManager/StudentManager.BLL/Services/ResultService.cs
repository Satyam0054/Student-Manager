using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _repo;

        // Injects the Result repository for database access
        public ResultService(IResultRepository repo) { _repo = repo; }

        public async Task<IEnumerable<ResultModel>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            // Projects all entities into models using the helper method
            return data.Select(MapToModel);
        }

        public async Task<ResultModel?> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            // Returns null if not found, otherwise maps entity to model
            return data == null ? null : MapToModel(data);
        }

        public async Task<IEnumerable<ResultModel>> GetByStudentIdAsync(int userId)
        {
            // Retrieves all exam results specific to a student
            var data = await _repo.GetByStudentIdAsync(userId);
            return data.Select(MapToModel);
        }

        public async Task<IEnumerable<ResultModel>> GetByFacultyIdAsync(int userId)
        {
            // Retrieves results for all students in courses taught by this faculty
            var data = await _repo.GetByFacultyIdAsync(userId);
            return data.Select(MapToModel);
        }

        public async Task AddAsync(ResultModel m)
        {
            // Converts model to entity and persists the new exam result
            var entity = new Result
            {
                EnrollmentID = m.EnrollmentID,
                Marks = m.Marks
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(ResultModel m)
        {
            // Updates existing result details in the database
            var entity = new Result
            {
                ResultID = m.ResultID,
                EnrollmentID = m.EnrollmentID,
                Marks = m.Marks
            };
            await _repo.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);

        // Helper to flatten nested navigation properties (Student/Course details) into the model
        private ResultModel MapToModel(Result r)
        {
            return new ResultModel
            {
                ResultID = r.ResultID,
                EnrollmentID = r.EnrollmentID,
                Marks = r.Marks,
                // Safely navigates relationships to populate names, defaulting to "N/A" if null
                StudentName = r.Enrollment?.Student?.Name ?? "N/A",
                CourseName = r.Enrollment?.Course?.CourseName ?? "N/A",
                CourseCode = r.Enrollment?.Course?.CourseCode.ToString() ?? "N/A"
            };
        }
    }
}