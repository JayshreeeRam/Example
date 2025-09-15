using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Report
    {
        [Key]
        public int ReportId { get; set; }

        public int? GeneratedByUserId { get; set; }
        [ForeignKey(nameof(GeneratedByUserId))]
        public User? GeneratedBy { get; set; }

        public string Type { get; set; } = null!; // transaction, onboarding, payroll
        public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
        public string? Path { get; set; } // report storage/link
    }
}
