using LibraryManagement.Data;
using LibraryManagement.DTOs.Book;
using LibraryManagement.DTOs.Borrower;
using LibraryManagement.Models;
using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services.Implementations
{
    public class BorrowerService : IBorrowerService
    {
        private readonly LibraryDbContext _dbContext;

        public BorrowerService(LibraryDbContext dbContext)
        {
            _dbContext = dbContext;

        }


        public async Task<IEnumerable<BorrowerDto>> GetAllAsync()
        {
            var borrowers = await _dbContext.Borrowers.ToListAsync();

            var borrowerDto = borrowers.Select(borrowers => new BorrowerDto
            {

                Id = borrowers.Id,
                FirstName = borrowers.FirstName,
                LastName = borrowers.LastName,
                Email = borrowers.Email,
                MembershipDate = borrowers.MembershipDate,
                Phone = borrowers.Phone,

            });
            return borrowerDto;

        }

        public async Task<BorrowerDto> GetByIdAsync(int id)
        {
            var borrower = await _dbContext.Borrowers.FirstOrDefaultAsync(x => x.Id == id);

            if (borrower == null) return null;

            return new BorrowerDto
            {
                Id = borrower.Id,
                FirstName = borrower.FirstName,
                LastName = borrower.LastName,
                Email = borrower.Email,
                MembershipDate = borrower.MembershipDate,
                Phone = borrower.Phone

            };
        }
        public async Task<BorrowerDto> CreateBorrower(CreateBorrowerDto createBorrowerDto)
        {
            var borrower = new Borrower
            {
                FirstName = createBorrowerDto.FirstName,
                LastName = createBorrowerDto.LastName,
                Email = createBorrowerDto.Email,
                Phone = createBorrowerDto.Phone,

            };
            await _dbContext.Borrowers.AddAsync(borrower);
            await _dbContext.SaveChangesAsync();

            var borrowerDto = new BorrowerDto
            {
                FirstName = borrower.FirstName,
                LastName = borrower.LastName,
                Email = borrower.Email,
                Phone = borrower.Phone,
                Id = borrower.Id,
            };
            return borrowerDto;
        }

        public async Task<bool> DeleteBorrowerAsync(int id)
        {
           var borrower= await _dbContext.Borrowers.FirstOrDefaultAsync(b => b.Id == id);
            if(borrower == null) return false;
            return true;
        }



        public async Task<BorrowerDto?> UpdateBorrower(int id, CreateBorrowerDto createBorrowerDto)
        {
            var borrower = await _dbContext.Borrowers.FirstOrDefaultAsync(b => b.Id == id);
            if (borrower == null) return null;
            borrower.FirstName = createBorrowerDto.FirstName;
            borrower.LastName = createBorrowerDto.LastName;
            borrower.Phone = createBorrowerDto.Phone;
            borrower.Email= createBorrowerDto.Email;

            await _dbContext.SaveChangesAsync();

            return new BorrowerDto
            {
                FirstName = borrower.FirstName,
                LastName = borrower.LastName,
                Phone = borrower.Phone,
                Email = borrower.Email,
            };

        }
    }
}
