namespace Application.DTOs
{
    public class ViewVehicleAvailabilityDto
    {
        public int ViewVehicleAvailabilityId { get; set; }
        public int BookingId { get; set; }
        public DateOnly AvailabilityDate { get; set; }
    }
}

