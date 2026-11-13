using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class DeleteSystemUserCommandValidator : AbstractValidator<DeleteSystemUserCommand>
    {
        public DeleteSystemUserCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.SystemUsers.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("System user was not found.");
        }
    }
}

