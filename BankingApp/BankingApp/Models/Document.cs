using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Document
    {
        [Key]
        public int DocumentId { get; set; }

        public int? UploadedByUserId { get; set; }
        [ForeignKey(nameof(UploadedByUserId))]
        public User? UploadedBy { get; set; }

        public string LinkedToEntity { get; set; } = null!; // e.g., "Customer:123"
        public string Path { get; set; } = null!; // Cloudinary URL or storage path
        public string? Type { get; set; } // KYC, Invoice, etc.
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
