using Moq;
using Xunit;
using StudentManager.BLL.Services;
using StudentManager.BLL.Models;
using StudentManager.DAL.Interfaces;
using StudentManager.DAL.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManager.Tests.Services
{
    public class ResultServiceTests
    {
        private readonly Mock<IResultRepository> _mockRepo;
        private readonly ResultService _service;

        public ResultServiceTests()
        {
            _mockRepo = new Mock<IResultRepository>();
            _service = new ResultService(_mockRepo.Object);
        }

        
        // 1. MAPPING LOGIC & NULL HANDLING 
      

        [Fact]
        public async Task GetByIdAsync_FullGraph_MapsAllFieldsCorrectly()
        {
            // Arrange: Create a result with fully populated nested objects
            var fullEntity = new Result
            {
                ResultID = 1,
                EnrollmentID = 100,
                Marks = 85,
                Enrollment = new Enrollments
                {
                    Student = new Student { Name = "John Student" },
                    Course = new Courses { CourseName = "Math 101", CourseCode = 505 }
                }
            };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fullEntity);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John Student", result.StudentName);
            Assert.Equal("Math 101", result.CourseName);
            Assert.Equal("505", result.CourseCode);
        }

        [Fact]
        public async Task GetByIdAsync_NullEnrollment_ReturnsNA()
        {
            // Arrange: Result exists, but Enrollment navigation is broken/null
            var brokenEntity = new Result
            {
                ResultID = 2,
                Marks = 0,
                Enrollment = null // This triggers the ?? "N/A" logic
            };

            _mockRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(brokenEntity);

            // Act
            var result = await _service.GetByIdAsync(2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("N/A", result.StudentName);
            Assert.Equal("N/A", result.CourseName);
            Assert.Equal("N/A", result.CourseCode);
        }

        
        // 2. RETRIEVAL TESTS ([Fact])
        

        [Fact]
        public async Task GetAllAsync_ReturnsListOfModels()
        {
            // Arrange
            var entities = new List<Result>
            {
                new Result { ResultID = 1, Marks = 90 },
                new Result { ResultID = 2, Marks = 80 }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal(90, result.First().Marks);
        }

        [Fact]
        public async Task GetByStudentIdAsync_CallsCorrectRepoMethod()
        {
            // Arrange
            int studentId = 5;
            var entities = new List<Result> { new Result { ResultID = 1, Marks = 90 } };

            _mockRepo.Setup(r => r.GetByStudentIdAsync(studentId))
                     .ReturnsAsync(entities);

            // Act
            var result = await _service.GetByStudentIdAsync(studentId);

            // Assert
            Assert.Single(result);
            _mockRepo.Verify(r => r.GetByStudentIdAsync(studentId), Times.Once);
        }

        [Fact]
        public async Task GetByFacultyIdAsync_CallsCorrectRepoMethod()
        {
            // Arrange
            int facultyId = 10;
            var entities = new List<Result>(); // Returns empty list

            _mockRepo.Setup(r => r.GetByFacultyIdAsync(facultyId))
                     .ReturnsAsync(entities);

            // Act
            var result = await _service.GetByFacultyIdAsync(facultyId);

            // Assert
            Assert.Empty(result);
            _mockRepo.Verify(r => r.GetByFacultyIdAsync(facultyId), Times.Once);
        }

        
        // 3. NEGATIVE TESTS
      

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Result?)null);

            // Act
            var result = await _service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        
        // 4. DATA DRIVEN TESTS ([Theory])
       

        [Theory]
        [InlineData(85, 101)]
        [InlineData(0, 102)]
        [InlineData(100, 103)]
        public async Task AddAsync_MapsAndCallsAdd(int marks, int enrollmentId)
        {
            // Arrange
            var model = new ResultModel { Marks = marks, EnrollmentID = enrollmentId };

            // Act
            await _service.AddAsync(model);

            // Assert
            // Verify the model was mapped to an Entity with the correct properties
            _mockRepo.Verify(r => r.AddAsync(It.Is<Result>(entity =>
                entity.Marks == marks &&
                entity.EnrollmentID == enrollmentId
            )), Times.Once);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(50)]
        public async Task DeleteAsync_CallsRepoDelete(int id)
        {
            // Act
            await _service.DeleteAsync(id);

            // Assert
            _mockRepo.Verify(r => r.DeleteAsync(id), Times.Once);
        }
    }
}