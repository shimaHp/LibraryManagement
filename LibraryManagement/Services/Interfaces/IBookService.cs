using LibraryManagement.DTOs.Book;

namespace LibraryManagement.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto?> GetByIdAsync(int id);
        Task<BookDto> CreateAsync(CreateBookDto createDto);
        Task<BookDto?> UpdateAsync(int id, CreateBookDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<BookDto>> SearchByTitleAsync(string title);
    }
}
