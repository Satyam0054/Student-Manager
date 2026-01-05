namespace StudentManager.BLL.Models
{
    public class LoginModel
    {
        // The user's credentials
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // This is crucial for your Role-Based Access logic.
        public string Role { get; set; } = "Student";
    }
}