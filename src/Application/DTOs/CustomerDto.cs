namespace Application.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public int? StateId { get; set; }
        public string? ZipCode { get; set; }
        public string? Phone { get; set; }
        public string? Description { get; set; }
        public string? OtherDetails { get; set; }
    }
}

