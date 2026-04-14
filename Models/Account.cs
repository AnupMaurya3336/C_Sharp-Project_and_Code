using System;
using System.Collections.Generic;

namespace Bank_Management_System.Models;

public partial class Account
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string? AccountNumber { get; set; }

    public double? Balance { get; set; }

    public virtual ICollection<BankHistory> BankHistories { get; set; } = new List<BankHistory>();
}
