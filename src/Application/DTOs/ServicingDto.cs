namespace Application.DTOs
{
    public class ServicingDto
    {
        public int ServicingId { get; set; }
        public int LimousineId { get; set; }
        public int? MaintenanceTypeId { get; set; }
        public DateOnly Date { get; set; }
    }
}

