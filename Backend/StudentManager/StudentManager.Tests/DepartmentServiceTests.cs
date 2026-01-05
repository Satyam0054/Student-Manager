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
    public class DepartmentServiceTests
    {
        private readonly Mock<IDepartmentRepository> _mockRepo;
        private readonly DepartmentService _service;

        // Setup runs before every single test
        public DepartmentServiceTests()
        {
            _mockRepo = new Mock<IDepartmentRepository>();
            _service = new DepartmentService(_mockRepo.Object);
        }

        
        // 1. GET ALL ([Fact])
        

        [Fact]
        public async Task GetAllAsync_ReturnsMappedModels()
        {
            // Arrange
            var entities = new List<Department>
            {
                new Department { DepartmentID = 1, DepartmentName = "IT" },
                new Department { DepartmentID = 2, DepartmentName = "HR" }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(entities);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, d => d.DepartmentName == "IT");
            Assert.Contains(result, d => d.DepartmentName == "HR");
        }

        
        // 2. GET BY ID ([Fact])
        

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsModel()
        {
            // Arrange
            int id = 5;
            var entity = new Department { DepartmentID = id, DepartmentName = "Physics" };

            _mockRepo.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync(entity);

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(id, result.DepartmentID);
            Assert.Equal("Physics", result.DepartmentName);
        }

        
        // 3. NEGATIVE TEST ([Fact])
        

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            int id = 99;
            _mockRepo.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Department?)null);

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.Null(result); // Service should handle null entity 
        }

     
        // 4. ADD & UPDATE ([Theory] - Data Driven)
      

        [Theory]
        [InlineData("Computer Science")]
        [InlineData("Mechanical Engineering")]
        [InlineData("Bio-Tech")]
        public async Task AddAsync_MapsModelToEntity_AndCallsRepo(string deptName)
        {
            // Arrange
            var model = new DepartmentModel { DepartmentName = deptName };

            // Act
            await _service.AddAsync(model);

            // Assert
            // We verify that the Repo was called with a Department entity containing the specific Name we passed
            _mockRepo.Verify(repo => repo.AddAsync(It.Is<Department>(d =>
                d.DepartmentName == deptName
            )), Times.Once);
        }

        [Theory]
        [InlineData(1, "Updated IT")]
        [InlineData(2, "Updated HR")]
        public async Task UpdateAsync_MapsAndCallsRepo(int id, string newName)
        {
            // Arrange
            var model = new DepartmentModel { DepartmentID = id, DepartmentName = newName };

            // Act
            await _service.UpdateAsync(model);

            // Assert
            _mockRepo.Verify(repo => repo.UpdateAsync(It.Is<Department>(d =>
                d.DepartmentID == id &&
                d.DepartmentName == newName
            )), Times.Once);
        }

        
        // 5. DELETE ([Fact])
        

        [Fact]
        public async Task DeleteAsync_CallsRepositoryDelete()
        {
            // Arrange
            int id = 10;

            // Act
            await _service.DeleteAsync(id);

            // Assert
            _mockRepo.Verify(repo => repo.DeleteAsync(id), Times.Once);
        }
    }
}