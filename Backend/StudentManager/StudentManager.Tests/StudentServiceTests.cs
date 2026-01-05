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
    public class StudentServiceTests
    {
        // 1. Define Mocks and the Service under test
        private readonly Mock<IStudentRepository> _mockRepo;
        private readonly StudentService _service;

        // Constructor runs before EVERY test (Setup)
        public StudentServiceTests()
        {
            _mockRepo = new Mock<IStudentRepository>();
            _service = new StudentService(_mockRepo.Object);
        }

        
        // POSITIVE TESTS ([Fact])
        

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsMappedModel()
        {
            // Arrange
            int studentId = 1;
            var studentEntity = new Student
            {
                StudentID = studentId,
                Name = "John Doe",
                Department = new Department { DepartmentName = "Computer Science" }
            };

            // Setup the repo to return this student when called
            _mockRepo.Setup(repo => repo.GetByIdAsync(studentId))
                     .ReturnsAsync(studentEntity);

            // Act
            var result = await _service.GetByIdAsync(studentId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentId, result.StudentID);
            Assert.Equal("John Doe", result.Name);
            Assert.Equal("Computer Science", result.DepartmentName); // Verifies Department mapping
        }

        [Fact]
        public async Task GetByIdAsync_StudentWithoutDepartment_ReturnsNA()
        {
            // Arrange (Edge case: Department is null)
            var studentEntity = new Student
            {
                StudentID = 2,
                Name = "Jane Doe",
                Department = null // Simulating null navigation property
            };

            _mockRepo.Setup(repo => repo.GetByIdAsync(2))
                     .ReturnsAsync(studentEntity);

            // Act
            var result = await _service.GetByIdAsync(2);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("N/A", result.DepartmentName); // Verifies the null check logic
        }

        [Fact]
        public async Task AddAsync_ValidModel_CallsRepositoryAdd()
        {
            // Arrange
            var model = new StudentModel
            {
                StudentID = 10,
                Name = "New Student",
                Email = "test@test.com"
            };

            // Act
            await _service.AddAsync(model);

            // Assert
            // Verify that _repo.AddAsync was called exactly once with a Student entity
            _mockRepo.Verify(repo => repo.AddAsync(It.Is<Student>(s =>
                s.StudentID == model.StudentID &&
                s.Name == model.Name &&
                s.Email == model.Email
            )), Times.Once);
        }
        [Fact]
        public async Task GetPagedAsync_ReturnsCorrectPagedResult()
        {
            // Arrange
            int page = 1;
            int pageSize = 10;
            string search = "";

            var entities = new List<Student>
    {
        new Student { StudentID = 1, Name = "A", Department = new Department { DepartmentName = "IT" } },
        new Student { StudentID = 2, Name = "B", Department = null }
    };

            // FIX: Use a Tuple (Data, Total) to match your Repository's return type
            var repoTuple = (Data: (IEnumerable<Student>)entities, Total: 50);

            _mockRepo.Setup(repo => repo.GetPagedStudentsAsync(page, pageSize, search))
                     .ReturnsAsync(repoTuple);

            // Act
            var result = await _service.GetPagedAsync(page, pageSize, search);

            // Assert
            Assert.Equal(2, result.Data.Count());
            Assert.Equal(50, result.TotalCount);
            Assert.Equal("IT", result.Data.First().DepartmentName);
            Assert.Equal("N/A", result.Data.Last().DepartmentName);
        }
        
        // NEGATIVE TESTS ([Fact])
        

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            int invalidId = 999;
            _mockRepo.Setup(repo => repo.GetByIdAsync(invalidId))
                     .ReturnsAsync((Student?)null); // Repo returns null

            // Act
            var result = await _service.GetByIdAsync(invalidId);

            // Assert
            Assert.Null(result); // Service should pass the null back
        }

        
        // DATA DRIVEN TESTS ([Theory])
       

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(100)]
        public async Task DeleteAsync_CallsRepositoryDelete_WithCorrectId(int id)
        {
            // Act
            await _service.DeleteAsync(id);

            // Assert
            // Verify delete is called with the specific ID passed in the theory
            _mockRepo.Verify(repo => repo.DeleteAsync(id), Times.Once);
        }

        [Theory]
        [InlineData("Computer Science", "Computer Science")]
        [InlineData(null, "N/A")]
        public async Task GetAllAsync_MapsDepartmentNameCorrectly(string? dbDeptName, string expectedModelDeptName)
        {
            // Arrange
            Department? dept = dbDeptName == null ? null : new Department { DepartmentName = dbDeptName };

            var entities = new List<Student>
            {
                new Student { StudentID = 1, Name = "Test", Department = dept }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(entities);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            var student = result.First();
            Assert.Equal(expectedModelDeptName, student.DepartmentName);
        }
    }
}