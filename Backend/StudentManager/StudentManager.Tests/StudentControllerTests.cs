using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManager.API.Controllers;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using Xunit;

namespace StudentManager.Tests.Controllers
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentService> _mockService;
        private readonly StudentController _controller;

        public StudentControllerTests()
        {
            // Arrange: Setup the mock service and inject it into the controller
            _mockService = new Mock<IStudentService>();
            _controller = new StudentController(_mockService.Object);
        }

        
        // 1. GET ALL TESTS
        

        [Fact(DisplayName = "GetAll: Returns OkResult with list of students")]
        public async Task GetAll_ReturnsOk_WithListOfStudents()
        {
            // Arrange
            var mockList = new List<StudentModel>
            {
                new StudentModel { StudentID = 1, Name = "John" },
                new StudentModel { StudentID = 2, Name = "Jane" }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(mockList);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<StudentModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

        
        // 2. GET PAGED TESTS (Fact & Theory)
       

        [Theory(DisplayName = "GetPaged: Returns OkResult with correct pagination data")]
        [InlineData(1, 5, "")]
        [InlineData(2, 10, "Smith")]
        public async Task GetPaged_ReturnsOk_WithPagedResult(int page, int pageSize, string search)
        {
            // Arrange
            var expectedResult = new PagedResult<StudentModel>
            {
                Data = new List<StudentModel> { new StudentModel { Name = "Test" } },
                TotalCount = 1,
                PageNumber = page,
                PageSize = pageSize
            };

            _mockService.Setup(s => s.GetPagedAsync(page, pageSize, search))
                        .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetPaged(page, pageSize, search);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnModel = Assert.IsType<PagedResult<StudentModel>>(okResult.Value);
            Assert.Equal(page, returnModel.PageNumber);
        }

        [Fact(DisplayName = "GetPaged: Returns 500 InternalServerError when Service throws exception")]
        public async Task GetPaged_Returns500_OnServiceException()
        {
            // Arrange
            _mockService.Setup(s => s.GetPagedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                        .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.GetPaged(1, 10, "");

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
            Assert.Contains("Internal Server Error", objectResult.Value?.ToString());
        }

        
        // 3. GET BY ID TESTS
        

        [Fact(DisplayName = "GetById: Returns OkResult when Student exists")]
        public async Task GetById_ReturnsOk_WhenStudentExists()
        {
            // Arrange
            int studentId = 1;
            var mockStudent = new StudentModel { StudentID = studentId, Name = "John" };
            _mockService.Setup(s => s.GetByIdAsync(studentId)).ReturnsAsync(mockStudent);

            // Act
            var result = await _controller.GetById(studentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnStudent = Assert.IsType<StudentModel>(okResult.Value);
            Assert.Equal(studentId, returnStudent.StudentID);
        }

        [Fact(DisplayName = "GetById: Returns NotFound when Student does not exist")]
        public async Task GetById_ReturnsNotFound_WhenStudentIsNull()
        {
            // Arrange
            _mockService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((StudentModel?)null);

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        
        // 4. ADD (CREATE) TESTS
        

        [Fact(DisplayName = "Add: Returns OkResult when Model is valid")]
        public async Task Add_ReturnsOk_WhenModelIsValid()
        {
            // Arrange
            var newStudent = new StudentModel { StudentID = 1, Name = "New Student" };
            // Simulate AddAsync completing successfully
            _mockService.Setup(s => s.AddAsync(newStudent)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Add(newStudent);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            // Using Reflection to check anonymous type property "message"
            var message = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Student created successfully", message);
        }

        [Fact(DisplayName = "Add: Returns BadRequest when ModelState is Invalid")]
        public async Task Add_ReturnsBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var newStudent = new StudentModel(); // Empty model
            _controller.ModelState.AddModelError("Name", "Name is required"); // Manually trigger validation error

            // Act
            var result = await _controller.Add(newStudent);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            // Verify AddAsync was NEVER called
            _mockService.Verify(s => s.AddAsync(It.IsAny<StudentModel>()), Times.Never);
        }

        
        // 5. UPDATE TESTS
        

        [Fact(DisplayName = "Update: Returns OkResult when IDs match")]
        public async Task Update_ReturnsOk_WhenIdsMatch()
        {
            // Arrange
            int id = 1;
            var updateModel = new StudentModel { StudentID = 1, Name = "Updated Name" };
            _mockService.Setup(s => s.UpdateAsync(updateModel)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Update(id, updateModel);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var message = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Student updated successfully", message);
        }

        [Fact(DisplayName = "Update: Returns BadRequest when URL ID and Body ID mismatch")]
        public async Task Update_ReturnsBadRequest_WhenIdsMismatch()
        {
            // Arrange
            int urlId = 1;
            var updateModel = new StudentModel { StudentID = 2, Name = "Mismatch" }; // ID 2 vs 1

            // Act
            var result = await _controller.Update(urlId, updateModel);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("ID mismatch", badRequest.Value);
        }

       
        // 6. DELETE TESTS
        

        [Theory(DisplayName = "Delete: Returns OkResult for valid IDs")]
        [InlineData(1)]
        [InlineData(100)]
        public async Task Delete_ReturnsOk_WhenCalled(int id)
        {
            // Arrange
            _mockService.Setup(s => s.DeleteAsync(id)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var message = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Student deleted successfully", message);
        }
    }
}