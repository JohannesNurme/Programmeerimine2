using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Invoices;

public class SaveInvoiceCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public int SystemUserId { get; set; }
    public int RegistrationId { get; set; }
}

public class SaveInvoiceCommandHandler : IRequestHandler<SaveInvoiceCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    public SaveInvoiceCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<int>> Handle(SaveInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Id == 0 ? new Invoice() : await _context.Invoices.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<int>().AddError("Kirjet ei leitud.");
        if (request.Id == 0) _context.Invoices.Add(entity);
        entity.InvoiceNumber = request.InvoiceNumber;
        entity.IssueDate = request.IssueDate;
        entity.DueDate = request.DueDate;
        entity.Amount = request.Amount;
        entity.Status = request.Status;
        entity.SystemUserId = request.SystemUserId;
        entity.RegistrationId = request.RegistrationId;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(entity.Id);
    }
}

public class SaveInvoiceCommandValidator : AbstractValidator<SaveInvoiceCommand>
{
    public SaveInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IssueDate).NotEmpty();
        RuleFor(x => x.DueDate).NotEmpty().GreaterThanOrEqualTo(x => x.IssueDate);
        RuleFor(x => x.Amount).InclusiveBetween(0, 100000000);
        RuleFor(x => x.SystemUserId).GreaterThan(0);
        RuleFor(x => x.RegistrationId).GreaterThan(0);
    }
}

