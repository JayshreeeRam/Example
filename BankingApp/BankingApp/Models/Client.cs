using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        public int? BankId { get; set; }
        [ForeignKey(nameof(BankId))]
        public Bank? Bank { get; set; }

        public int? CustomerId { get; set; } // link to original Customer record
        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }

        public int? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        public string Name { get; set; } = null!;
        public string? VerificationStatus { get; set; }
        public string? AccountNo { get; set; }

        public ICollection<Beneficiary>? Beneficiaries { get; set; }
        public ICollection<Employee>? Employees { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}
