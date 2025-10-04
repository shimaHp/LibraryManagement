using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Borrower
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public DateTime MembershipDate { get; set; }
    
        public ICollection<Borrowing> borrowings { get; set; } = new List<Borrowing>();

    }
}
