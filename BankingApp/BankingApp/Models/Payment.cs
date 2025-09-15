using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        // FK → Client
        [ForeignKey("Client")]
        public int ClientId { get; set; }
        public Client Client { get; set; }

        // FK → Beneficiary (nullable if you want SET NULL)
        [ForeignKey("Beneficiary")]
        public int? BeneficiaryId { get; set; }   // ✅ Nullable
        public Beneficiary? Beneficiary { get; set; }



        [Column(TypeName = "decimal(18,2)")]  // ✅ Banking precision
        public decimal Amount { get; set; }

        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
