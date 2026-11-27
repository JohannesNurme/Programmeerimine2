using FluentValidation;

namespace KooliProjekt.Application.Features.Registrations;

public class GetRegistrationQueryValidator : AbstractValidator<GetRegistrationQuery>
{
    public GetRegistrationQueryValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
