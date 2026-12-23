using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class Account
{
    public int AccountId { get; set; }

    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<TransactionRecord> TransactionRecords { get; set; } = new List<TransactionRecord>();
}
