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
    public class FacultyServiceTests
    {
        private readonly Mock<IFacultyRepository> _mockRepo;
        private readonly FacultyService _service;

        public FacultyServiceTests()
        {
            _mockRepo = new Mock<IFacultyRepository>();
            _service = new FacultyService(_mockRepo.Object);
        }

        
        // 1. GET ALL & MAPPING LOGIC ([Fact])
        

        [Fact]
        public async Task GetAllAsync_MapsEntitiesToModels_Correctly()
        {
            // Arrange
            var date = DateTime.Now;
            var entities = new List<Faculty>
            {
                new Faculty
                {
                    FacultyID = 1,
                    Name = "Dr. Smith",
                    Designation = "Professor",
                    DateOfJoining = date,
                    Department = new Department { DepartmentName = "Physics" }
                }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(entities);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            var item = result.First();
            Assert.Equal("Dr. Smith", item.Name);
            Assert.Equal("Professor", item.Designation);
            Assert.Equal("Physics", item.DepartmentName); // Verifies Department navigation
            Assert.Equal(date, item.DateOfJoining);
        }

        [Fact]
        public async Task GetAllAsync_NullDepartment_ReturnsNA()
        {
            // Arrange
            var entities = new List<Faculty>
            {
                new Faculty { FacultyID = 1, Name = "Mr. Unknown", Department = null }
            };

            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(entities);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal("N/A", result.First().DepartmentName);
        }

        
        // 2. GET BY ID ([Fact])
        

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsModel()
        {
            // Arrange
            int id = 1;
            var entity = new Faculty
            {
                FacultyID = id,
                Name = "Dr. Doe",
                Email = "doe@uni.edu"
            };

            _mockRepo.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync(entity);

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Dr. Doe", result.Name);
            Assert.Equal("doe@uni.edu", result.Email);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            int id = 99;
            _mockRepo.Setup(repo => repo.GetByIdAsync(id)).ReturnsAsync((Faculty?)null);

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.Null(result);
        }

       
        // 3. ADD & UPDATE (Data Driven [Theory])
        

        [Theory]
        [InlineData("Prof. X", "x@test.com", "Head of Dept")]
        [InlineData("Dr. Y", "y@test.com", "Assistant Professor")]
        public async Task AddAsync_MapsModelToEntity_AndCallsRepo(string name, string email, string designation)
        {
            // Arrange
            var model = new FacultyModel
            {
                Name = name,
                Email = email,
                Designation = designation,
                DepartmentID = 5,
                DateOfJoining = DateTime.Now
            };

            // Act
            await _service.AddAsync(model);

            // Assert
            // We use It.Is<Faculty> to inspect the object passed to the repository
            _mockRepo.Verify(repo => repo.AddAsync(It.Is<Faculty>(f =>
                f.Name == name &&
                f.Email == email &&
                f.Designation == designation &&
                f.DepartmentID == 5
            )), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_MapsFieldsCorrectly()
        {
            // Arrange
            var model = new FacultyModel
            {
                FacultyID = 10,
                Name = "Updated Name",
                Address = "123 New St"
            };

            // Act
            await _service.UpdateAsync(model);

            // Assert
            _mockRepo.Verify(repo => repo.UpdateAsync(It.Is<Faculty>(f =>
                f.FacultyID == 10 &&
                f.Name == "Updated Name" &&
                f.Address == "123 New St"
            )), Times.Once);
        }

       
        // 4. DELETE ([Theory])
        

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public async Task DeleteAsync_CallsRepoDelete(int id)
        {
            // Act
            await _service.DeleteAsync(id);

            // Assert
            _mockRepo.Verify(repo => repo.DeleteAsync(id), Times.Once);
        }
    }
}