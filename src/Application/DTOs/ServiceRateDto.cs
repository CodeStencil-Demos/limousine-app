namespace Application.DTOs
{
    public class ServiceRateDto
    {
        public int ServiceRateId { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public decimal HourlyRate { get; set; }
    }
}

