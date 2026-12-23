namespace Application.Validators
{
    public class CustomerReviewDtoValidator : AbstractValidator<CustomerReviewDto>
    {
        public CustomerReviewDtoValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("Customer is required.");

            RuleFor(x => x.BookingId)
                .NotEmpty().WithMessage("Booking is required.");

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");

            RuleFor(x => x.Comments)
                .MaximumLength(500).WithMessage("Comments cannot be longer than 500 characters.");
        }
    }
}

