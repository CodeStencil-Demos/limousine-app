using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class Driver
{
    public int DriverId { get; set; }

    public string Name { get; set; } = null!;

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public int? StateId { get; set; }

    public string? ZipCode { get; set; }

    public string? Phone { get; set; }

    public string? OtherDetails { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual State? State { get; set; }
}
