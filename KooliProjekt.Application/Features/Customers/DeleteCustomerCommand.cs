using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Customers
{
    public class DeleteCustomerCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }

    public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCustomerCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var customer = await _unitOfWork.Customers.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (customer == null) return result.AddPropertyError(nameof(request.Id), "Customer was not found.");
            if (await _unitOfWork.Registrations.Query.AnyAsync(x => x.CustomerId == request.Id, cancellationToken))
                return result.AddError("Customer cannot be deleted while registrations refer to it.");

            _unitOfWork.Customers.Remove(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

