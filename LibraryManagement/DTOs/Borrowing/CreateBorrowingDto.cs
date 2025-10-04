using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs.Borrowing
{
    public class CreateBorrowingDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Book ID must be positive")]
        public int BookId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Borrower ID must be positive")]
        public int BorrowerId { get; set; }
    }
}
