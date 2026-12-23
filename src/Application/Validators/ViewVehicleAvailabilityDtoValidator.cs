namespace Application.Validators
{
    public class ViewVehicleAvailabilityDtoValidator : AbstractValidator<ViewVehicleAvailabilityDto>
    {
        public ViewVehicleAvailabilityDtoValidator()
        {
            RuleFor(x => x.BookingId)
                .NotEmpty().WithMessage("Booking is required.");
        }
    }
}

