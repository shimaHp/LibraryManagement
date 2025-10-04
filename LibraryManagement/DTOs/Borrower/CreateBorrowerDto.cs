using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs.Borrower
{
    public class CreateBorrowerDto
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone(ErrorMessage = "Invalid phone format")]
        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;
    }
}
