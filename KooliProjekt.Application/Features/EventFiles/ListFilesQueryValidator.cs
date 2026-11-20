using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.EventId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Events.AnyAsync(e => e.Id == id, cancellationToken))
                .WithMessage("The specified event does not exist.");
        }
    }
}