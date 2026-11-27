using FluentValidation;

namespace KooliProjekt.Application.Features.Events;

public class GetEventQueryValidator : AbstractValidator<GetEventQuery>
{
    public GetEventQueryValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
