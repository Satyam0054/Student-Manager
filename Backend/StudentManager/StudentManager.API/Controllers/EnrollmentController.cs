using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;

namespace StudentManager.API.Controllers
{
    // Sets base route to 'api/Enrollment' automatically based on controller name
    [Route("api/[controller]")]
    [ApiController]
    // Enforces authentication for all endpoints in this controller
    [Authorize]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _service;

        // Injects business logic service via Dependency Injection
        public EnrollmentController(IEnrollmentService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        

        [HttpGet("Student/{id}")]
        public async Task<IActionResult> GetByStudentId(int id)
        {
            // Retrieves all courses a specific student is enrolled in
            var result = await _service.GetByStudentIdAsync(id);
            return Ok(result);
        }

        [HttpGet("Faculty/{id}")]
        public async Task<IActionResult> GetByFacultyId(int id)
        {
            // Retrieves all student enrollments for courses taught by this faculty
            var result = await _service.GetByFacultyIdAsync(id);
            return Ok(result);
        }

        

        [HttpPost]
        public async Task<IActionResult> Create(EnrollmentModel model)
        {
            // Registers a student for a course
            await _service.AddAsync(model);
            return Ok(new { message = "Enrollment Created" });
        }

        [HttpPut]
        public async Task<IActionResult> Update(EnrollmentModel model)
        {
            // Updates enrollment details (e.g., status or grade)
            await _service.UpdateAsync(model);
            return Ok(new { message = "Enrollment Updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Unenrolls a student (removes the record)
            await _service.DeleteAsync(id);
            return Ok(new { message = "Enrollment Deleted" });
        }
    }
}