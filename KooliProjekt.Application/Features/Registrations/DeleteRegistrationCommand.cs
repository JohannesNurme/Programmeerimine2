using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Registrations
{
    public class DeleteRegistrationCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }

    public class DeleteRegistrationCommandHandler : IRequestHandler<DeleteRegistrationCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRegistrationCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(DeleteRegistrationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _unitOfWork.Registrations.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (item == null) return result.AddPropertyError(nameof(request.Id), "Registration was not found.");
            if (await _unitOfWork.Invoices.Query.AnyAsync(x => x.RegistrationId == request.Id, cancellationToken))
                return result.AddError("Registration cannot be deleted while an invoice refers to it.");

            _unitOfWork.Registrations.Remove(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

