using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class ServiceRate
{
    public int ServiceRateId { get; set; }

    public string ServiceType { get; set; } = null!;

    public decimal HourlyRate { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
