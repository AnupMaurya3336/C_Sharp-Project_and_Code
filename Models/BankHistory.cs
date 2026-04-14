using System;
using System.Collections.Generic;

namespace Bank_Management_System.Models;

public partial class BankHistory
{
    public int Id { get; set; }

    public int? AccountId { get; set; }

    public string? Type { get; set; }

    public double? Amount { get; set; }

    public DateTime? Date { get; set; }

    public virtual Account? Account { get; set; }
}
