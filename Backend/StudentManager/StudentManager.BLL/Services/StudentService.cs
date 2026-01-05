using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        // Injects the Student repository via Constructor Injection
        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        // 1. NEW PAGINATION METHOD
        public async Task<PagedResult<StudentModel>> GetPagedAsync(int page, int pageSize, string search)
        {
            // Retrieves raw paginated entities and total count from the repository
            var result = await _repo.GetPagedStudentsAsync(page, pageSize, search);

            // Converts database entities to UI-friendly models, handling null Department references
            var models = result.Data.Select(e => new StudentModel
            {
                StudentID = e.StudentID,
                Name = e.Name,
                Email = e.Email,
                Address = e.Address,
                ContactDetails = e.ContactDetails,
                DateOfBirth = e.DateOfBirth,
                Semester = e.Semester,
                DepartmentID = e.DepartmentID,
                // Crucial: Safely navigates the relationship to get Department Name or defaults to "N/A"
                DepartmentName = e.Department != null ? e.Department.DepartmentName : "N/A"
            });

            // Returns the data wrapped in a PagedResult object for the frontend grid
            return new PagedResult<StudentModel>
            {
                Data = models,
                TotalCount = result.Total,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        // 2. EXISTING METHODS (Kept standard)
        public async Task<IEnumerable<StudentModel>> GetAllAsync()
        {
            // Fetches all student records and projects them into models
            var entities = await _repo.GetAllAsync();
            return entities.Select(e => new StudentModel
            {
                StudentID = e.StudentID,
                Name = e.Name,
                Email = e.Email,
                Address = e.Address,
                ContactDetails = e.ContactDetails,
                DateOfBirth = e.DateOfBirth,
                Semester = e.Semester,
                DepartmentID = e.DepartmentID,
                DepartmentName = e.Department != null ? e.Department.DepartmentName : "N/A"
            });
        }

        public async Task<StudentModel?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            // Returns null if the student doesn't exist, otherwise maps to model
            if (e == null) return null;

            return new StudentModel
            {
                StudentID = e.StudentID,
                Name = e.Name,
                Email = e.Email,
                Address = e.Address,
                ContactDetails = e.ContactDetails,
                DateOfBirth = e.DateOfBirth,
                Semester = e.Semester,
                DepartmentID = e.DepartmentID,
                DepartmentName = e.Department != null ? e.Department.DepartmentName : "N/A"
            };
        }

        public async Task AddAsync(StudentModel m)
        {
            // Maps the incoming model to a Student entity for database insertion
            var entity = new Student
            {
                StudentID = m.StudentID, // Manual ID assignment
                Name = m.Name,
                Email = m.Email,
                Address = m.Address,
                ContactDetails = m.ContactDetails,
                DateOfBirth = m.DateOfBirth,
                Semester = m.Semester,
                DepartmentID = m.DepartmentID
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(StudentModel m)
        {
            // Creates an entity instance with updated values to save changes
            var entity = new Student
            {
                StudentID = m.StudentID,
                Name = m.Name,
                Email = m.Email,
                Address = m.Address,
                ContactDetails = m.ContactDetails,
                DateOfBirth = m.DateOfBirth,
                Semester = m.Semester,
                DepartmentID = m.DepartmentID
            };
            await _repo.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            // Removes the student record from the database
            await _repo.DeleteAsync(id);
        }
    }
}