using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class DeleteSystemUserCommandHandler : IRequestHandler<DeleteSystemUserCommand, OperationResult<Unit>>
    {
        private readonly ApplicationDbContext _context;

        public DeleteSystemUserCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteSystemUserCommand request, CancellationToken cancellationToken)
        {
            var systemUser = await _context.SystemUsers.FindAsync(new object[] { request.Id }, cancellationToken);
            if (systemUser != null)
            {
                _context.SystemUsers.Remove(systemUser);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return new OperationResult<Unit> { Value = Unit.Value };
        }
    }
}