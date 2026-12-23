namespace Application.Validators
{
    public class BookingDtoValidator : AbstractValidator<BookingDto>
    {
        public BookingDtoValidator()
        {
            RuleFor(x => x.LimousineId)
                .NotEmpty().WithMessage("Limousine is required.");

            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("Customer is required.");

            RuleFor(x => x.DriverId)
                .NotEmpty().WithMessage("Driver is required.");

            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Name cannot be longer than 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(255).WithMessage("Description cannot be longer than 255 characters.");
        }
    }
}

