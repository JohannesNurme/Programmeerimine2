using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Registrations
{
    public class DeleteRegistrationCommandValidator : AbstractValidator<DeleteRegistrationCommand>
    {
        public DeleteRegistrationCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Registrations.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Registration was not found.");
        }
    }
}

