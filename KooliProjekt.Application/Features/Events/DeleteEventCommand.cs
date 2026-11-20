using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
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
        private readonly ApplicationDbContext _context;

        public DeleteEventCommandHandler(ApplicationDbContext context) => _context = context;

        public async Task<OperationResult> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _context.Events.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "Event was not found.");
            if (await _context.Registrations.AnyAsync(x => x.EventId == request.Id, cancellationToken) ||
                await _context.EventFiles.AnyAsync(x => x.EventId == request.Id, cancellationToken))
                return result.AddError("Event cannot be deleted while registrations or files refer to it.");

            _context.Events.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

