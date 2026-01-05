using StudentManager.BLL.Models;
using StudentManager.DAL.Entities;

namespace StudentManager.BLL.Interfaces
{
    public interface IUserService
    {
        // Standard CRUD

        // Retrieves the complete list of registered users
        Task<IEnumerable<UserModel>> GetAllAsync();

        // Fetches user profile details by unique ID
        Task<UserModel?> GetByIdAsync(int id);

        // Updates existing user account information
        Task UpdateAsync(UserModel model);

        // Permanently deletes a user account
        Task DeleteAsync(int id);

        

        // Authenticates credentials and returns the full Entity to access linked Student/Faculty IDs
        Task<Users?> LoginAsync(LoginModel model);

        // Creates a new user and links them to their specific role profile
        Task RegisterAsync(RegisterModel model);
    }
}