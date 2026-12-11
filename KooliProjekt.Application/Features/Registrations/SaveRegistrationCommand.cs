using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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
        private readonly IUnitOfWork _unitOfWork;

        public SaveRegistrationCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(SaveRegistrationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = request.Id == 0
                ? new Registration()
                : await _unitOfWork.Registrations.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (item == null) return result.AddPropertyError(nameof(request.Id), "Registration was not found.");
            if (request.Id == 0) _unitOfWork.Registrations.Add(item);

            item.RegisteredAt = request.RegisteredAt;
            item.Status = request.Status;
            item.EventId = request.EventId;
            item.CustomerId = request.CustomerId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

