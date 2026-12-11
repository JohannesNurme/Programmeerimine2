using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetPublicEventQuery : IRequest<OperationResult<PublicEventDto>>
{
    public int Id { get; set; }
}

public class GetPublicEventQueryHandler : IRequestHandler<GetPublicEventQuery, OperationResult<PublicEventDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetPublicEventQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<PublicEventDto>> Handle(GetPublicEventQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.Now;
        var item = await _unitOfWork.Events.Query
            .Where(e => e.Id == request.Id && e.StartTime > now)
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
            .FirstOrDefaultAsync(cancellationToken);

        return new OperationResult<PublicEventDto>(item);
    }
}
