using LibraryManagement.DTOs.Borrowing;

namespace LibraryManagement.Services.Interfaces
{
    public interface IBorrowingService
    {
        Task<BorrowingDto> BorrowBookAsync(CreateBorrowingDto borrowingDto);
        Task<BorrowingDto?> ReturnBookAsync(int borrowingId);
        Task<IEnumerable<BorrowingDto>> GetBorrowerHistoryAsync(int borrowerId);

        Task<IEnumerable<BorrowingDto>> GetOverdueBorrowingsAsync();
        Task<IEnumerable<BorrowingDto>> GetActiveBorrowingsAsync();
    }
}
