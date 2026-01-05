using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;

namespace StudentManager.API.Controllers
{
    // Maps URL to 'api/Student' and enables API behaviors
    [Route("api/[controller]")]
    [ApiController]
    // Restricts access to authenticated users only (requires valid JWT)
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        // Injects the Student Business Service via Dependency Injection
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // 1. GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Returns the complete list of students without pagination
            var students = await _studentService.GetAllAsync();
            return Ok(students);
        }

        // 2. NEW: PAGED LIST (Used for the main grid)
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10, string search = "")
        {
            try
            {
                // Retrieves a specific page of students with optional search filtering
                var result = await _studentService.GetPagedAsync(page, pageSize, search);
                // Returns the paginated result (List + TotalCount)
                return Ok(result);

            }
            catch (Exception ex)
            {
                // Returns a 500 error if fetching data fails
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        // 3. GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            // Returns 404 if student not found, otherwise returns the data
            if (student == null) return NotFound();
            return Ok(student);
        }

        // 4. ADD STUDENT
        [HttpPost]
        public async Task<IActionResult> Add(StudentModel model)
        {
            // Validates that the input data matches the model rules
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Adds the new student record to the database
            await _studentService.AddAsync(model);
            return Ok(new { message = "Student created successfully" });
        }

        // 5. UPDATE STUDENT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentModel model)
        {
            // Ensures the ID in the URL matches the ID in the body
            if (id != model.StudentID) return BadRequest("ID mismatch");

            // Updates the existing student's details
            await _studentService.UpdateAsync(model);
            return Ok(new { message = "Student updated successfully" });
        }

        // 6. DELETE STUDENT
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Permanently removes the student record
            await _studentService.DeleteAsync(id);
            return Ok(new { message = "Student deleted successfully" });
        }
    }
}