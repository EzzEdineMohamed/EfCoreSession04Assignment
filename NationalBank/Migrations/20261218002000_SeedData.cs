using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NationalBank.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "45 Corniche Road, Alexandria", "Alexandria Branch", "0334567890" },
                    { "CAI-01", "12 Tahrir Square, Cairo", "Cairo Main Branch", "0223456789" },
                    { "GIZ-01", "8 Pyramids Street, Giza", "Giza Branch", "0235678901" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CustomerType", "DateOfBirth", "Email", "FullName", "NationalId", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "10 Nasr Street, Cairo", "Individual", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.ali@gmail.com", "Ahmed Ali", "29001011234567", "01001234567" },
                    { 2, "22 Port Said Street, Alexandria", "Business", new DateTime(2005, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@niletrading.com", "Nile Trading LLC", "30505151234567", "0345678901" }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "AccountNumber", "AccountType", "BranchCode", "CurrentBalance", "OpeningDate" },
                values: new object[,]
                {
                    { "2001-CUR", "Current", "CAI-01", 15400.00m, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "3000-BUS", "Business", "ALX-01", 120000.00m, new DateTime(2022, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "CAI-01", "khaled.mansour@nationalbank.com", "Khaled Mansour", new DateTime(2015, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01011112222" },
                    { 2, "ALX-01", "hoda.samir@nationalbank.com", "Hoda Samir", new DateTime(2017, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01122223333" },
                    { 3, "GIZ-01", "tarek.fathy@nationalbank.com", "Tarek Fathy", new DateTime(2019, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01233334444" }
                });

            migrationBuilder.InsertData(
                table: "CustomerAccounts",
                columns: new[] { "AccountNumber", "CustomerId", "AccountStatus", "OwnershipStartDate", "OwnershipType" },
                values: new object[,]
                {
                    { "2001-CUR", 1, "Active", new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Primary" },
                    { "3000-BUS", 2, "Active", new DateTime(2022, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Primary" }
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "TransactionNumber", "AccountNumber", "Amount", "Note", "TransactionDate", "TransactionType" },
                values: new object[,]
                {
                    { 1, "2001-CUR", 20000.00m, "Opening deposit", new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deposit" },
                    { 2, "2001-CUR", 4600.00m, "ATM withdrawal", new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Withdrawal" },
                    { 3, "3000-BUS", 120000.00m, "Opening deposit", new DateTime(2022, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deposit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "Transactions", keyColumn: "TransactionNumber", keyValues: new object[] { 1, 2, 3 });

            migrationBuilder.DeleteData(table: "CustomerAccounts", keyColumns: new[] { "AccountNumber", "CustomerId" }, keyValues: new object[] { "2001-CUR", 1 });
            migrationBuilder.DeleteData(table: "CustomerAccounts", keyColumns: new[] { "AccountNumber", "CustomerId" }, keyValues: new object[] { "3000-BUS", 2 });

            migrationBuilder.DeleteData(table: "Managers", keyColumn: "Id", keyValues: new object[] { 1, 2, 3 });
            migrationBuilder.DeleteData(table: "Accounts", keyColumn: "AccountNumber", keyValues: new object[] { "2001-CUR", "3000-BUS" });
            migrationBuilder.DeleteData(table: "Customers", keyColumn: "Id", keyValues: new object[] { 1, 2 });
            migrationBuilder.DeleteData(table: "Branches", keyColumn: "Code", keyValues: new object[] { "ALX-01", "CAI-01", "GIZ-01" });
        }
    }
}
