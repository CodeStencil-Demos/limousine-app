namespace Application.Validators
{
    public class PaymentMethodDtoValidator : AbstractValidator<PaymentMethodDto>
    {
        public PaymentMethodDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name cannot be longer than 50 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(255).WithMessage("Description cannot be longer than 255 characters.");
        }
    }
}

