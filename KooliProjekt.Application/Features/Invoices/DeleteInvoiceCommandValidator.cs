using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices
{
    public class DeleteInvoiceCommandValidator : AbstractValidator<DeleteInvoiceCommand>
    {
        public DeleteInvoiceCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Invoices.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Invoice was not found.");
        }
    }
}

