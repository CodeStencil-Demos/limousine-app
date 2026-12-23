namespace Application.DTOs
{
    public class AccountDto
    {
        public int AccountId { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}

