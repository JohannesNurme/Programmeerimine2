using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Events
{
    public class DeleteEventCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }

    public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteEventCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _unitOfWork.Events.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "Event was not found.");
            if (await _unitOfWork.Registrations.Query.AnyAsync(x => x.EventId == request.Id, cancellationToken) ||
                await _unitOfWork.EventFiles.Query.AnyAsync(x => x.EventId == request.Id, cancellationToken))
                return result.AddError("Event cannot be deleted while registrations or files refer to it.");

            _unitOfWork.Events.Remove(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

