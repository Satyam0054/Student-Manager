using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository _repo;

        // Injects the Faculty repository to handle database interactions
        public FacultyService(IFacultyRepository repo) { _repo = repo; }

        public async Task<IEnumerable<FacultyModel>> GetAllAsync()
        {
            // Fetches all faculty entities and maps them to models including department names
            var entities = await _repo.GetAllAsync();
            return entities.Select(e => new FacultyModel
            {
                FacultyID = e.FacultyID,
                Name = e.Name,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                Designation = e.Designation,
                DateOfJoining = e.DateOfJoining,
                Address = e.Address,
                DepartmentID = e.DepartmentID,
                DepartmentName = e.Department != null ? e.Department.DepartmentName : "N/A"
            });
        }

        public async Task<FacultyModel?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            // Returns null if faculty not found, otherwise maps entity to DTO
            if (e == null) return null;

            return new FacultyModel
            {
                FacultyID = e.FacultyID,
                Name = e.Name,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                Designation = e.Designation,
                DateOfJoining = e.DateOfJoining,
                Address = e.Address,
                DepartmentID = e.DepartmentID,
                DepartmentName = e.Department != null ? e.Department.DepartmentName : "N/A"
            };
        }

        public async Task AddAsync(FacultyModel m)
        {
            // Converts the model to an entity and persists the new faculty record
            var entity = new Faculty
            {
                // FacultyID is usually auto-generated, so we often skip setting it here for inserts
                Name = m.Name,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                Designation = m.Designation,
                DateOfJoining = m.DateOfJoining,
                Address = m.Address,
                DepartmentID = m.DepartmentID
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(FacultyModel m)
        {
            // Updates an existing faculty member's details in the database
            var entity = new Faculty
            {
                FacultyID = m.FacultyID,
                Name = m.Name,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                Designation = m.Designation,
                DateOfJoining = m.DateOfJoining,
                Address = m.Address,
                DepartmentID = m.DepartmentID
            };
            await _repo.UpdateAsync(entity);
        }

        // Permanently removes a faculty record by its unique identifier
        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }
}