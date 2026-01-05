using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentManager.DAL.Context;
using StudentManager.DAL.Interfaces;
using StudentManager.DAL.Repositories;

namespace StudentManager.DAL.Configurations
{
    public static class DataIOc
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services, string connectionString)
        {
            //  Database Connection
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            //  Register Repositories
            // (We register the Specific Interface to the Specific Implementation)
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IFacultyRepository, FacultyRepository>();
            services.AddScoped<ICoursesRepository, CoursesRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IEnrollmentsRepository, EnrollmentsRepository>();
            services.AddScoped<IResultRepository, ResultRepository>();

            return services;
        }
    }
}