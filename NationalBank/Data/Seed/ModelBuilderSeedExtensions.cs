using Microsoft.EntityFrameworkCore;
using NationalBank.Entities;

namespace NationalBank.Data.Seed;

public static class ModelBuilderSeedExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>().HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "12 Tahrir Square, Cairo", PhoneNumber = "0223456789" },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "45 Corniche Road, Alexandria", PhoneNumber = "0334567890" },
            new Branch { Code = "GIZ-01", Name = "Giza Branch", Address = "8 Pyramids Street, Giza", PhoneNumber = "0235678901" });

        modelBuilder.Entity<Manager>().HasData(
            new Manager { Id = 1, FullName = "Khaled Mansour", Email = "khaled.mansour@nationalbank.com", PhoneNumber = "01011112222", HireDate = new DateTime(2015, 3, 1), BranchCode = "CAI-01" },
            new Manager { Id = 2, FullName = "Hoda Samir", Email = "hoda.samir@nationalbank.com", PhoneNumber = "01122223333", HireDate = new DateTime(2017, 9, 15), BranchCode = "ALX-01" },
            new Manager { Id = 3, FullName = "Tarek Fathy", Email = "tarek.fathy@nationalbank.com", PhoneNumber = "01233334444", HireDate = new DateTime(2019, 1, 10), BranchCode = "GIZ-01" });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Ahmed Ali", NationalId = "29001011234567", DateOfBirth = new DateTime(1990, 1, 1), Email = "ahmed.ali@gmail.com", PhoneNumber = "01001234567", Address = "10 Nasr Street, Cairo", CustomerType = CustomerType.Individual },
            new Customer { Id = 2, FullName = "Nile Trading LLC", NationalId = "30505151234567", DateOfBirth = new DateTime(2005, 5, 15), Email = "info@niletrading.com", PhoneNumber = "0345678901", Address = "22 Port Said Street, Alexandria", CustomerType = CustomerType.Business });

        modelBuilder.Entity<Account>().HasData(
            new Account { AccountNumber = "2001-CUR", CurrentBalance = 15400.00m, AccountType = AccountType.Current, OpeningDate = new DateTime(2023, 3, 1), BranchCode = "CAI-01" },
            new Account { AccountNumber = "3000-BUS", CurrentBalance = 120000.00m, AccountType = AccountType.Business, OpeningDate = new DateTime(2022, 11, 10), BranchCode = "ALX-01" });

        modelBuilder.Entity<CustomerAccount>().HasData(
            new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2023, 3, 1), AccountStatus = AccountStatus.Active },
            new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2022, 11, 10), AccountStatus = AccountStatus.Active });

        modelBuilder.Entity<Transaction>().HasData(
            new Transaction { TransactionNumber = 1, AccountNumber = "2001-CUR", TransactionDate = new DateTime(2023, 3, 1), Amount = 20000.00m, TransactionType = TransactionType.Deposit, Note = "Opening deposit" },
            new Transaction { TransactionNumber = 2, AccountNumber = "2001-CUR", TransactionDate = new DateTime(2023, 4, 10), Amount = 4600.00m, TransactionType = TransactionType.Withdrawal, Note = "ATM withdrawal" },
            new Transaction { TransactionNumber = 3, AccountNumber = "3000-BUS", TransactionDate = new DateTime(2022, 11, 10), Amount = 120000.00m, TransactionType = TransactionType.Deposit, Note = "Opening deposit" });
    }
}
