using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Events
{
    public class DeleteEventCommandValidator : AbstractValidator<DeleteEventCommand>
    {
        public DeleteEventCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Id).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Events.AnyAsync(x => x.Id == id, cancellationToken))
                .WithMessage("Event was not found.");
        }
    }
}

