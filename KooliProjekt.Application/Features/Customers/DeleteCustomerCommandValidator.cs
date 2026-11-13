using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers
{
    public class DeleteCustomerCommandValidator : AbstractValidator<DeleteCustomerCommand>
    {
        public DeleteCustomerCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Customers.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Customer was not found.");
        }
    }
}

