using System.ComponentModel.DataAnnotations; // Required for validation attributes

namespace StudentManager.BLL.Models
{
    // For listing users
    public class UserModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Student";
    }

    // For Registration
    public class RegisterModel
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "Please fill all required fields")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill all required fields")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill all required fields")]
        // Regex: At least 8 characters, at least one special character (non-alphanumeric)
        [RegularExpression(@"^(?=.*[^a-zA-Z0-9]).{8,}$", ErrorMessage = "Password must be 8 characters with at least one special character.")]
        public string Password { get; set; } = string.Empty;

        public int? StudentID { get; set; }
        public int? FacultyID { get; set; }

        // Added Role to registration so we know what they are registering as
        [Required]
        public string Role { get; set; } = "Student";
    }
}