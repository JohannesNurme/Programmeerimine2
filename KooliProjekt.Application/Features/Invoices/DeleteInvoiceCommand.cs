using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoices
{
    public class DeleteInvoiceCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }

    public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteInvoiceCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _unitOfWork.Invoices.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "Invoice was not found.");
            if (await _unitOfWork.Payments.Query.AnyAsync(x => x.InvoiceId == request.Id, cancellationToken))
                return result.AddError("Invoice cannot be deleted while a payment refers to it.");

            _unitOfWork.Invoices.Remove(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

