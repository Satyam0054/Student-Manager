using Microsoft.EntityFrameworkCore;
using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;
using System.Data; 

namespace StudentManager.DAL.Repositories
{
    public class CoursesRepository : GenericRepository<Courses>, ICoursesRepository
    {
        public CoursesRepository(AppDbContext context) : base(context) { }

        public override async Task<IEnumerable<Courses>> GetAllAsync()
        {
            return await _context.Courses
                .Include(c => c.Faculty)
                .ToListAsync();
        }

        public override async Task<Courses?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Faculty)
                .FirstOrDefaultAsync(c => c.CourseID == id);
        }

        
        public async Task<(IEnumerable<CourseSpResult> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string searchText)
        {
            var results = new List<CourseSpResult>();
            int totalCount = 0;

            //  Get Connection from EF Core
            var connection = _context.Database.GetDbConnection();

            // Ensure connection is open
            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            //  Create and Configure Command
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "sp_GetCoursesPaged";
                command.CommandType = CommandType.StoredProcedure;

                //  Parameters
                // Parameter: SearchText
                var pSearch = command.CreateParameter();
                pSearch.ParameterName = "@SearchText";
                pSearch.Value = string.IsNullOrEmpty(searchText) ? DBNull.Value : searchText;
                command.Parameters.Add(pSearch);

                // Parameter: PageNo
                var pPage = command.CreateParameter();
                pPage.ParameterName = "@PageNo";
                pPage.Value = page;
                command.Parameters.Add(pPage);

                // Parameter: PageSize
                var pSize = command.CreateParameter();
                pSize.ParameterName = "@PageSize";
                pSize.Value = pageSize;
                command.Parameters.Add(pSize);

                // Execute and Read
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var item = new CourseSpResult
                        {
                            CourseID = reader.GetInt32(reader.GetOrdinal("CourseID")),
                            CourseCode = reader.GetInt32(reader.GetOrdinal("CourseCode")),
                            CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                            FacultyID = reader.GetInt32(reader.GetOrdinal("FacultyID")),
                            // Check for NULL on FacultyName (Left Join)
                            FacultyName = reader.IsDBNull(reader.GetOrdinal("FacultyName"))
                                          ? "N/A"
                                          : reader.GetString(reader.GetOrdinal("FacultyName")),
                            TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                        };

                        results.Add(item);

                        // Capture total count from the first row found
                        if (totalCount == 0) totalCount = item.TotalCount;
                    }
                }
            }

            return (results, totalCount);
        }
    }

   
    
}