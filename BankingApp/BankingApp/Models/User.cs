using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Role { get; set; } = "ClientUser"; // SuperAdmin, BankUser, ClientUser

        [MaxLength(200)]
        public string? Email { get; set; }

        // Navigation properties
        public Client? Client { get; set; }
        public Employee? Employee { get; set; }
    }
}
