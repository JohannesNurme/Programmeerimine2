using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers;

public class GetCustomerQueryHandler : IRequestHandler<GetCustomerQuery, OperationResult<CustomerDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetCustomerQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<CustomerDto>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.Customers.Query.AsNoTracking().Where(c => c.Id == request.Id)
            .Select(c => new CustomerDto { Id = c.Id, FirstName = c.FirstName, LastName = c.LastName, Email = c.Email, Phone = c.Phone })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<CustomerDto>(item);
    }
}
