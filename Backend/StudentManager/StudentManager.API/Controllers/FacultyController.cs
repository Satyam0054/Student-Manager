using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;

namespace StudentManager.API.Controllers
{
    // Automatically sets route to 'api/Faculty' based on class name
    [Route("api/[controller]")]
    [ApiController]
    // Ensures only authenticated users (with valid JWT) can access these endpoints
    [Authorize]
    public class FacultyController : ControllerBase
    {
        private readonly IFacultyService _service;

        // Injects the Faculty business service via Constructor Injection
        public FacultyController(IFacultyService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Returns the complete list of faculty members
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            // Checks if record exists; returns 404 if null, otherwise 200 OK with data
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FacultyModel model)
        {
            // Adds a new faculty member to the database
            await _service.AddAsync(model);
            return Ok(new { message = "Faculty Created" });
        }

        [HttpPut]
        public async Task<IActionResult> Update(FacultyModel model)
        {
            // Updates an existing faculty member's details
            await _service.UpdateAsync(model);
            return Ok(new { message = "Faculty Updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Permanently removes a faculty member by ID
            await _service.DeleteAsync(id);
            return Ok(new { message = "Faculty Deleted" });
        }
    }
}