using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Registrations;

public class GetRegistrationListQueryHandler : IRequestHandler<GetRegistrationListQuery, OperationResult<PagedResult<RegistrationDto>>>
{
    private readonly ApplicationDbContext _context;
    public GetRegistrationListQueryHandler(ApplicationDbContext context) => _context = context;
    public async Task<OperationResult<PagedResult<RegistrationDto>>> Handle(GetRegistrationListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Registrations.AsNoTracking().OrderByDescending(r => r.RegisteredAt).Select(r => new RegistrationDto
        {
            Id = r.Id, CustomerId = r.CustomerId, CustomerName = r.Customer.FirstName + " " + r.Customer.LastName,
            EventId = r.EventId, EventName = r.Event.Name, RegisteredAt = r.RegisteredAt, Status = r.Status
        });
        return new OperationResult<PagedResult<RegistrationDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
