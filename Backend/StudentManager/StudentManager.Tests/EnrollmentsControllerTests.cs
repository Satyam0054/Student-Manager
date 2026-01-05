using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManager.API.Controllers;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;
using Xunit;

namespace StudentManager.Tests.Controllers
{
    public class EnrollmentControllerTests
    {
        private readonly Mock<IEnrollmentService> _mockService;
        private readonly EnrollmentController _controller;

        public EnrollmentControllerTests()
        {
            // Arrange: Setup the mock and inject it
            _mockService = new Mock<IEnrollmentService>();
            _controller = new EnrollmentController(_mockService.Object);
        }

        
        // 1. GET ALL TESTS


        [Fact(DisplayName = "GetAll: Returns OkResult with list of enrollments")]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var mockData = new List<EnrollmentModel>
            {
                new EnrollmentModel { EnrollmentID = 1, CourseName = "Math" },
                new EnrollmentModel { EnrollmentID = 2, CourseName = "Science" }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<EnrollmentModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

     
        // 2. GET BY ID TESTS
        

        [Theory(DisplayName = "GetById: Returns correctly based on existence")]
        [InlineData(1, true)]   // Exists
        [InlineData(999, false)] // Does not exist
        public async Task GetById_ReturnsExpectedResult(int id, bool exists)
        {
            // Arrange
            EnrollmentModel? mockResponse = exists
                ? new EnrollmentModel { EnrollmentID = id, CourseName = "History" }
                : null;

            _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(mockResponse);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            if (exists)
            {
                var okResult = Assert.IsType<OkObjectResult>(result);
                var model = Assert.IsType<EnrollmentModel>(okResult.Value);
                Assert.Equal(id, model.EnrollmentID);
            }
            else
            {
                Assert.IsType<NotFoundResult>(result);
            }
        }

        
        // 3. SPECIALIZED GET ROUTES (Student/Faculty)
     

        [Fact(DisplayName = "GetByStudentId: Returns Ok with enrollments for student")]
        public async Task GetByStudentId_ReturnsOk_WithData()
        {
            // Arrange
            int studentId = 101;
            var mockData = new List<EnrollmentModel>
            {
                new EnrollmentModel { EnrollmentID = 1, StudentID = studentId, CourseName = "Math" }
            };
            _mockService.Setup(s => s.GetByStudentIdAsync(studentId)).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetByStudentId(studentId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<EnrollmentModel>>(okResult.Value);
            Assert.Single(returnData); // Should have 1 item
            Assert.Equal(studentId, returnData.First().StudentID);
        }

        [Fact(DisplayName = "GetByFacultyId: Returns Ok with enrollments for faculty")]
        public async Task GetByFacultyId_ReturnsOk_WithData()
        {
            // Arrange
            int facultyId = 202;
            var mockData = new List<EnrollmentModel>
            {
                new EnrollmentModel { EnrollmentID = 5, CourseName = "Physics" }, // Logic assumes service filters correctly
                new EnrollmentModel { EnrollmentID = 6, CourseName = "Chemistry" }
            };
            _mockService.Setup(s => s.GetByFacultyIdAsync(facultyId)).ReturnsAsync(mockData);

            // Act
            var result = await _controller.GetByFacultyId(facultyId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<EnrollmentModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

        
        // 4. CREATE TESTS
        

        [Fact(DisplayName = "Create: Returns Ok and calls Service Add")]
        public async Task Create_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var newEnrollment = new EnrollmentModel { StudentID = 1, CourseID = 5 };
            _mockService.Setup(s => s.AddAsync(newEnrollment)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Create(newEnrollment);

            // Assert
            _mockService.Verify(s => s.AddAsync(newEnrollment), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Check success message using Reflection
            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Enrollment Created", msg);
        }

        [Fact(DisplayName = "Create: Returns 500 if Service throws error (e.g. invalid student ID)")]
        public async Task Create_PropagatesException_FromService()
        {
            // Arrange
            var newEnrollment = new EnrollmentModel { StudentID = 1 };
            // Simulate the service logic where it checks UserID -> StudentID and fails
            _mockService.Setup(s => s.AddAsync(It.IsAny<EnrollmentModel>()))
                        .ThrowsAsync(new Exception("Student profile not found"));

            // Act & Assert
            // Since the controller doesn't have a try-catch block for Create, 
            // the exception should bubble up (which is standard behavior for global error handling middleware).
            var ex = await Assert.ThrowsAsync<Exception>(() => _controller.Create(newEnrollment));
            Assert.Equal("Student profile not found", ex.Message);
        }

       
        // 5. UPDATE TESTS
       

        [Fact(DisplayName = "Update: Returns Ok and calls Service Update")]
        public async Task Update_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var updateModel = new EnrollmentModel { EnrollmentID = 1, EnrollmentStatus = "Completed" };
            _mockService.Setup(s => s.UpdateAsync(updateModel)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Update(updateModel);

            // Assert
            _mockService.Verify(s => s.UpdateAsync(updateModel), Times.Once);
            var okResult = Assert.IsType<OkObjectResult>(result);

            var msg = okResult.Value?.GetType().GetProperty("message")?.GetValue(okResult.Value, null);
            Assert.Equal("Enrollment Updated", msg);
        }

        
        // 6. DELETE TESTS
        

        [Theory(DisplayName = "Delete: Returns Ok for any ID")]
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
            Assert.Equal("Enrollment Deleted", msg);
        }
    }
}