using LibraryManagement.Data;
using LibraryManagement.DTOs.Borrowing;
using LibraryManagement.Models;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services.Implementations
{
    public class BorrowingService : IBorrowingService
    {
        private readonly LibraryDbContext _dbContext;
        public BorrowingService(LibraryDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<BorrowingDto> BorrowBookAsync(CreateBorrowingDto borrowingDto)
        {
            //check book
            var book = await _dbContext.Books.FindAsync(borrowingDto.BookId);
            if (book == null)
                throw new InvalidOperationException("Book not found");

            //check the borrower
            var borrower = await _dbContext.Borrowers.FindAsync(borrowingDto.BorrowerId);
            if (borrower == null)
                throw new InvalidOperationException("borrower not found");

            //check if there is coppy of book
            if (book.AvailableCopies <= 0) throw new InvalidOperationException("No copies available for this book");

            //
            var borrowing = new Borrowing
            {

                BookId = borrowingDto.BookId,
                BorrowerId = borrowingDto.BorrowerId,
                BorrowDate = DateTime.UtcNow,
                IsReturned = false,
                ReturnDate = DateTime.Today.AddDays(14)
            };
            await _dbContext.AddAsync(borrowing);
            book.AvailableCopies--;
            await _dbContext.SaveChangesAsync();

            var result = await _dbContext.Borrowings
             .Include(b => b.Book)
             .Include(b => b.Borrower)
             .FirstOrDefaultAsync(b => b.Id == borrowing.Id);

            return MapToDto(result!);

        }

        public async Task<IEnumerable<BorrowingDto>> GetActiveBorrowingsAsync()
        {
            var borrowings = await _dbContext.Borrowings
                 .Include(b => b.Book)
                 .Include(b => b.Borrower)
                 .Where(b => !b.IsReturned)
                 .OrderByDescending(b => b.BorrowDate)
                 .ToListAsync();
            return borrowings.Select(MapToDto);

        }

        public async Task<IEnumerable<BorrowingDto>> GetBorrowerHistoryAsync(int borrowerId)
        {
            var borrowings= await _dbContext.Borrowings
                .Include(b => b.Book)
                .Include(b=>b.Borrower)
                .Where(b=>b.BorrowerId== borrowerId)
                .OrderByDescending(b=>b.BorrowDate)
                .ToListAsync();
            return borrowings.Select(MapToDto);


        
        }

        public async Task<IEnumerable<BorrowingDto>> GetOverdueBorrowingsAsync()
        {
            var borrowings = await _dbContext.Borrowings
                     .Include(b => b.Book)
                     .Include(b => b.Borrower)
                     .Where(b => !b.IsReturned&& b.DueDate <DateTime.Today)
                     .OrderByDescending(b => b.BorrowDate)
                     .ToListAsync();
            return borrowings.Select(MapToDto);

        }

        public async Task<BorrowingDto?> ReturnBookAsync(int borrowingId)
        {
          

            var borrowing= await  _dbContext.Borrowings
                .Include(c=>c.Book)
                .Include(c=>c.Borrower)
                .FirstOrDefaultAsync(c=>c.Id== borrowingId)
                ;

            if (borrowing is null) return null;

            if (borrowing.IsReturned == true) throw new InvalidOperationException("The book is returned already.");

            borrowing.ReturnDate = DateTime.UtcNow;
            borrowing.IsReturned = true;
            borrowing.Book.AvailableCopies++;

            await _dbContext.SaveChangesAsync();
            return MapToDto(borrowing);

                    


            throw new NotImplementedException();
        }
        private BorrowingDto MapToDto(Borrowing borrowing)
        {
            var now = DateTime.Now;
            var daysUntilDue = (borrowing.DueDate - now).Days;

            return new BorrowingDto
            {
                Id = borrowing.Id,
                BookId = borrowing.BookId,
                BookTitle = borrowing.Book.Title,
                BookAuthor = borrowing.Book.Author,
                BorrowerId = borrowing.BorrowerId,
                BorrowerName = $"{borrowing.Borrower.FirstName} {borrowing.Borrower.LastName}",
                BorrowDate = borrowing.BorrowDate,
                DueDate = borrowing.DueDate,
                ReturnDate = borrowing.ReturnDate,
                IsReturned = borrowing.IsReturned,
                DaysUntilDue = borrowing.IsReturned ? 0 : daysUntilDue,
                IsOverdue = !borrowing.IsReturned && borrowing.DueDate < now
            };
        }
    }
}

