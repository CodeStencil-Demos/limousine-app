namespace Application.Validators
{
    public class ServicingDtoValidator : AbstractValidator<ServicingDto>
    {
        public ServicingDtoValidator()
        {
            RuleFor(x => x.LimousineId)
                .NotEmpty().WithMessage("Limousine is required.");
        }
    }
}

