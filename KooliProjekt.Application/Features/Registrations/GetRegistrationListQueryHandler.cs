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

namespace KooliProjekt.Application.Features.Registrations;

public class GetRegistrationListQueryHandler : IRequestHandler<GetRegistrationListQuery, OperationResult<PagedResult<RegistrationDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetRegistrationListQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<RegistrationDto>>> Handle(GetRegistrationListQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Registrations.Query.AsNoTracking().OrderByDescending(r => r.RegisteredAt).Select(r => new RegistrationDto
        {
            Id = r.Id, CustomerId = r.CustomerId, CustomerName = r.Customer.FirstName + " " + r.Customer.LastName,
            EventId = r.EventId, EventName = r.Event.Name, RegisteredAt = r.RegisteredAt, Status = r.Status
        });
        return new OperationResult<PagedResult<RegistrationDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
