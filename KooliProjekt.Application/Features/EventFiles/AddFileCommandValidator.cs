using System.IO;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        private const long MaxFileSize = 10 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public AddFileCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.EventId).GreaterThan(0).MustAsync(async (id, cancellationToken) =>
                await context.Events.AnyAsync(e => e.Id == id, cancellationToken))
                .WithMessage("The specified event does not exist.");
            RuleFor(x => x.FileName).NotEmpty().MaximumLength(255)
                .Must(name => !string.IsNullOrWhiteSpace(name) && Path.GetFileName(name) == name && !name.Contains('/') && !name.Contains('\\'))
                .WithMessage("File name must not contain a path.")
                .Must(name => !string.IsNullOrWhiteSpace(name) && AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                .WithMessage("Only JPG, PNG, GIF and WEBP images are allowed.");
            RuleFor(x => x.FileSize).GreaterThan(0).LessThanOrEqualTo(MaxFileSize);
            RuleFor(x => x.InputStream).NotNull().Must(stream => stream != Stream.Null && stream.CanRead)
                .WithMessage("A readable file stream is required.");
        }
    }
}
