using LibraryManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs.Borrower
{
    public class BorrowerDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}"; // Computed property
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime MembershipDate { get; set; }
    }
}
