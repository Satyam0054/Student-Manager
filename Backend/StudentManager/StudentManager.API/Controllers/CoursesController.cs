using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;

namespace StudentManager.API.Controllers
{
    // Defines the base URL route as 'api/Course' for all endpoints in this controller
    [Route("api/Course")]
    [ApiController]
    // Restricts access to this controller to authenticated users only (requires valid JWT)
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        // Injects the Business Logic Layer service via Dependency Injection
        public CoursesController(ICourseService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 5, string searchText = "")
        {
            // Retrieves a specific page of courses with optional search filtering from the service
            var result = await _service.GetPagedAsync(page, pageSize, searchText);

            // Returns the paginated data and total count in a structured JSON response
            return Ok(new { TotalCount = result.TotalCount, Items = result.Courses });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            // Returns 404 Not Found if the course doesn't exist, otherwise returns the course data
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CourseModel model)
        {
            // Calls service to add the new course to the database
            await _service.AddAsync(model);
            return Ok(new { message = "Course Created" });
        }

        [HttpPut]
        public async Task<IActionResult> Update(CourseModel model)
        {
            // Calls service to update an existing course
            await _service.UpdateAsync(model);
            return Ok(new { message = "Course Updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Calls service to remove the course by its unique ID
            await _service.DeleteAsync(id);
            return Ok(new { message = "Course Deleted" });
        }
    }
}