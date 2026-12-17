namespace NationalBank.Entities;

public class Branch
{
    public string Code { get; set; } = null!;          // PK  (e.g. CAI-01)
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;

    // Branch (1) --- Manage --- (1) Manager
    public Manager? Manager { get; set; }

    // Branch (1) --- Belong --- (M) Account
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
