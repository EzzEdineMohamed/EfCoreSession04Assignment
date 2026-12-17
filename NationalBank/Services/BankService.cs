using System.Globalization;
using Microsoft.EntityFrameworkCore;
using NationalBank.Data;
using NationalBank.Entities;
using NationalBank.Helpers;

namespace NationalBank.Services;

public class BankService
{
    private readonly BankDbContext _db;

    public BankService(BankDbContext db) => _db = db;

    // ---------------------------------------------------------------
    // 1) Add a new Customer
    // ---------------------------------------------------------------
    public void AddCustomer()
    {
        ConsoleUi.Title("Add New Customer");

        string fullName = ConsoleInput.ReadRequired("Full Name", 100);

        string nationalId;
        while (true)
        {
            nationalId = ConsoleInput.ReadNationalId("National ID");
            string id = nationalId;
            if (!_db.Customers.Any(c => c.NationalId == id))
                break;
            ConsoleUi.Error("A customer with this National ID already exists.");
        }

        DateTime dateOfBirth = ConsoleInput.ReadDateOfBirth("Date of Birth");
        string email = ConsoleInput.ReadEmail("Email");
        string phone = ConsoleInput.ReadPhone("Phone");
        string address = ConsoleInput.ReadRequired("Address", 250);
        CustomerType type = ConsoleInput.ReadChoice("Customer Type", CustomerType.Individual, CustomerType.Business);

        if (type == CustomerType.Individual && AgeOn(dateOfBirth, DateTime.Today) < 18)
        {
            Console.WriteLine();
            ConsoleUi.Error("An individual customer must be at least 18 years old. Customer was not created.");
            return;
        }

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = type
        };

        _db.Customers.Add(customer);
        _db.SaveChanges();

        Console.WriteLine();
        ConsoleUi.Success($"Customer created successfully. CustomerId = {customer.Id}");
    }

    // ---------------------------------------------------------------
    // 2) Open a new Account for a Customer
    // ---------------------------------------------------------------
    public void OpenAccount()
    {
        ConsoleUi.Title("Open New Account");

        string accountNumber = ConsoleInput.ReadRequired("Account Number", 20);

        // Joint accounts: if the account already exists, the customer is just linked to it
        Account? existing = _db.Accounts.Find(accountNumber);

        AccountType accountType = AccountType.Savings;
        string branchCode;

        if (existing is null)
        {
            accountType = ConsoleInput.ReadChoice("Account Type", AccountType.Savings, AccountType.Current, AccountType.Business);
            branchCode = ConsoleInput.ReadRequired("Branch Code", 10).ToUpperInvariant();
        }
        else
        {
            branchCode = existing.BranchCode;
            ConsoleUi.Info($"Account '{accountNumber}' already exists ({existing.AccountType}, branch {branchCode}). " +
                           "The customer will be added as a joint owner.");
        }

        int customerId = ConsoleInput.ReadInt("Customer Id", 1);
        OwnershipType role = ConsoleInput.ReadChoice("Ownership Role", OwnershipType.Primary, OwnershipType.CoHolder);

        ConsoleUi.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

        Branch? branch = _db.Branches.Find(branchCode);
        if (branch is null)
        {
            ConsoleUi.Error($"Branch '{branchCode}' does not exist. Account was not created.");
            return;
        }

        Customer? customer = _db.Customers.Find(customerId);
        if (customer is null)
        {
            ConsoleUi.Error($"Customer #{customerId} does not exist. Account was not created.");
            return;
        }

        if (existing is not null)
        {
            if (_db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId))
            {
                ConsoleUi.Error($"Customer #{customerId} already owns account '{accountNumber}'.");
                return;
            }

            if (role == OwnershipType.Primary &&
                _db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.OwnershipType == OwnershipType.Primary))
            {
                ConsoleUi.Error($"Account '{accountNumber}' already has a Primary owner. Choose CoHolder instead.");
                return;
            }
        }
        else if (role == OwnershipType.CoHolder)
        {
            ConsoleUi.Error("A new account needs a Primary owner first. Open it as Primary, then add co-holders.");
            return;
        }

        if (existing is null)
        {
            _db.Accounts.Add(new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Now,
                BranchCode = branch.Code
            });
        }

        _db.CustomerAccounts.Add(new CustomerAccount
        {
            CustomerId = customer.Id,
            AccountNumber = accountNumber,
            OwnershipType = role,
            OwnershipStartDate = DateTime.Now,
            AccountStatus = AccountStatus.Active
        });

        _db.SaveChanges();

        if (existing is null)
            ConsoleUi.Success($"Account '{accountNumber}' created and linked to customer {customer.Id} as {role} owner.");
        else
            ConsoleUi.Success($"Customer {customer.Id} linked to account '{accountNumber}' as {role} owner.");
    }

    // ---------------------------------------------------------------
    // 3) Update Account Status (Active / Closed)
    // ---------------------------------------------------------------
    public void UpdateAccountStatus()
    {
        ConsoleUi.Title("Update Account Status");

        string accountNumber = ConsoleInput.ReadRequired("Account Number", 20);
        int customerId = ConsoleInput.ReadInt("Customer Id", 1);

        // Find by composite key (CustomerId, AccountNumber)
        CustomerAccount? link = _db.CustomerAccounts.Find(customerId, accountNumber);
        if (link is null)
        {
            ConsoleUi.Error($"Customer #{customerId} does not own account '{accountNumber}'.");
            return;
        }

        Console.WriteLine($"Current Status : {link.AccountStatus}");
        AccountStatus newStatus = ConsoleInput.ReadChoice("New Status", AccountStatus.Active, AccountStatus.Closed);

        if (newStatus == link.AccountStatus)
        {
            ConsoleUi.Info($"Status is already {newStatus}. Nothing changed.");
            return;
        }

        link.AccountStatus = newStatus;
        _db.SaveChanges();

        ConsoleUi.Success($"Status updated to {newStatus}.");
    }

    // ---------------------------------------------------------------
    // 4) Remove an Account from a Customer
    // ---------------------------------------------------------------
    public void RemoveAccountFromCustomer()
    {
        ConsoleUi.Title("Remove Account From Customer");

        string accountNumber = ConsoleInput.ReadRequired("Account Number", 20);
        int customerId = ConsoleInput.ReadInt("Customer Id", 1);

        CustomerAccount? link = _db.CustomerAccounts.Find(customerId, accountNumber);
        if (link is null)
        {
            Console.WriteLine();
            ConsoleUi.Error($"  Customer #{customerId} does not own account '{accountNumber}'.");
            return;
        }

        _db.CustomerAccounts.Remove(link);
        _db.SaveChanges();

        Console.WriteLine();
        ConsoleUi.Success("  Ownership link deleted.");

        // If nobody owns the account anymore, remove the account itself.
        // Its transactions are removed by the database (ON DELETE CASCADE).
        bool hasOwners = _db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber);
        if (!hasOwners)
        {
            Account? account = _db.Accounts.Find(accountNumber);
            if (account is not null)
            {
                _db.Accounts.Remove(account);
                _db.SaveChanges();
                ConsoleUi.Info($"      That was the last owner - account '{accountNumber}' was also removed.");
            }
        }
    }

    // ---------------------------------------------------------------
    // 5) List all Customers (with accounts) - Eager Loading
    // ---------------------------------------------------------------
    public void ListCustomers()
    {
        ConsoleUi.Title("All Customers");
        Console.WriteLine();

        var customers = _db.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("  (no customers yet)");
            return;
        }

        var culture = CultureInfo.InvariantCulture;

        foreach (var customer in customers)
        {
            Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ca in customer.CustomerAccounts.OrderBy(x => x.AccountNumber))
            {
                Account a = ca.Account;
                Console.WriteLine(string.Format(culture,
                    "       {0,-10} {1,-9} Balance: {2,12:N2}   {3,-8} {4,-8} @ {5}",
                    a.AccountNumber, a.AccountType, a.CurrentBalance,
                    ca.OwnershipType, ca.AccountStatus, a.Branch.Name));
            }
        }
    }

    // ---------------------------------------------------------------

    // Called after a failed SaveChanges so stale tracked entities don't break the next operation
    public void ResetTracking() => _db.ChangeTracker.Clear();

    private static int AgeOn(DateTime birthDate, DateTime today)
    {
        int age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }
}
