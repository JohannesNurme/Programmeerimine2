using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles;

public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
{
    public ListFilesQueryValidator(ApplicationDbContext context)
    {
        RuleFor(x => x.EventId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
            await context.Events.AnyAsync(e => e.Id == id, cancellationToken))
            .WithMessage("Määratud üritust ei leitud.");
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
