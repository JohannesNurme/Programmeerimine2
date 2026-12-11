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

namespace KooliProjekt.Application.Features.Events;

public class GetEventListQueryHandler : IRequestHandler<GetEventListQuery, OperationResult<PagedResult<EventDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetEventListQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<EventDto>>> Handle(GetEventListQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Events.Query.AsNoTracking().OrderBy(e => e.StartTime).Select(e => new EventDto
        {
            Id = e.Id, Name = e.Name, StartTime = e.StartTime, Description = e.Description,
            Capacity = e.Capacity, Price = e.Price, Schedule = e.Schedule, Summary = e.Summary
        });
        return new OperationResult<PagedResult<EventDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
