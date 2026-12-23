namespace Application.Validators
{
    public class LimousineDtoValidator : AbstractValidator<LimousineDto>
    {
        public LimousineDtoValidator()
        {
            RuleFor(x => x.Make)
                .NotEmpty().WithMessage("Make is required.")
                .MaximumLength(50).WithMessage("Make cannot be longer than 50 characters.");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required.")
                .MaximumLength(50).WithMessage("Model cannot be longer than 50 characters.");

            RuleFor(x => x.Color)
                .MaximumLength(30).WithMessage("Color cannot be longer than 30 characters.");

            RuleFor(x => x.LicensePlate)
                .NotEmpty().WithMessage("License Plate is required.")
                .MaximumLength(20).WithMessage("License Plate cannot be longer than 20 characters.");

            RuleFor(x => x.Amenities)
                .MaximumLength(255).WithMessage("Amenities cannot be longer than 255 characters.");

            RuleFor(x => x.InsuranceDetails)
                .MaximumLength(255).WithMessage("Insurance Details cannot be longer than 255 characters.");

            RuleFor(x => x.DriverName)
                .MaximumLength(100).WithMessage("Driver Name cannot be longer than 100 characters.");

            RuleFor(x => x.DriverContact)
                .MaximumLength(50).WithMessage("Driver Contact cannot be longer than 50 characters.");

            RuleFor(x => x.MaintenanceStatus)
                .MaximumLength(50).WithMessage("Maintenance Status cannot be longer than 50 characters.");
        }
    }
}

