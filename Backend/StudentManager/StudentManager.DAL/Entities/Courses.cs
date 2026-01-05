using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManager.DAL.Entities
{
    public class Courses
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int CourseID { get; set; }

        public int CourseCode { get; set; }
        public string? CourseName { get; set; }
        public int? FacultyID { get; set; }

        [ForeignKey("FacultyID")]
        public Faculty? Faculty { get; set; }
    }
}