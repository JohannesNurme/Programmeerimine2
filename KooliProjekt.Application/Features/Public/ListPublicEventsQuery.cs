using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class ListPublicEventsQuery : IRequest<OperationResult<List<PublicEventDto>>>
{
    public string? Name { get; set; }
    public DateTime? StartFrom { get; set; }
    public DateTime? StartTo { get; set; }
    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }
}

public class ListPublicEventsQueryHandler : IRequestHandler<ListPublicEventsQuery, OperationResult<List<PublicEventDto>>>
{
    private readonly ApplicationDbContext _context;
    public ListPublicEventsQueryHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<List<PublicEventDto>>> Handle(ListPublicEventsQuery request, CancellationToken cancellationToken)
    {
        if ((request.StartFrom.HasValue && request.StartTo.HasValue && request.StartFrom > request.StartTo) ||
            (request.PriceFrom.HasValue && request.PriceTo.HasValue && request.PriceFrom > request.PriceTo))
            return new OperationResult<List<PublicEventDto>>(new List<PublicEventDto>());

        var now = DateTime.Now;
        var events = await _context.Events
            .Where(e => e.StartTime > now && e.Capacity > e.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled))
            .Where(e => request.Name == null || request.Name == "" || e.Name.Contains(request.Name.Trim()))
            .Where(e => !request.StartFrom.HasValue || e.StartTime >= request.StartFrom.Value)
            .Where(e => !request.StartTo.HasValue || e.StartTime <= request.StartTo.Value)
            .Where(e => !request.PriceFrom.HasValue || e.Price >= request.PriceFrom.Value)
            .Where(e => !request.PriceTo.HasValue || e.Price <= request.PriceTo.Value)
            .OrderBy(e => e.StartTime)
            .Select(e => new PublicEventDto
            {
                Id = e.Id,
                Name = e.Name,
                StartTime = e.StartTime,
                Description = e.Description,
                Summary = e.Summary,
                Price = e.Price,
                Capacity = e.Capacity,
                RegisteredCount = e.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled)
            })
            .ToListAsync(cancellationToken);

        return new OperationResult<List<PublicEventDto>>(events);
    }
}
