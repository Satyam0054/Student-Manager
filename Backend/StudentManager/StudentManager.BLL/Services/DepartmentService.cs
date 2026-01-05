using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;

        // Injects the Department repository for database access
        public DepartmentService(IDepartmentRepository repo) { _repo = repo; }

        public async Task<IEnumerable<DepartmentModel>> GetAllAsync()
        {
            // Fetches all entities and maps them to DepartmentModel DTOs
            var entities = await _repo.GetAllAsync();
            return entities.Select(e => new DepartmentModel
            {
                DepartmentID = e.DepartmentID,
                DepartmentName = e.DepartmentName
            });
        }

        public async Task<DepartmentModel?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            // Returns null if department not found, otherwise maps to model
            if (e == null) return null;
            return new DepartmentModel { DepartmentID = e.DepartmentID, DepartmentName = e.DepartmentName };
        }

        public async Task AddAsync(DepartmentModel model)
        {
            // Converts the model to an entity and persists it to the database
            var entity = new Department
            {
                DepartmentID = model.DepartmentID, // Maps ID (typically 0 for auto-increment)
                DepartmentName = model.DepartmentName
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(DepartmentModel model)
        {
            // Creates entity instance with updated data and saves changes
            var entity = new Department { DepartmentID = model.DepartmentID, DepartmentName = model.DepartmentName };
            await _repo.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            // Removes the department record via repository
            await _repo.DeleteAsync(id);
        }
    }
}