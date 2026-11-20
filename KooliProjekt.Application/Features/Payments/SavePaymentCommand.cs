using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Payments;

public class SavePaymentCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public int SystemUserId { get; set; }
    public int InvoiceId { get; set; }
}

public class SavePaymentCommandHandler : IRequestHandler<SavePaymentCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _context;
    public SavePaymentCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<int>> Handle(SavePaymentCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Id == 0 ? new Payment() : await _context.Payments.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<int>().AddError("Kirjet ei leitud.");
        if (request.Id == 0) _context.Payments.Add(entity);
        entity.PaymentDate = request.PaymentDate;
        entity.Amount = request.Amount;
        entity.Status = request.Status;
        entity.PaymentMethod = request.PaymentMethod;
        entity.SystemUserId = request.SystemUserId;
        entity.InvoiceId = request.InvoiceId;
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(entity.Id);
    }
}

public class SavePaymentCommandValidator : AbstractValidator<SavePaymentCommand>
{
    public SavePaymentCommandValidator()
    {
        RuleFor(x => x.PaymentDate).NotEmpty();
        RuleFor(x => x.Amount).InclusiveBetween(0, 100000000);
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SystemUserId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
    }
}

