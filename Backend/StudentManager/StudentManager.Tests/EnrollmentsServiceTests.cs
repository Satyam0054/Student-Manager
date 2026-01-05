using Moq;
using Xunit;
using StudentManager.BLL.Services;
using StudentManager.BLL.Models;
using StudentManager.DAL.Interfaces;
using StudentManager.DAL.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace StudentManager.Tests.Services
{
    public class EnrollmentServiceTests
    {
        private readonly Mock<IEnrollmentsRepository> _mockRepo;
        private readonly EnrollmentService _service;

        public EnrollmentServiceTests()
        {
            _mockRepo = new Mock<IEnrollmentsRepository>();
            _service = new EnrollmentService(_mockRepo.Object);
        }

       
        // 1. COMPLEX BUSINESS LOGIC (AddAsync)
        

        [Fact]
        public async Task AddAsync_WithUserId_SwapsToRealStudentId_AndSaves()
        {
            // Arrange
            int frontendUserId = 100; // The ID coming from the UI (User Table)
            int databaseStudentId = 55; // The actual ID in the Student Table

            var model = new EnrollmentModel
            {
                StudentID = frontendUserId,
                CourseID = 10,
                EnrollmentStatus = "Enrolled"
            };

            // Setup the translation: "When asked for User 100, return Student 55"
            _mockRepo.Setup(r => r.GetStudentIdByUserIdAsync(frontendUserId))
                     .ReturnsAsync(databaseStudentId);

            // Act
            await _service.AddAsync(model);

            // Assert
            // CRITICAL: Verify that the Entity saved has ID 55 (Real), NOT 100 (Frontend)
            _mockRepo.Verify(r => r.AddAsync(It.Is<Enrollments>(e =>
                e.StudentID == databaseStudentId &&
                e.CourseID == 10
            )), Times.Once);
        }

        [Fact]
        public async Task AddAsync_WithInvalidUserId_ThrowsException()
        {
            // Arrange
            int invalidUserId = 999;
            var model = new EnrollmentModel { StudentID = invalidUserId };

            // Setup translation to fail (return null)
            _mockRepo.Setup(r => r.GetStudentIdByUserIdAsync(invalidUserId))
                     .ReturnsAsync((int?)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _service.AddAsync(model));

            Assert.Contains("Student profile not found", ex.Message);
            // Verify we NEVER tried to save to the DB
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Enrollments>()), Times.Never);
        }

       
        // 2. MAPPING & NAVIGATION ([Fact])
        

        [Fact]
        public async Task GetByIdAsync_FullGraph_MapsNamesCorrectly()
        {
            // Arrange
            var entity = new Enrollments
            {
                EnrollmentID = 1,
                Student = new Student { Name = "Alice" },
                Course = new Courses { CourseName = "Biology" }
            };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.Equal("Alice", result.StudentName);
            Assert.Equal("Biology", result.CourseName);
        }

        [Fact]
        public async Task GetByIdAsync_NullRelations_ReturnsNA()
        {
            // Arrange: Enrollment exists, but Course/Student links are null
            var entity = new Enrollments { EnrollmentID = 2, Student = null, Course = null };

            _mockRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(entity);

            // Act
            var result = await _service.GetByIdAsync(2);

            // Assert
            Assert.Equal("N/A", result.StudentName);
            Assert.Equal("N/A", result.CourseName);
        }

        
        // 3. FILTERED FETCHES ([Fact])
        

        [Fact]
        public async Task GetByStudentIdAsync_ReturnsMappedModels()
        {
            // Arrange
            int studentId = 10;
            var entities = new List<Enrollments>
            {
                new Enrollments { EnrollmentID = 1, Course = new Courses { CourseName = "C#" } }
            };

            _mockRepo.Setup(r => r.GetByStudentIdAsync(studentId)).ReturnsAsync(entities);

            // Act
            var result = await _service.GetByStudentIdAsync(studentId);

            // Assert
            Assert.Single(result);
            Assert.Equal("C#", result.First().CourseName);
        }

        [Fact]
        public async Task GetByFacultyIdAsync_CallsCorrectRepoMethod()
        {
            // Arrange
            int facultyId = 5;
            _mockRepo.Setup(r => r.GetByFacultyIdAsync(facultyId))
                     .ReturnsAsync(new List<Enrollments>());

            // Act
            await _service.GetByFacultyIdAsync(facultyId);

            // Assert
            _mockRepo.Verify(r => r.GetByFacultyIdAsync(facultyId), Times.Once);
        }

        
        // 4. DATA DRIVEN SCENARIOS ([Theory])
        

        [Theory]
        [InlineData("Pending")]
        [InlineData("Completed")]
        [InlineData("Dropped")]
        public async Task UpdateAsync_UpdatesStatusCorrectly(string status)
        {
            // Arrange
            var model = new EnrollmentModel { EnrollmentID = 1, EnrollmentStatus = status };

            // Act
            await _service.UpdateAsync(model);

            // Assert
            _mockRepo.Verify(r => r.UpdateAsync(It.Is<Enrollments>(e =>
                e.EnrollmentStatus == status
            )), Times.Once);
        }
    }
}