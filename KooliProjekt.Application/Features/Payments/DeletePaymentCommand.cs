using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Payments;

public class DeletePaymentCommand : IRequest<OperationResult<Unit>>, ITransactional
{
    public int Id { get; set; }
}

public class DeletePaymentCommandHandler : IRequestHandler<DeletePaymentCommand, OperationResult<Unit>>
{
    private readonly ApplicationDbContext _context;
    public DeletePaymentCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<Unit>> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<Unit>().AddError("Id peab olema positiivne.");
        var entity = await _context.Payments.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<Unit>().AddError("Kirjet ei leitud.");
        _context.Payments.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<Unit>(Unit.Value);
    }
}

