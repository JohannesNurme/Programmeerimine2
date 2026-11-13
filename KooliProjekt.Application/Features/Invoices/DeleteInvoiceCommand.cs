using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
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
        private readonly ApplicationDbContext _context;

        public DeleteInvoiceCommandHandler(ApplicationDbContext context) => _context = context;

        public async Task<OperationResult> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _context.Invoices.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "Invoice was not found.");
            if (await _context.Payments.AnyAsync(x => x.InvoiceId == request.Id, cancellationToken))
                return result.AddError("Invoice cannot be deleted while a payment refers to it.");

            _context.Invoices.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

