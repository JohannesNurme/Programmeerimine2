using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class SaveSystemUserCommandValidator : AbstractValidator<SaveSystemUserCommand>
    {
        public SaveSystemUserCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254)
                .MustAsync(async (command, email, cancellationToken) =>
                    !await context.SystemUsers.AnyAsync(x => x.Email == email && x.Id != command.Id, cancellationToken))
                .WithMessage("A system user with this email already exists.");
            RuleFor(x => x.Password).MaximumLength(200);
            RuleFor(x => x.Password).NotEmpty().When(x => x.Id == 0);
        }
    }
}

