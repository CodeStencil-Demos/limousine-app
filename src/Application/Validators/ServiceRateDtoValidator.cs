namespace Application.Validators
{
    public class ServiceRateDtoValidator : AbstractValidator<ServiceRateDto>
    {
        public ServiceRateDtoValidator()
        {
            RuleFor(x => x.ServiceType)
                .NotEmpty().WithMessage("Service Type is required.")
                .MaximumLength(100).WithMessage("Service Type cannot be longer than 100 characters.");
        }
    }
}

