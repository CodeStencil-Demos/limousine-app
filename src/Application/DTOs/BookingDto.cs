namespace Application.DTOs
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public int LimousineId { get; set; }
        public int CustomerId { get; set; }
        public int DriverId { get; set; }
        public int? ServiceRateId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}

