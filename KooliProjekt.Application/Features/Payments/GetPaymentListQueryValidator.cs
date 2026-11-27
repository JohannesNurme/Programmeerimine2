using FluentValidation;

namespace KooliProjekt.Application.Features.Payments;

public class GetPaymentListQueryValidator : AbstractValidator<GetPaymentListQuery>
{
    public GetPaymentListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
