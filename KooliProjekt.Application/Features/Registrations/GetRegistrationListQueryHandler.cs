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
        if ((request.RegisteredFrom.HasValue && request.RegisteredTo.HasValue && request.RegisteredFrom > request.RegisteredTo) || (request.EventId.HasValue && request.EventId <= 0) || (request.CustomerId.HasValue && request.CustomerId <= 0)) return new OperationResult<PagedResult<RegistrationDto>>(PagedResult<RegistrationDto>.Empty(request.PageSize));
        var query = _context.Registrations.AsNoTracking().Where(r => !request.Status.HasValue || r.Status == request.Status.Value).Where(r => !request.EventId.HasValue || r.EventId == request.EventId.Value).Where(r => !request.CustomerId.HasValue || r.CustomerId == request.CustomerId.Value).Where(r => !request.RegisteredFrom.HasValue || r.RegisteredAt >= request.RegisteredFrom.Value).Where(r => !request.RegisteredTo.HasValue || r.RegisteredAt <= request.RegisteredTo.Value).OrderByDescending(r => r.RegisteredAt).Select(r => new RegistrationDto
        {
            Id = r.Id, CustomerId = r.CustomerId, CustomerName = r.Customer.FirstName + " " + r.Customer.LastName,
            EventId = r.EventId, EventName = r.Event.Name, RegisteredAt = r.RegisteredAt, Status = r.Status
        });
        return new OperationResult<PagedResult<RegistrationDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
