namespace Application.Validators
{
    public class CustomerDtoValidator : AbstractValidator<CustomerDto>
    {
        public CustomerDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot be longer than 100 characters.");

            RuleFor(x => x.AddressLine1)
                .MaximumLength(150).WithMessage("Address Line 1 cannot be longer than 150 characters.");

            RuleFor(x => x.AddressLine2)
                .MaximumLength(150).WithMessage("Address Line 2 cannot be longer than 150 characters.");

            RuleFor(x => x.City)
                .MaximumLength(50).WithMessage("City cannot be longer than 50 characters.");

            RuleFor(x => x.ZipCode)
                .MaximumLength(10).WithMessage("Zip Code cannot be longer than 10 characters.");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Phone cannot be longer than 20 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(255).WithMessage("Description cannot be longer than 255 characters.");

            RuleFor(x => x.OtherDetails)
                .MaximumLength(255).WithMessage("Other Details cannot be longer than 255 characters.");
        }
    }
}

