using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Registrations;

public class SaveRegistrationCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public DateTime RegisteredAt { get; set; }
    public RegistrationStatus Status { get; set; }
    public int EventId { get; set; }
    public int CustomerId { get; set; }
}

public class SaveRegistrationCommandHandler : IRequestHandler<SaveRegistrationCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    public SaveRegistrationCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<int>> Handle(SaveRegistrationCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Id == 0 ? new Registration() : await _context.Registrations.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<int>().AddError("Kirjet ei leitud.");
        if (request.Id == 0) _context.Registrations.Add(entity);
        entity.RegisteredAt = request.RegisteredAt;
        entity.Status = request.Status;
        entity.EventId = request.EventId;
        entity.CustomerId = request.CustomerId;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(entity.Id);
    }
}

public class SaveRegistrationCommandValidator : AbstractValidator<SaveRegistrationCommand>
{
    public SaveRegistrationCommandValidator()
    {
        RuleFor(x => x.RegisteredAt).NotEmpty();
        RuleFor(x => x.EventId).GreaterThan(0);
        RuleFor(x => x.CustomerId).GreaterThan(0);
    }
}

