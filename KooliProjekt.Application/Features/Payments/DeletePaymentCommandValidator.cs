using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Payments
{
    public class DeletePaymentCommandValidator : AbstractValidator<DeletePaymentCommand>
    {
        public DeletePaymentCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Payments.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Payment was not found.");
        }
    }
}

