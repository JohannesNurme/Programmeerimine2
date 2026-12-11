using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Registrations;

public class GetRegistrationQueryHandler : IRequestHandler<GetRegistrationQuery, OperationResult<RegistrationDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetRegistrationQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<RegistrationDto>> Handle(GetRegistrationQuery request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.Registrations.Query.AsNoTracking().Where(r => r.Id == request.Id)
            .Select(r => new RegistrationDto { Id = r.Id, CustomerId = r.CustomerId, CustomerName = r.Customer.FirstName + " " + r.Customer.LastName, EventId = r.EventId, EventName = r.Event.Name, RegisteredAt = r.RegisteredAt, Status = r.Status })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<RegistrationDto>(item);
    }
}
