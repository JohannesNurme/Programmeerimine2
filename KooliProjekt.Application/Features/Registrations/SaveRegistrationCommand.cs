using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Registrations
{
    public class SaveRegistrationCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public DateTime RegisteredAt { get; set; }
        public RegistrationStatus Status { get; set; }
        public int EventId { get; set; }
        public int CustomerId { get; set; }
    }

    public class SaveRegistrationCommandHandler : IRequestHandler<SaveRegistrationCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public SaveRegistrationCommandHandler(ApplicationDbContext context) => _context = context;

        public async Task<OperationResult> Handle(SaveRegistrationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = request.Id == 0
                ? new Registration()
                : await _context.Registrations.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (item == null) return result.AddPropertyError(nameof(request.Id), "Registration was not found.");
            if (request.Id == 0) _context.Registrations.Add(item);

            item.RegisteredAt = request.RegisteredAt;
            item.Status = request.Status;
            item.EventId = request.EventId;
            item.CustomerId = request.CustomerId;
            await _context.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

