using System.ComponentModel.DataAnnotations;

namespace BankingApp.Models
{
    public class Bank
    {
        [Key]
        public int BankId { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public string? ContactInfo { get; set; }

        public ICollection<Customer>? Customers { get; set; }
        public ICollection<Client>? Clients { get; set; }
    }
}
