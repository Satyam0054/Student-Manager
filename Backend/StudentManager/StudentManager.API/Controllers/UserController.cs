using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.BLL.Models.Security;
using StudentManager.DAL.Entities;
using System.Linq;

namespace StudentManager.API.Controllers
{
    // Sets base route to 'api/User' and enables API behaviors
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly JwtService _jwtService;

        // Injects dependencies for user logic and token generation
        public UserController(IUserService service, JwtService jwtService)
        {
            _service = service;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModel model)
        {
            // --- SMART LOGIN LOGIC START ---

            // 1. Check if the User exists in the database
            // Fetches all users to verify email existence explicitly
            var allUsers = await _service.GetAllAsync();
            var existingUser = allUsers.FirstOrDefault(u => u.Email == model.Email);

            if (existingUser == null)
            {
                // SCENARIO 2: Username not found -> Return 404
                // Returns distinct error if email is not registered
                return NotFound(new { message = "User not found. Please register first" });
            }

            // 2. Authenticate (Check Password)
            // Validates the password against the stored hash
            var user = await _service.LoginAsync(model);

            if (user == null)
            {
                // SCENARIO 1: Username correct, Password incorrect -> Return 401
                // Returns distinct error if password does not match
                return Unauthorized(new { message = "Invalid Password" });
            }

            // --- SMART LOGIN LOGIC END ---


            // 3. Role Validation (The Security Check)
            // Ensures the user has a valid Student profile linked if logging in as Student
            if (model.Role == "Student" && user.StudentID == null)
            {
                return Unauthorized(new { message = "This account is not linked to a Student profile." });
            }

            // Ensures the user has a valid Faculty profile linked if logging in as Faculty
            if (model.Role == "Faculty" && user.FacultyID == null)
            {
                return Unauthorized(new { message = "This account is not linked to a Faculty profile." });
            }

            // 4. Generate Token
            // Creates the JWT string containing user claims and role
            var token = _jwtService.GenerateToken(user, model.Role);

            // 5. Return Token + Role info to Frontend
            return Ok(new
            {
                token = token,
                role = model.Role,
                userId = user.UserID
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            try
            {
                // [Required], [EmailAddress], and [RegularExpression] validation 
                // defined in the Model before reaching here.

                // Creates a new user and links them to a Student/Faculty profile
                await _service.RegisterAsync(model);
                return Ok(new { message = "User Registered" });
            }
            catch (Exception ex)
            {
                // Catch "Student id not found" or "Faculty Id not found" errors
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Permanently deletes the user account
            await _service.DeleteAsync(id);
            return Ok(new { message = "User Deleted" });
        }
    }
}