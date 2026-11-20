using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EventFiles;

public class SaveEventFileCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public int EventId { get; set; }
}

public class SaveEventFileCommandHandler : IRequestHandler<SaveEventFileCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    public SaveEventFileCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<int>> Handle(SaveEventFileCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Id == 0 ? new EventFile() : await _context.EventFiles.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<int>().AddError("Kirjet ei leitud.");
        if (request.Id == 0) _context.EventFiles.Add(entity);
        entity.FileName = request.FileName;
        entity.FilePath = request.FilePath;
        entity.UploadedAt = request.UploadedAt;
        entity.EventId = request.EventId;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(entity.Id);
    }
}

public class SaveEventFileCommandValidator : AbstractValidator<SaveEventFileCommand>
{
    public SaveEventFileCommandValidator()
    {
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FilePath).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.UploadedAt).NotEmpty();
        RuleFor(x => x.EventId).GreaterThan(0);
    }
}

