using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers
{
    public class SaveCustomerCommandValidator : AbstractValidator<SaveCustomerCommand>
    {
        public SaveCustomerCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254)
                .MustAsync(async (command, email, cancellationToken) =>
                    !await context.Customers.AnyAsync(x => x.Email == email && x.Id != command.Id, cancellationToken))
                .WithMessage("A customer with this email already exists.");
            RuleFor(x => x.Phone).MaximumLength(30);
        }
    }
}

