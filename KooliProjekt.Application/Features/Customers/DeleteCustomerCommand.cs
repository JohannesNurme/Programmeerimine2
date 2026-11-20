using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Customers;

public class DeleteCustomerCommand : IRequest<OperationResult<Unit>>, ITransactional
{
    public int Id { get; set; }
}

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, OperationResult<Unit>>
{
    private readonly ApplicationDbContext _context;
    public DeleteCustomerCommandHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<Unit>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<Unit>().AddError("Id peab olema positiivne.");
        var entity = await _context.Customers.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null) return new OperationResult<Unit>().AddError("Kirjet ei leitud.");
        _context.Customers.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return new OperationResult<Unit>(Unit.Value);
    }
}

