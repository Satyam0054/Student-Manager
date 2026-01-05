using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManager.DAL.Entities
{
    public class Enrollments
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int EnrollmentID { get; set; }

        public int? StudentID { get; set; }
        public int? CourseID { get; set; }
        public string? EnrollmentStatus { get; set; }
        public DateTime? DateOfEnrollment { get; set; }

        [ForeignKey("StudentID")]
        public Student? Student { get; set; }
        [ForeignKey("CourseID")]
        public Courses? Course { get; set; }
    }
}