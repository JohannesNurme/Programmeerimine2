using FluentValidation;

namespace KooliProjekt.Application.Features.SystemUsers;

public class GetSystemUserListQueryValidator : AbstractValidator<GetSystemUserListQuery>
{
    public GetSystemUserListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
