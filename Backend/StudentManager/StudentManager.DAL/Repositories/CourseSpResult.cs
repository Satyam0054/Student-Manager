namespace StudentManager.DAL.Entities
{
    
    public class CourseSpResult
    {
        public int CourseID { get; set; }
        public int CourseCode { get; set; }
        public string? CourseName { get; set; }
        public int FacultyID { get; set; }
        public string? FacultyName { get; set; }
        public int TotalCount { get; set; }
    }
}