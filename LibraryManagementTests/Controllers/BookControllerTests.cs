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
            var actionResult = await controller.GetById(1);

            // Extract the actual result from ActionResult<BookDto>
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

            var returnedBook = Assert.IsType<BookDto>(okResult.Value);
            Assert.Equal("Clean Code", returnedBook.Title);
        }
        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenBookDoesNotExist()
        {
            // Arrange
            var mockService = new Mock<IBookService>();
            mockService.Setup(s => s.GetByIdAsync(99))
                       .ReturnsAsync((BookDto?)null);

            var controller = new BookController(mockService.Object);

            // Act
            var actionResult = await controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction_WhenSuccessful()
        {
            // Arrange
            var mockService = new Mock<IBookService>();
            var createDto = new CreateBookDto
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                ISBN = "1234567890123",
                TotalCopies = 5,
                AvailableCopies = 5
            };

            var createdBook = new BookDto
            {
                Id = 10,
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                ISBN = "1234567890123"
            };

            mockService.Setup(s => s.CreateAsync(createDto))
                       .ReturnsAsync(createdBook);

            var controller = new BookController(mockService.Object);

            // Act
            var actionResult = await controller.Create(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var returnedBook = Assert.IsType<BookDto>(createdResult.Value);
            Assert.Equal("The Pragmatic Programmer", returnedBook.Title);
            Assert.Equal(10, returnedBook.Id);
            Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        }
    }
}
