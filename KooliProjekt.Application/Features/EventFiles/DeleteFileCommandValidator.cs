using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
    {
        public DeleteFileCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.EventId).GreaterThan(0);
            RuleFor(x => x.FileId).GreaterThan(0).MustAsync(async (command, fileId, cancellationToken) =>
                await context.EventFiles.AnyAsync(f => f.Id == fileId && f.EventId == command.EventId, cancellationToken))
                .WithMessage("The specified file does not exist for this event.");
        }
    }
}