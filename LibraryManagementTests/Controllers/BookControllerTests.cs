using LibraryManagement.DTOs.Book;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Assert = Xunit.Assert;

namespace LibraryManagement.Controllers.Tests
{
    public class BookControllerTests
    {


        //public void Add_ShouldIncreaseCount_WhenNewBookAdded()

        [Fact]
       
        public async Task GetById_ShouldReturnOk_WhenBookExists()
        {
            // Arrange
            var mockService = new Mock<IBookService>();
            var sampleBook = new BookDto
            {
                Id = 1,
                Title = "Clean Code",
                Author = "Robert C. Martin"
            };

            mockService.Setup(s => s.GetByIdAsync(1))
                       .ReturnsAsync(sampleBook);

            var controller = new BookController(mockService.Object);

            // Act
            var actionResult = await controller.GetByIdAsync(1);

            // Extract the actual result from ActionResult<BookDto>
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            var returnedBook = Assert.IsType<BookDto>(okResult.Value);
            Assert.Equal("Clean Code", returnedBook.Title);
        }
    }
}
