using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Events;

public class GetEventListQueryHandler : IRequestHandler<GetEventListQuery, OperationResult<PagedResult<EventDto>>>
{
    private readonly ApplicationDbContext _context;
    public GetEventListQueryHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<PagedResult<EventDto>>> Handle(GetEventListQuery request, CancellationToken cancellationToken)
    {
        if ((request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
            (request.PriceFrom.HasValue && request.PriceTo.HasValue && request.PriceFrom > request.PriceTo) ||
            request.MinimumCapacity < 0)
            return new OperationResult<PagedResult<EventDto>>(PagedResult<EventDto>.Empty(request.PageSize));

        var query = _context.Events.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var name = request.Name.Trim();
            query = query.Where(e => e.Name.Contains(name));
        }
        if (request.StartFrom.HasValue) query = query.Where(e => e.StartTime >= request.StartFrom.Value);
        if (request.StartTo.HasValue) query = query.Where(e => e.StartTime <= request.StartTo.Value);
        if (request.PriceFrom.HasValue) query = query.Where(e => e.Price >= request.PriceFrom.Value);
        if (request.PriceTo.HasValue) query = query.Where(e => e.Price <= request.PriceTo.Value);
        if (request.MinimumCapacity.HasValue) query = query.Where(e => e.Capacity >= request.MinimumCapacity.Value);

        var rows = query.OrderBy(e => e.StartTime).Select(e => new EventDto
        {
            Id = e.Id, Name = e.Name, StartTime = e.StartTime, Description = e.Description,
            Capacity = e.Capacity, Price = e.Price, Schedule = e.Schedule, Summary = e.Summary
        });
        return new OperationResult<PagedResult<EventDto>>(await rows.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
