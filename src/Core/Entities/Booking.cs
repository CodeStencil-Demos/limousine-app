using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class Booking
{
    public int BookingId { get; set; }

    public int LimousineId { get; set; }

    public int CustomerId { get; set; }

    public int DriverId { get; set; }

    public int? ServiceRateId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<CustomerReview> CustomerReviews { get; set; } = new List<CustomerReview>();

    public virtual Driver Driver { get; set; } = null!;

    public virtual Limousine Limousine { get; set; } = null!;

    public virtual ServiceRate? ServiceRate { get; set; }

    public virtual ICollection<ViewVehicleAvailability> ViewVehicleAvailabilities { get; set; } = new List<ViewVehicleAvailability>();
}
