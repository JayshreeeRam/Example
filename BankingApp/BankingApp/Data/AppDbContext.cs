using Microsoft.EntityFrameworkCore;
using BankingApp.Models;

namespace BankingApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Bank> Banks { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Beneficiary> Beneficiaries { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<SalaryDisbursement> SalaryDisbursements { get; set; } = null!;
        public DbSet<Document> Documents { get; set; } = null!;
        public DbSet<Report> Reports { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Example relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Client)
                .WithOne(c => c.User)
                .HasForeignKey<Client>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<Employee>(e => e.userID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Client>()
                .HasMany(c => c.Beneficiaries)
                .WithOne(b => b.Client)
                .HasForeignKey(b => b.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Client>()
                .HasMany(c => c.Employees)
                .WithOne(e => e.Client)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Client>()
                .HasMany(c => c.Payments)
                .WithOne(p => p.Client)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
               .HasOne(p => p.Beneficiary)
               .WithMany(b => b.Payments)
               .HasForeignKey(p => p.BeneficiaryId)
               .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<SalaryDisbursement>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.SalaryDisbursements)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasColumnType("decimal(18,4)"); // or use HasPrecision(18, 4)

            modelBuilder.Entity<SalaryDisbursement>()
                .Property(sd => sd.Amount)
                .HasColumnType("decimal(18,4)"); // or use HasPrecision(18, 4)

        }
    }
}
