using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Payments
{
    public class SavePaymentCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public int SystemUserId { get; set; }
        public int InvoiceId { get; set; }
    }

    public class SavePaymentCommandHandler : IRequestHandler<SavePaymentCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SavePaymentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(SavePaymentCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = request.Id == 0
                ? new Payment()
                : await _unitOfWork.Payments.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (item == null) return result.AddPropertyError(nameof(request.Id), "Payment was not found.");
            if (request.Id == 0) _unitOfWork.Payments.Add(item);

            item.PaymentDate = request.PaymentDate;
            item.Amount = request.Amount;
            item.Status = request.Status;
            item.PaymentMethod = request.PaymentMethod;
            item.SystemUserId = request.SystemUserId;
            item.InvoiceId = request.InvoiceId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

