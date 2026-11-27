using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Registrations;

public class GetRegistrationQueryHandler : IRequestHandler<GetRegistrationQuery, OperationResult<RegistrationDto>>
{
    private readonly ApplicationDbContext _context;
    public GetRegistrationQueryHandler(ApplicationDbContext context) => _context = context;
    public async Task<OperationResult<RegistrationDto>> Handle(GetRegistrationQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.Registrations.AsNoTracking().Where(r => r.Id == request.Id)
            .Select(r => new RegistrationDto { Id = r.Id, CustomerId = r.CustomerId, CustomerName = r.Customer.FirstName + " " + r.Customer.LastName, EventId = r.EventId, EventName = r.Event.Name, RegisteredAt = r.RegisteredAt, Status = r.Status })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<RegistrationDto>(item);
    }
}
