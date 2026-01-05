using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManager.API.Controllers;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using Xunit;

namespace StudentManager.Tests.Controllers
{
    public class DepartmentControllerTests
    {
        private readonly Mock<IDepartmentService> _mockService;
        private readonly DepartmentController _controller;

        public DepartmentControllerTests()
        {
            // Arrange: Setup mock and inject
            _mockService = new Mock<IDepartmentService>();
            _controller = new DepartmentController(_mockService.Object);
        }

        
        // 1. GET ALL TESTS
        

        [Fact(DisplayName = "GetAll: Returns OkResult with all departments")]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var mockData = new List<DepartmentModel>
            {
                new DepartmentModel { DepartmentID = 1, DepartmentName = "IT" },
                new DepartmentModel { DepartmentID = 2, DepartmentName = "HR" }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<IEnumerable<DepartmentModel>>(okResult.Value);
            Assert.Equal(2, items.Count());
        }

        
        // 2. GET PAGED TESTS (Logic is in Controller)
      

        [Theory(DisplayName = "GetPaged: Correctly paginates data in memory")]
        [InlineData(1, 2, 2)] // Page 1, Size 2 -> Should return 2 items (IDs 1,2)
        [InlineData(2, 2, 1)] // Page 2, Size 2 -> Should return 1 item (ID 3)
        public async Task GetPaged_ReturnsCorrectPagination(int page, int pageSize, int expectedCount)
        {
            // Arrange: Mock returning 3 items total
            var mockData = new List<DepartmentModel>
            {
                new DepartmentModel { DepartmentID = 1, DepartmentName = "Alpha" },
                new DepartmentModel { DepartmentID = 2, DepartmentName = "Beta" },
                new DepartmentModel { DepartmentID = 3, DepartmentName = "Gamma" }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetPaged(page, pageSize, "");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Access anonymous object properties using Reflection
            var value = okResult.Value;
            var dataProp = value?.GetType().GetProperty("Data")?.GetValue(value, null) as IEnumerable<DepartmentModel>;
            var countProp = value?.GetType().GetProperty("TotalCount")?.GetValue(value, null);

            Assert.NotNull(dataProp);
            Assert.Equal(expectedCount, dataProp.Count());
            Assert.Equal(3, countProp); // Total count should remain 3 regardless of page size
        }

        [Fact(DisplayName = "GetPaged: Correctly filters by search text (Case Insensitive)")]
        public async Task GetPaged_FiltersData_BySearchText()
        {
            // Arrange
            var mockData = new List<DepartmentModel>
            {
                new DepartmentModel { DepartmentID = 1, DepartmentName = "Computer Science" },
                new DepartmentModel { DepartmentID = 2, DepartmentName = "Civil Engineering" },
                new DepartmentModel { DepartmentID = 3, DepartmentName = "Biology" }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(mockData);

            // Act: Search for "science" (lowercase)
            var result = await _controller.GetPaged(1, 10, "science");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var data = value?.GetType().GetProperty("Data")?.GetValue(value, null) as IEnumerable<DepartmentModel>;

            Assert.Single(data); // Should only find 1 record ("Computer Science")
            Assert.Equal("Computer Science", data.First().DepartmentName);
        }

        
        // 3. GET BY ID TESTS
        

        [Theory(DisplayName = "GetById: Returns Ok if found, NotFound if null")]
        [InlineData(1, true)]  // Found
        [InlineData(99, false)] // Not Found
        public async Task GetById_ReturnsExpectedResult(int id, bool exists)
        {
            // Arrange
            DepartmentModel? mockResponse = exists
                ? new DepartmentModel { DepartmentID = id, DepartmentName = "Test" }
                : null;

            _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(mockResponse);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            if (exists)
            {
                var okResult = Assert.IsType<OkObjectResult>(result);
                Assert.IsType<DepartmentModel>(okResult.Value);
            }
            else
            {
                Assert.IsType<NotFoundResult>(result);
            }
        }

        
        // 4. CREATE TESTS
        

        [Fact(DisplayName = "Create: Returns Ok and calls Service Add")]
        public async Task Create_ReturnsOk_ValidModel()
        {
            // Arrange
            var newDept = new DepartmentModel { DepartmentName = "Physics" };

            // Act
            var result = await _controller.Create(newDept);

            // Assert
            _mockService.Verify(s => s.AddAsync(newDept), Times.Once); // Ensure service was called
            var okResult = Assert.IsType<OkObjectResult>(result);
            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Created Successfully", msg);
        }

        
        // 5. UPDATE TESTS
        

        [Fact(DisplayName = "Update: Returns BadRequest on ID Mismatch")]
        public async Task Update_ReturnsBadRequest_OnIdMismatch()
        {
            // Arrange
            var updateModel = new DepartmentModel { DepartmentID = 2, DepartmentName = "Updated" };

            // Act: Pass ID 1 in URL, but ID 2 in Body
            var result = await _controller.Update(1, updateModel);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("ID Mismatch", badRequest.Value);
            _mockService.Verify(s => s.UpdateAsync(It.IsAny<DepartmentModel>()), Times.Never);
        }

        [Fact(DisplayName = "Update: Returns Ok on Success")]
        public async Task Update_ReturnsOk_OnSuccess()
        {
            // Arrange
            var updateModel = new DepartmentModel { DepartmentID = 1, DepartmentName = "Updated" };

            // Act
            var result = await _controller.Update(1, updateModel);

            // Assert
            _mockService.Verify(s => s.UpdateAsync(updateModel), Times.Once);
            Assert.IsType<OkObjectResult>(result);
        }

       
        // 6. DELETE TESTS
        

        [Fact(DisplayName = "Delete: Returns Ok and calls Service Delete")]
        public async Task Delete_ReturnsOk()
        {
            // Arrange
            int id = 5;

            // Act
            var result = await _controller.Delete(id);

            // Assert
            _mockService.Verify(s => s.DeleteAsync(id), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Deleted Successfully", msg);
        }
    }
}