using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Payments
{
    public class DeletePaymentCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }

    public class DeletePaymentCommandHandler : IRequestHandler<DeletePaymentCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeletePaymentCommandHandler(ApplicationDbContext context) => _context = context;

        public async Task<OperationResult> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _context.Payments.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "Payment was not found.");

            _context.Payments.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

