using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Events;

public class SaveEventCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public decimal Price { get; set; }
    public string? Schedule { get; set; }
    public string? Summary { get; set; }
}

public class SaveEventCommandHandler : IRequestHandler<SaveEventCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    public SaveEventCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<int>> Handle(SaveEventCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Id == 0 ? new Event() : await _context.Events.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<int>().AddError("Kirjet ei leitud.");
        if (request.Id == 0) _context.Events.Add(entity);
        entity.Name = request.Name;
        entity.StartTime = request.StartTime;
        entity.Description = request.Description;
        entity.Capacity = request.Capacity;
        entity.Price = request.Price;
        entity.Schedule = request.Schedule;
        entity.Summary = request.Summary;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(entity.Id);
    }
}

public class SaveEventCommandValidator : AbstractValidator<SaveEventCommand>
{
    public SaveEventCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.StartTime).NotEmpty();
        RuleFor(x => x.Capacity).InclusiveBetween(1, 1000000);
        RuleFor(x => x.Price).InclusiveBetween(0, 100000000);
    }
}

