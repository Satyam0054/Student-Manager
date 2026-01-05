using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManager.DAL.Entities
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }

        [StringLength(100)]
        public string? UserName { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty; 

        [Required]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;

        
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Student"; 

        
        public int? FacultyID { get; set; }
        [ForeignKey("FacultyID")]
        public Faculty? Faculty { get; set; }

        public int? StudentID { get; set; }
        [ForeignKey("StudentID")]
        public Student? Student { get; set; }
    }
}