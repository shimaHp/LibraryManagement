using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs.Book
{
    public class CreateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [MaxLength(100)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "ISBN must be exactly 13 characters")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN must contain only digits")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2025, ErrorMessage = "Published year must be between 1000 and 2025")]
        public int PublishedYear { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Total copies must be at least 1")]
        public int TotalCopies { get; set; }
        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; }
    }
}
