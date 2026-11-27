using FluentValidation;

namespace KooliProjekt.Application.Features.Registrations;

public class GetRegistrationListQueryValidator : AbstractValidator<GetRegistrationListQuery>
{
    public GetRegistrationListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
