using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(13, MinimumLength = 13)]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2025)]
        public int PublishedYear { get; set; }

        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; }

        [Range(1, int.MaxValue)]
        public int TotalCopies { get; set; }

        public ICollection<Borrowing> borrowings { get; set; } = new List<Borrowing>();
    }
}
