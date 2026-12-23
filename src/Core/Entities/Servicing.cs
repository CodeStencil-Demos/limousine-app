using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class Servicing
{
    public int ServicingId { get; set; }

    public int LimousineId { get; set; }

    public int? MaintenanceTypeId { get; set; }

    public DateOnly Date { get; set; }

    public virtual Limousine Limousine { get; set; } = null!;

    public virtual MaintenanceType? MaintenanceType { get; set; }
}
