namespace Application.DTOs
{
    public class PaymentMethodDto
    {
        public int PaymentMethodId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}

