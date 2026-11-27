using FluentValidation;

namespace KooliProjekt.Application.Features.Invoices;

public class GetInvoiceListQueryValidator : AbstractValidator<GetInvoiceListQuery>
{
    public GetInvoiceListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
