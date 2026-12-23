namespace Application.DTOs
{
    public class LimousineDto
    {
        public int LimousineId { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Color { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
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
    }
}

