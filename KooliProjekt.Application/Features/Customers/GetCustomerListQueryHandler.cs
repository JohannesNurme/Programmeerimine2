using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers;

public class GetCustomerListQueryHandler : IRequestHandler<GetCustomerListQuery, OperationResult<PagedResult<CustomerDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetCustomerListQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<PagedResult<CustomerDto>>> Handle(GetCustomerListQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Customers.Query.AsNoTracking().OrderBy(c => c.Id).Select(c => new CustomerDto
        {
            Id = c.Id, FirstName = c.FirstName, LastName = c.LastName, Email = c.Email, Phone = c.Phone
        });
        return new OperationResult<PagedResult<CustomerDto>>(
            await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
