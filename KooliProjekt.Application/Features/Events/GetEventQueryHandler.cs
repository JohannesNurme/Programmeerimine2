using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Events;

public class GetEventQueryHandler : IRequestHandler<GetEventQuery, OperationResult<EventDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetEventQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<EventDto>> Handle(GetEventQuery request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.Events.Query.AsNoTracking().Where(e => e.Id == request.Id)
            .Select(e => new EventDto { Id = e.Id, Name = e.Name, StartTime = e.StartTime, Description = e.Description, Capacity = e.Capacity, Price = e.Price, Schedule = e.Schedule, Summary = e.Summary })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<EventDto>(item);
    }
}
