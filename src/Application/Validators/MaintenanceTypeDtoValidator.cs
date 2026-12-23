namespace Application.Validators
{
    public class MaintenanceTypeDtoValidator : AbstractValidator<MaintenanceTypeDto>
    {
        public MaintenanceTypeDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot be longer than 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(255).WithMessage("Description cannot be longer than 255 characters.");
        }
    }
}

