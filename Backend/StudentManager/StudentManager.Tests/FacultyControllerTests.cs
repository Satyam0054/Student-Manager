using Moq; // The tool for faking
using Xunit; // The testing framework
using Microsoft.AspNetCore.Mvc; // For API responses
using StudentManager.API.Controllers; // Your Controller
using StudentManager.BLL.Interfaces; // Your Service Interface
using StudentManager.BLL.Models; // Your Data Models

namespace StudentManager.Tests
{
    public class FacultyControllerTests
    {
        private readonly Mock<IFacultyService> _mockService;
        private readonly FacultyController _controller;


        public FacultyControllerTests()
        {

            _mockService = new Mock<IFacultyService>();

            _controller = new FacultyController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOk_WhenDataExists()
        {

            var fakeList = new List<FacultyModel>
    {
        new FacultyModel { FacultyID = 1, Name = "Professor X" },
        new FacultyModel { FacultyID = 2, Name = "Professor Y" }
    };

            _mockService.Setup(service => service.GetAllAsync())
                        .ReturnsAsync(fakeList);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);


            var returnData = Assert.IsAssignableFrom<IEnumerable<FacultyModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenIdExists()
        {

            int validId = 1;
            var mockFaculty = new FacultyModel { FacultyID = 1, Name = "Existing Teacher" };


            _mockService.Setup(s => s.GetByIdAsync(validId))
                        .ReturnsAsync(mockFaculty);


            var result = await _controller.GetById(validId);


            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedModel = Assert.IsType<FacultyModel>(okResult.Value);
            Assert.Equal("Existing Teacher", returnedModel.Name);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenIdDoesNotExist()
        {

            int invalidId = 99;


            _mockService.Setup(s => s.GetByIdAsync(invalidId))
                        .ReturnsAsync((FacultyModel?)null);


            var result = await _controller.GetById(invalidId);


            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsOk_AndCallsService()
        {

            var newFaculty = new FacultyModel { Name = "New Teacher", Email = "new@test.com" };




            var result = await _controller.Create(newFaculty);


            Assert.IsType<OkObjectResult>(result);


            _mockService.Verify(s => s.AddAsync(newFaculty), Times.Once);
        }

        [Fact]
        public async Task Update_ReturnsOk_AndCallsService()
        {
            // --- 1. ARRANGE ---
            var updateModel = new FacultyModel { FacultyID = 1, Name = "Updated Name" };

            // --- 2. ACT ---
            var result = await _controller.Update(updateModel);

            // --- 3. ASSERT ---
            // Check for 200 OK
            Assert.IsType<OkObjectResult>(result);

            // Verify the service UpdateAsync was called exactly once with our model
            _mockService.Verify(s => s.UpdateAsync(updateModel), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsOk_AndCallsService()
        {
            
            int idToDelete = 5;

            
            var result = await _controller.Delete(idToDelete);

          
            Assert.IsType<OkObjectResult>(result);

          
            _mockService.Verify(s => s.DeleteAsync(idToDelete), Times.Once);
        }
    }
}