namespace StudentManager.BLL.Models
{
    public class FacultyModel
    {
        public int FacultyID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Designation { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string? Address { get; set; }
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
    }
}