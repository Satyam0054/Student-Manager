namespace StudentManager.BLL.Models
{
    public class ResultModel
    {
        public int ResultID { get; set; }
        public int EnrollmentID { get; set; }
        public int? Marks { get; set; }

        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
    }
}