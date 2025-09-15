using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Beneficiary
    {
        [Key]
        public int BeneficiaryId { get; set; }

        public int ClientId { get; set; }
        [ForeignKey(nameof(ClientId))]
        public Client? Client { get; set; }

        public string Name { get; set; } = null!;
        public string? AccountNo { get; set; }
        public string? BankDetails { get; set; }

        public ICollection<Payment>? Payments { get; set; }
    }
}
