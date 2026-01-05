namespace StudentManager.BLL.Models
{
    public class EnrollmentModel
    {
        public int EnrollmentID { get; set; }
        public int? StudentID { get; set; }
        public string? StudentName { get; set; }
        public int? CourseID { get; set; }
        public string? CourseName { get; set; }
        public string? EnrollmentStatus { get; set; }
        public DateTime? DateOfEnrollment { get; set; }
    }
}