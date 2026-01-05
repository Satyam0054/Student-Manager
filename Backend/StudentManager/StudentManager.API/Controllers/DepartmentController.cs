using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using Microsoft.AspNetCore.Authorization;

namespace StudentManager.API.Controllers
{
    // Sets base route to 'api/Department' and enforces authentication
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        // Injects the business logic service via Dependency Injection
        public DepartmentController(IDepartmentService service) { _service = service; }

        // Everyone (Student & Faculty) can view the list
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 5, string? search = "")
        {
            // Retrieves all data to perform in-memory filtering and pagination
            var allData = await _service.GetAllAsync();

            // Filters the list if a search term is provided
            if (!string.IsNullOrEmpty(search))
            {
                allData = allData.Where(d => d.DepartmentName.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var totalCount = allData.Count();

            // Calculates items to skip and take for the current page
            var pagedData = allData
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Returns total count and current page data for the frontend grid
            return Ok(new { TotalCount = totalCount, Data = pagedData });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        // --- RESTRICTED ROUTES (Faculty Only) ---

        // Secure endpoint: Only users with 'Faculty' role can create departments
        [Authorize(Roles = "Faculty")]
        [HttpPost]
        public async Task<IActionResult> Create(DepartmentModel model)
        {
            await _service.AddAsync(model);
            return Ok(new { message = "Created Successfully" });
        }

        [Authorize(Roles = "Faculty")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DepartmentModel model)
        {
            // Validates that the URL ID matches the body ID
            if (id != model.DepartmentID) return BadRequest("ID Mismatch");

            await _service.UpdateAsync(model);
            return Ok(new { message = "Updated Successfully" });
        }

        [Authorize(Roles = "Faculty")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Deleted Successfully" });
        }
    }
}