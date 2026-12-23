namespace Application.Validators
{
    public class TransactionRecordDtoValidator : AbstractValidator<TransactionRecordDto>
    {
        public TransactionRecordDtoValidator()
        {
            RuleFor(x => x.AccountId)
                .NotEmpty().WithMessage("Account is required.");

            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Name cannot be longer than 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(255).WithMessage("Description cannot be longer than 255 characters.");

            RuleFor(x => x.OtherDetails)
                .MaximumLength(255).WithMessage("Other Details cannot be longer than 255 characters.");
        }
    }
}

