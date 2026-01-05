using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;

namespace StudentManager.API.Controllers
{
    // Maps requests to 'api/Result' and enables standard API behaviors
    [Route("api/[controller]")]
    [ApiController]
    // Restricts access to authenticated users only
    [Authorize]
    public class ResultController : ControllerBase
    {
        private readonly IResultService _service;

        // Injects the Result business service via Constructor Injection
        public ResultController(IResultService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _service.GetByIdAsync(id);
            // Returns 404 if result not found, otherwise returns the data
            return res == null ? NotFound() : Ok(res);
        }

        [HttpGet("Student/{id}")]
        public async Task<IActionResult> GetByStudent(int id) =>
            // Fetches all exam results associated with a specific student ID
            Ok(await _service.GetByStudentIdAsync(id));

        [HttpGet("Faculty/{id}")]
        public async Task<IActionResult> GetByFaculty(int id) =>
            // Fetches results for all students in courses taught by this faculty member
            Ok(await _service.GetByFacultyIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Create(ResultModel model)
        {
            // Adds a new exam grade/result to the database
            await _service.AddAsync(model);
            return Ok(new { message = "Result Added" });
        }

        [HttpPut]
        public async Task<IActionResult> Update(ResultModel model)
        {
            // Updates an existing result (e.g., correcting a grade)
            await _service.UpdateAsync(model);
            return Ok(new { message = "Result Updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Removes a result record from the system
            await _service.DeleteAsync(id);
            return Ok(new { message = "Result Deleted" });
        }
    }
}