using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class ListMyRegistrationsQuery : IRequest<OperationResult<List<MyRegistrationDto>>> { }

public class ListMyRegistrationsQueryHandler : IRequestHandler<ListMyRegistrationsQuery, OperationResult<List<MyRegistrationDto>>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public ListMyRegistrationsQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<List<MyRegistrationDto>>> Handle(ListMyRegistrationsQuery request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<List<MyRegistrationDto>>().AddError("Sisselogitud kasutajat ei leitud.");

        var rows = await _context.Registrations
            .Where(r => r.Customer.Email == _context.SystemUsers.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault())
            .OrderByDescending(r => r.RegisteredAt)
            .Select(r => new MyRegistrationDto
            {
                Id = r.Id,
                EventId = r.EventId,
                EventName = r.Event.Name,
                EventStartTime = r.Event.StartTime,
                RegisteredAt = r.RegisteredAt,
                Status = r.Status
            })
            .ToListAsync(cancellationToken);

        return new OperationResult<List<MyRegistrationDto>>(rows);
    }
}
