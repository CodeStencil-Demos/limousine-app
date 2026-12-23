using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class TransactionRecord
{
    public int TransactionRecordId { get; set; }

    public int AccountId { get; set; }

    public int? PaymentMethodId { get; set; }

    public string? Name { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public string? OtherDetails { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual PaymentMethod? PaymentMethod { get; set; }
}
