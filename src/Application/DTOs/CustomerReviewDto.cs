namespace Application.DTOs
{
    public class CustomerReviewDto
    {
        public int CustomerReviewId { get; set; }
        public int CustomerId { get; set; }
        public int BookingId { get; set; }
        public int? Rating { get; set; }
        public string? Comments { get; set; }
        public DateOnly? ReviewDate { get; set; }
    }
}

