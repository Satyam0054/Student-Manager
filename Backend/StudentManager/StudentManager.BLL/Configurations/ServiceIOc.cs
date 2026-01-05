using Microsoft.Extensions.DependencyInjection;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Services;
using StudentManager.DAL.Configurations; // To access DAL Configuration

namespace StudentManager.BLL.Configurations
{
    public static class ServiceIOc
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services, string connectionString)
        {
            // 1. Register DAL (Pass the connection string down)
            services.AddDataAccessServices(connectionString);

            // 2. Register BLL Services
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IFacultyService, FacultyService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<IResultService, ResultService>();

            return services;
        }
    }
}