using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        public int BankId { get; set; }
        [ForeignKey(nameof(BankId))]
        public Bank? Bank { get; set; }

        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public string? DocumentsJson { get; set; } 

        public bool IsVerified { get; set; } = false;
    }
}
