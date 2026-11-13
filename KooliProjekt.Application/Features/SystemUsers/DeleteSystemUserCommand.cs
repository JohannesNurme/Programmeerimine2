using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class DeleteSystemUserCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }

    public class DeleteSystemUserCommandHandler : IRequestHandler<DeleteSystemUserCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeleteSystemUserCommandHandler(ApplicationDbContext context) => _context = context;

        public async Task<OperationResult> Handle(DeleteSystemUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _context.SystemUsers.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "System user was not found.");
            if (await _context.Invoices.AnyAsync(x => x.SystemUserId == request.Id, cancellationToken) ||
                await _context.Payments.AnyAsync(x => x.SystemUserId == request.Id, cancellationToken))
                return result.AddError("System user cannot be deleted while invoices or payments refer to it.");

            _context.SystemUsers.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

