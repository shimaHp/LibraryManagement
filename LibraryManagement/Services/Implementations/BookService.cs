using LibraryManagement.Data;
using LibraryManagement.DTOs.Book;
using LibraryManagement.Models;
using LibraryManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _dbContext;

        public BookService(LibraryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BookDto> CreateAsync(CreateBookDto createDto)
        {
            if (string.IsNullOrWhiteSpace(createDto.Title))
                return null;
            // 1️⃣ Check for existing ISBN
            var exists = await _dbContext.Books
                .AnyAsync(b => b.ISBN == createDto.ISBN);

            if (exists)
                return null; // or throw a ValidationException, depending on your style


            var book = new Book()
            {
                Author = createDto.Author,
                ISBN = createDto.ISBN,
                PublishedYear = createDto.PublishedYear,
                TotalCopies = createDto.TotalCopies,
                Title = createDto.Title,
            };
         
            //  Add to the database
            await _dbContext.Books.AddAsync(book);

            // 3 Save changes
            await _dbContext.SaveChangesAsync();

            //  Map back to a response DTO
            var result = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                AvailableCopies = book.AvailableCopies,
                TotalCopies = book.TotalCopies
            };

            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(x => x.Id == id);

            if (book != null)
            {
                _dbContext.Books.Remove(book);
                await _dbContext.SaveChangesAsync();
                return true;

            }
            return false;


        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _dbContext.Books.ToListAsync();

            // Map each Book → BookDto
            var bookDtos = books.Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                AvailableCopies = book.AvailableCopies,
                TotalCopies = book.TotalCopies

            });
            return bookDtos;
        }

        public async Task<BookDto?> GetByIdAsync(int id)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(x => x.Id == id);

            if (book == null)
                return null;

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                AvailableCopies = book.AvailableCopies,
                TotalCopies = book.TotalCopies
            };
        }

        public async Task<IEnumerable<BookDto>> SearchByTitleAsync(string title)
        {
            var books = await _dbContext.Books.Where(x=>x.Title.ToLower()==title.ToLower()).ToListAsync();

            // Map each Book → BookDto
            var bookDtos = books.Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                AvailableCopies = book.AvailableCopies,
                TotalCopies = book.TotalCopies

            });
            return bookDtos;
        }

        public async Task<BookDto?> UpdateAsync(int id, CreateBookDto updateDto)
        {
            var book =await _dbContext.Books.FirstOrDefaultAsync(c => c.Id == id);
            if (book == null) return null;
            book.Id= id;
            book.Title= updateDto.Title;
            book.Author= updateDto.Author;
            book.ISBN= updateDto.ISBN;
            book.PublishedYear= updateDto.PublishedYear;
            book.AvailableCopies = updateDto.AvailableCopies;
            book.TotalCopies= updateDto.TotalCopies;
           
            await _dbContext.SaveChangesAsync();


            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                AvailableCopies = book.AvailableCopies,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                TotalCopies = book.TotalCopies

            };
             



        }
    }
}
