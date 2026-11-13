using FluentValidation;

namespace KooliProjekt.Application.Features.Events
{
    public class SaveEventCommandValidator : AbstractValidator<SaveEventCommand>
    {
        public SaveEventCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.StartTime).NotEqual(default(System.DateTime));
            RuleFor(x => x.Capacity).InclusiveBetween(1, 1000000);
            RuleFor(x => x.Price).InclusiveBetween(0, 100000000);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.Schedule).MaximumLength(100);
            RuleFor(x => x.Summary).MaximumLength(2000);
        }
    }
}

