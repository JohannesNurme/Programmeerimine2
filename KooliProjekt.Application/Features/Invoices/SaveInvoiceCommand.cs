using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices
{
    public class SaveInvoiceCommand : IRequest<OperationResult>, ITransactional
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

    public class SaveInvoiceCommandHandler : IRequestHandler<SaveInvoiceCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveInvoiceCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(SaveInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = request.Id == 0
                ? new Invoice()
                : await _unitOfWork.Invoices.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (item == null) return result.AddPropertyError(nameof(request.Id), "Invoice was not found.");
            if (request.Id == 0) _unitOfWork.Invoices.Add(item);

            item.InvoiceNumber = request.InvoiceNumber;
            item.IssueDate = request.IssueDate;
            item.DueDate = request.DueDate;
            item.Amount = request.Amount;
            item.Status = request.Status;
            item.SystemUserId = request.SystemUserId;
            item.RegistrationId = request.RegistrationId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

