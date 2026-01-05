using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUsersRepository _repo;
        private readonly IStudentRepository _studentRepo;
        private readonly IFacultyRepository _facultyRepo;

        // Inject all necessary repositories
        public UserService(IUsersRepository repo, IStudentRepository studentRepo, IFacultyRepository facultyRepo)
        {
            // Injects repositories to validate foreign keys (Student/Faculty IDs) during registration
            _repo = repo;
            _studentRepo = studentRepo;
            _facultyRepo = facultyRepo;
        }

        public async Task<IEnumerable<UserModel>> GetAllAsync()
        {
            var entities = await _repo.GetAllAsync();
            // Maps database entities to UI-friendly models
            return entities.Select(e => new UserModel
            {
                UserID = e.UserID,
                UserName = e.UserName ?? "Unknown",
                Email = e.Email,
                Role = e.Role
            });
        }

        public async Task<UserModel?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            // Returns null if not found, otherwise returns mapped user data
            if (e == null) return null;
            return new UserModel { UserID = e.UserID, UserName = e.UserName ?? "Unknown", Email = e.Email, Role = e.Role };
        }

        public async Task<Users?> LoginAsync(LoginModel model)
        {
            // 1. Find User by Email
            // Retrieves user record using email address
            var user = await _repo.FindAsync(u => u.Email == model.Email);

            // 2. Check Password
            // Validates credentials; returns null immediately on failure
            if (user == null || user.Password != model.Password) return null;

            // 3. Return the full Entity (contains StudentID/FacultyID)
            // Returns full entity to allow token generator to access linked Student/Faculty IDs
            return user;
        }

        public async Task RegisterAsync(RegisterModel model)
        {
            // --- VALIDATION LOGIC START ---

            // Check if Student ID exists
            if (model.Role == "Student")
            {
                if (model.StudentID == null)
                    throw new Exception("Student ID is required for Student registration.");

                // Verifies that the referenced Student ID actually exists in the database
                var student = await _studentRepo.GetByIdAsync(model.StudentID.Value);
                if (student == null)
                    throw new Exception("Student id not found");
            }

            // Check if Faculty ID exists
            if (model.Role == "Faculty")
            {
                if (model.FacultyID == null)
                    throw new Exception("Faculty ID is required for Faculty registration.");

                // Verifies that the referenced Faculty ID actually exists in the database
                var faculty = await _facultyRepo.GetByIdAsync(model.FacultyID.Value);
                if (faculty == null)
                    throw new Exception("Faculty Id not found");
            }

            // --- VALIDATION LOGIC END ---

            var entity = new Users
            {
                UserID = model.UserID,
                UserName = model.UserName,
                Email = model.Email,
                Password = model.Password,
                Role = model.Role,
                // Links the login credential to the specific Student or Faculty profile
                StudentID = model.StudentID,
                FacultyID = model.FacultyID
            };
            await _repo.AddAsync(entity);
        }

        public async Task UpdateAsync(UserModel model)
        {
            var entity = await _repo.GetByIdAsync(model.UserID);
            if (entity != null)
            {
                // Updates basic user details (Name and Email)
                entity.UserName = model.UserName;
                entity.Email = model.Email;
                await _repo.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }
}