namespace Application.DTOs
{
    public class ContractDto
    {
        public int ContractId { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}

