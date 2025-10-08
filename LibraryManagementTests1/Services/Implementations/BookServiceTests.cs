using Xunit;
using LibraryManagement.Services.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;

namespace LibraryManagement.Services.Implementations.Tests
{
    public class BookServiceTests
    {
        [Fact]
        public void Add_ShouldIncreaseCount_WhenNewBookAdded()
        {
            // Arrange
            var service = new BookService();
            var book = new Book { Title = "Test", Author = "Author" };

            // Act
            service.Add(book);

            // Assert
            Assert.Single(service.GetAll());
            Assert.Equal(1, book.Id); // if BookService sets Id
        }


        [Fact()]
        public void CreateAsyncTest()
        {

        }

        [Fact()]
        public void DeleteAsyncTest()
        {

        }

        [Fact()]
        public void GetAllAsyncTest()
        {

        }

        [Fact()]
        public void GetByIdAsyncTest()
        {

        }

        [Fact()]
        public void SearchByTitleAsyncTest()
        {

        }

        [Fact()]
        public void UpdateAsyncTest()
        {

        }
    }
}