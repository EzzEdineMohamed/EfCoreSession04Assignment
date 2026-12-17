using System.Globalization;
using Microsoft.EntityFrameworkCore;
using NationalBank.Data;
using NationalBank.Helpers;
using NationalBank.Services;

namespace NationalBank;

internal class Program
{
    static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "National Bank - Management";

        using var db = new BankDbContext();

        // Creates the database and applies the migrations (InitialCreate + SeedData)
        // = same as "Update-Database" in the Package Manager Console.
        try
        {
            db.Database.Migrate();
        }
        catch (Exception ex)
        {
            ConsoleUi.Error("Could not connect to / create the database.");
            ConsoleUi.Error("Check the connection string in Data/BankDbContext.cs");
            ConsoleUi.Error($"Details: {ex.Message}");
            return;
        }

        var bank = new BankService(db);

        while (true)
        {
            ShowMenu();
            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            if (choice == "0")
                break;

            Action? operation = choice switch
            {
                "1" => bank.AddCustomer,
                "2" => bank.OpenAccount,
                "3" => bank.UpdateAccountStatus,
                "4" => bank.RemoveAccountFromCustomer,
                "5" => bank.ListCustomers,
                _ => null
            };

            if (operation is null)
            {
                ConsoleUi.Error($"'{choice}' is not a valid option. Please choose a number from 0 to 5.");
            }
            else
            {
                try
                {
                    operation();
                }
                catch (DbUpdateException ex)
                {
                    bank.ResetTracking();
                    ConsoleUi.Error($"Database error: {ex.InnerException?.Message ?? ex.Message}");
                }
                catch (Exception ex)
                {
                    bank.ResetTracking();
                    ConsoleUi.Error($"Unexpected error: {ex.Message}");
                }
            }

            ConsoleUi.Pause();
        }

        // Leaving the "using" block disposes the DbContext and closes the connection.
        Console.WriteLine("Goodbye! Connection closed.");
    }

    private static void ShowMenu()
    {
        ConsoleUi.Clear();
        Console.WriteLine("=======================================");
        Console.WriteLine("    National Bank - Management");
        Console.WriteLine("=======================================");
        Console.WriteLine("  1) Add a new Customer");
        Console.WriteLine("  2) Open a new Account for a Customer");
        Console.WriteLine("  3) Update Account Status (Active / Closed)");
        Console.WriteLine("  4) Remove an Account from a Customer");
        Console.WriteLine("  5) List all Customers (with accounts)");
        Console.WriteLine("  0) Exit");
        Console.WriteLine("---------------------------------------");
        Console.Write("  Enter choice: ");
    }
}
