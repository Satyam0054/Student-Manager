using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Entities;

namespace StudentManager.DAL.Context
{
    // Main database context class managing Entity Framework Core sessions
    public class AppDbContext : DbContext
    {
        // Configures the context with options (e.g., connection string) via Dependency Injection
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Register All Tables
        // Represents the specific tables in the database matching the entities
        public DbSet<Department> Department { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<Faculty> Faculty { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Enrollments> Enrollments { get; set; }
        public DbSet<Result> Result { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Enforce Unique Constraints based on your SQL Schema

            // Ensures Email and Contact Details are unique for Students
            modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();
            modelBuilder.Entity<Student>().HasIndex(s => s.ContactDetails).IsUnique();

            // Ensures Email and Phone Number are unique for Faculty
            modelBuilder.Entity<Faculty>().HasIndex(f => f.Email).IsUnique();
            modelBuilder.Entity<Faculty>().HasIndex(f => f.PhoneNumber).IsUnique();

            // Ensures Course Code is unique to prevent duplicates
            modelBuilder.Entity<Courses>().HasIndex(c => c.CourseCode).IsUnique();

            // Ensures User Email (used for login) is unique
            modelBuilder.Entity<Users>().HasIndex(u => u.Email).IsUnique();

            // Ensures only one Result record exists per Enrollment
            modelBuilder.Entity<Result>().HasIndex(r => r.EnrollmentID).IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}