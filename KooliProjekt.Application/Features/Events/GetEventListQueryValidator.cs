using FluentValidation;

namespace KooliProjekt.Application.Features.Events;

public class GetEventListQueryValidator : AbstractValidator<GetEventListQuery>
{
    public GetEventListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
