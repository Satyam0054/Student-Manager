using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using StudentManager.API.Controllers;
using StudentManager.BLL.Interfaces;
using StudentManager.BLL.Models;

namespace StudentManager.Tests
{
    public class CoursesControllerTests
    {

        private readonly Mock<ICourseService> _mockService;
        private readonly CoursesController _controller;
        public CoursesControllerTests()
        {

            _mockService = new Mock<ICourseService>();


            _controller = new CoursesController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOk_WhenCoursesExist()
        {

            var fakeCourses = new List<CourseModel>
    {
        new CourseModel { CourseID = 101, CourseName = "Mathematics" },
        new CourseModel { CourseID = 102, CourseName = "Science" }
    };


            _mockService.Setup(s => s.GetAllAsync())
                        .ReturnsAsync(fakeCourses);


            var result = await _controller.GetAll();


            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnData = Assert.IsAssignableFrom<IEnumerable<CourseModel>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenIdExists()
        {

            int validId = 101;
            var mockCourse = new CourseModel { CourseID = 101, CourseName = "History" };


            _mockService.Setup(s => s.GetByIdAsync(validId))
                        .ReturnsAsync(mockCourse);


            var result = await _controller.GetById(validId);


            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedModel = Assert.IsType<CourseModel>(okResult.Value);
            Assert.Equal("History", returnedModel.CourseName);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenIdDoesNotExist()
        {

            int invalidId = 999;


            _mockService.Setup(s => s.GetByIdAsync(invalidId))
                        .ReturnsAsync((CourseModel?)null);


            var result = await _controller.GetById(invalidId);


            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsOk_AndCallsService()
        {
            
            var newCourse = new CourseModel { CourseName = "Physics", CourseCode = 101 };

            
            var result = await _controller.Create(newCourse);

            
            Assert.IsType<OkObjectResult>(result);
            
            _mockService.Verify(s => s.AddAsync(newCourse), Times.Once);
        }

        [Fact]
        public async Task Update_ReturnsOk_AndCallsService()
        {
            
            var updateModel = new CourseModel { CourseID = 101, CourseName = "Advanced Physics" };

            
            var result = await _controller.Update(updateModel);

            
            Assert.IsType<OkObjectResult>(result);
            
            _mockService.Verify(s => s.UpdateAsync(updateModel), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsOk_AndCallsService()
        {
            
            int idToDelete = 202;

            
            var result = await _controller.Delete(idToDelete);

           
            Assert.IsType<OkObjectResult>(result);
            
            _mockService.Verify(s => s.DeleteAsync(idToDelete), Times.Once);
        }
    }
}