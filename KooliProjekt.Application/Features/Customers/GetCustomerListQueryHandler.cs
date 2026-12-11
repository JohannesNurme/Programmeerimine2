using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Customers;

public class GetCustomerListQueryHandler : IRequestHandler<GetCustomerListQuery, OperationResult<PagedResult<CustomerDto>>>
{
    private readonly ApplicationDbContext _context;
    public GetCustomerListQueryHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<PagedResult<CustomerDto>>> Handle(GetCustomerListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Customers.AsNoTracking().Where(c => request.Name == null || request.Name == "" || c.FirstName.Contains(request.Name.Trim()) || c.LastName.Contains(request.Name.Trim())).Where(c => request.Email == null || request.Email == "" || c.Email.Contains(request.Email.Trim())).Where(c => request.Phone == null || request.Phone == "" || (c.Phone != null && c.Phone.Contains(request.Phone.Trim()))).OrderBy(c => c.Id).Select(c => new CustomerDto
        {
            Id = c.Id, FirstName = c.FirstName, LastName = c.LastName, Email = c.Email, Phone = c.Phone
        });
        return new OperationResult<PagedResult<CustomerDto>>(
            await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
