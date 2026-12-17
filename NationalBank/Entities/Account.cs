namespace NationalBank.Entities;

public class Account
{
    public string AccountNumber { get; set; } = null!;   // PK
    public decimal CurrentBalance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }

    public string BranchCode { get; set; } = null!;
    public Branch Branch { get; set; } = null!;

    // Joint accounts: one account can be shared by many customers
    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

    // Account (1) --- Related --- (M) Transaction
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
