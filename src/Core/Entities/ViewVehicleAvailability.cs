using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class ViewVehicleAvailability
{
    public int ViewVehicleAvailabilityId { get; set; }

    public int BookingId { get; set; }

    public DateOnly AvailabilityDate { get; set; }

    public virtual Booking Booking { get; set; } = null!;
}
