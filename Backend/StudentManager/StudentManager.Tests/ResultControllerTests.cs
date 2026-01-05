using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManager.API.Controllers;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using Xunit;

namespace StudentManager.Tests.Controllers
{
    public class ResultControllerTests
    {
        private readonly Mock<IResultService> _mockService;
        private readonly ResultController _controller;

        public ResultControllerTests()
        {
            // Arrange: Initialize the mock service and inject it into the controller
            _mockService = new Mock<IResultService>();
            _controller = new ResultController(_mockService.Object);
        }
        // 1. GET ALL TESTS
        

        [Fact(DisplayName = "GetAll: Returns OkResult with list of results")]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var mockData = new List<ResultModel>
            {
                new ResultModel { ResultID = 1, Marks = 85 },
                new ResultModel { ResultID = 2, Marks = 90 }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<ResultModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

       
        // 2. GET BY ID TESTS
        

        [Theory(DisplayName = "GetById: Returns correctly based on existence")]
        [InlineData(1, true)]    // Scenario: ID exists
        [InlineData(999, false)] // Scenario: ID does not exist
        public async Task GetById_ReturnsExpectedResult(int id, bool exists)
        {
            // Arrange
            ResultModel? mockResponse = exists
                ? new ResultModel { ResultID = id, Marks = 95 }
                : null;

            _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(mockResponse);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            if (exists)
            {
                var okResult = Assert.IsType<OkObjectResult>(result);
                var model = Assert.IsType<ResultModel>(okResult.Value);
                Assert.Equal(id, model.ResultID);
            }
            else
            {
                Assert.IsType<NotFoundResult>(result);
            }
        }

        
        // 3. SPECIALIZED FILTER TESTS (Student/Faculty)
        

        [Fact(DisplayName = "GetByStudent: Returns Ok with results for specific student")]
        public async Task GetByStudent_ReturnsOk_WithData()
        {
            // Arrange
            int studentId = 101;
            var mockData = new List<ResultModel>
            {
                new ResultModel { ResultID = 1, StudentName = "John", Marks = 80 }
            };
            _mockService.Setup(s => s.GetByStudentIdAsync(studentId)).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetByStudent(studentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<ResultModel>>(okResult.Value);
            Assert.Single(returnData);
        }

        [Fact(DisplayName = "GetByFaculty: Returns Ok with results for specific faculty courses")]
        public async Task GetByFaculty_ReturnsOk_WithData()
        {
            // Arrange
            int facultyId = 202;
            var mockData = new List<ResultModel>
            {
                new ResultModel { ResultID = 1, Marks = 80 },
                new ResultModel { ResultID = 2, Marks = 90 }
            };
            _mockService.Setup(s => s.GetByFacultyIdAsync(facultyId)).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetByFaculty(facultyId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<ResultModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

        
        // 4. CREATE TESTS
        

        [Fact(DisplayName = "Create: Returns Ok and invokes Service Add")]
        public async Task Create_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var newResult = new ResultModel { EnrollmentID = 5, Marks = 88 };
            _mockService.Setup(s => s.AddAsync(newResult)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Create(newResult);

            // Assert
            _mockService.Verify(s => s.AddAsync(newResult), Times.Once); // Verify service call
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Validate response message using Reflection
            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Result Added", msg);
        }

        
        // 5. UPDATE TESTS
        

        [Fact(DisplayName = "Update: Returns Ok and invokes Service Update")]
        public async Task Update_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var updateModel = new ResultModel { ResultID = 1, Marks = 99 };
            _mockService.Setup(s => s.UpdateAsync(updateModel)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Update(updateModel);

            // Assert
            _mockService.Verify(s => s.UpdateAsync(updateModel), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result);

            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Result Updated", msg);
        }

        
        // 6. DELETE TESTS
        

        [Theory(DisplayName = "Delete: Returns Ok for valid IDs")]
        [InlineData(10)]
        [InlineData(20)]
        public async Task Delete_ReturnsOk_WhenCalled(int id)
        {
            // Arrange
            _mockService.Setup(s => s.DeleteAsync(id)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            _mockService.Verify(s => s.DeleteAsync(id), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result);

            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Result Deleted", msg);
        }
    }
}