using FluentValidation;

namespace KooliProjekt.Application.Features.SystemUsers;

public class GetSystemUserQueryValidator : AbstractValidator<GetSystemUserQuery>
{
    public GetSystemUserQueryValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
