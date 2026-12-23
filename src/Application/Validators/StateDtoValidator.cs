namespace Application.Validators
{
    public class StateDtoValidator : AbstractValidator<StateDto>
    {
        public StateDtoValidator()
        {
            RuleFor(x => x.StateCode)
                .NotEmpty().WithMessage("State Code is required.")
                .MaximumLength(2).WithMessage("State Code cannot be longer than 2 characters.");

            RuleFor(x => x.StateName)
                .NotEmpty().WithMessage("State Name is required.")
                .MaximumLength(50).WithMessage("State Name cannot be longer than 50 characters.");
        }
    }
}

