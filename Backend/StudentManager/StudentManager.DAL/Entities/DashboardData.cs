namespace StudentManager.DAL.Entities
{
    // This acts as a container for data fetched from the DB
    public class DashboardData
    {
        public int StudentCount { get; set; }
        public int CourseCount { get; set; }
        public int FacultyCount { get; set; }
        public int DeptCount { get; set; }
    }
}