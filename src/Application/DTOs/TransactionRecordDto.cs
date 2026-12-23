namespace Application.DTOs
{
    public class TransactionRecordDto
    {
        public int TransactionRecordId { get; set; }
        public int AccountId { get; set; }
        public int? PaymentMethodId { get; set; }
        public string? Name { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string? OtherDetails { get; set; }
    }
}

