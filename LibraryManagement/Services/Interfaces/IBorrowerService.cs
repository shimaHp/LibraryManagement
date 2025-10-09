using LibraryManagement.DTOs.Borrower;

namespace LibraryManagement.Services.Interfaces
{
    public interface IBorrowerService
    {
        Task<IEnumerable<BorrowerDto>> GetAllAsync();
        Task<BorrowerDto> GetByIdAsync(int id);

        Task<BorrowerDto> CreateBorrower(CreateBorrowerDto createBorrowerDto);
        Task<BorrowerDto?> UpdateBorrower(int id,CreateBorrowerDto createBorrowerDto);
        Task<bool> DeleteBorrowerAsync(int id);

    }
}
