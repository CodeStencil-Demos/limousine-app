using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class Limousine
{
    public int LimousineId { get; set; }

    public string Make { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int Year { get; set; }

    public string? Color { get; set; }

    public string LicensePlate { get; set; } = null!;

    public int? SeatingCapacity { get; set; }

    public string? Amenities { get; set; }

    public string? InsuranceDetails { get; set; }

    public string? DriverName { get; set; }

    public string? DriverContact { get; set; }

    public string? MaintenanceStatus { get; set; }

    public DateOnly? LastMaintenanceDate { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public decimal? PurchasePrice { get; set; }

    public decimal? CurrentValue { get; set; }

    public bool? IsAvailable { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<Servicing> Servicings { get; set; } = new List<Servicing>();
}
