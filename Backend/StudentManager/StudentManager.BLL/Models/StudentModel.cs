namespace StudentManager.BLL.Models
{
    public class StudentModel
    {
        public int StudentID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? ContactDetails { get; set; }
        public int? Semester { get; set; }
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
    }
}