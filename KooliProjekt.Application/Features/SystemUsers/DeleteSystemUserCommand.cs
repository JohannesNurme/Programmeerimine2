using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSystemUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(DeleteSystemUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _unitOfWork.SystemUsers.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "System user was not found.");
            if (await _unitOfWork.Invoices.Query.AnyAsync(x => x.SystemUserId == request.Id, cancellationToken) ||
                await _unitOfWork.Payments.Query.AnyAsync(x => x.SystemUserId == request.Id, cancellationToken))
                return result.AddError("System user cannot be deleted while invoices or payments refer to it.");

            _unitOfWork.SystemUsers.Remove(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

