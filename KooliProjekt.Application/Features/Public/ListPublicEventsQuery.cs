using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class ListPublicEventsQuery : IRequest<OperationResult<List<PublicEventDto>>> { }

public class ListPublicEventsQueryHandler : IRequestHandler<ListPublicEventsQuery, OperationResult<List<PublicEventDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListPublicEventsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<List<PublicEventDto>>> Handle(ListPublicEventsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.Now;
        var events = await _unitOfWork.Events.Query
            .Where(e => e.StartTime > now && e.Capacity > e.Registrations.Count(r => r.Status != RegistrationStatus.Cancelled))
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
