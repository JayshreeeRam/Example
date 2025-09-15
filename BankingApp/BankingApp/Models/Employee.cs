using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankingApp.Models
{
    public class Employee
    {
        [Key]

        public int EmployeeId { get; set; }

        public int? userID { get; set; }

        [ForeignKey(nameof(userID))]
        public User? User { get; set; }
        

        public string Name { get; set; } = null!;
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public string Position { get; set; }

        public decimal Salary { get; set; }

        public string? AccountNo { get; set; }

        public ICollection<SalaryDisbursement>? SalaryDisbursements { get; set; }
    }
}
