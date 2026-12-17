using Microsoft.EntityFrameworkCore;
using NationalBank.Data.Seed;
using NationalBank.Entities;

namespace NationalBank.Data;

public class BankDbContext : DbContext
{
    // LocalDB is installed with Visual Studio Community by default.
    // If you use SQL Server / SQL Express, change the Server part:  Server=.;  or  Server=.\SQLEXPRESS;
    public const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public DbSet<Branch> Branches { get; set; } = null!;
    public DbSet<Manager> Managers { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<CustomerAccount> CustomerAccounts { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);
        modelBuilder.Seed();   // seed data -> "SeedData" migration
    }
}
