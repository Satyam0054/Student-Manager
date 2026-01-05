using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManager.DAL.Entities
{
    public class Result
    {
        [Key]
        public int ResultID { get; set; }

        public int EnrollmentID { get; set; } 
        [ForeignKey("EnrollmentID")]
        public Enrollments? Enrollment { get; set; }

        public int? Marks { get; set; }
    }
}