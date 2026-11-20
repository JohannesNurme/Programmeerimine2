using System;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Payments
{
    public class SavePaymentCommandValidator : AbstractValidator<SavePaymentCommand>
    {
        public SavePaymentCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PaymentDate).NotEqual(default(DateTime));
            RuleFor(x => x.Amount).InclusiveBetween(0, 100000000);
            RuleFor(x => x.Status).Must(x => Enum.IsDefined(typeof(PaymentStatus), x));
            RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(50);
            RuleFor(x => x.SystemUserId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.SystemUsers.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("System user was not found.");
            RuleFor(x => x.InvoiceId).GreaterThan(0)
                .MustAsync(async (command, invoiceId, cancellationToken) =>
                    await context.Invoices.AnyAsync(x => x.Id == invoiceId, cancellationToken))
                .WithMessage("Invoice was not found.")
                .MustAsync(async (command, invoiceId, cancellationToken) =>
                    !await context.Payments.AnyAsync(x => x.InvoiceId == invoiceId && x.Id != command.Id, cancellationToken))
                .WithMessage("This invoice already has a payment.");
        }
    }
}

