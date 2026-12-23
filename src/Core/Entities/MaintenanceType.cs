using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class MaintenanceType
{
    public int MaintenanceTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Servicing> Servicings { get; set; } = new List<Servicing>();
}
