using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class Contract
{
    public int ContractId { get; set; }

    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}
