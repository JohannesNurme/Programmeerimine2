using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.SystemUsers;

public class GetSystemUserQueryHandler : IRequestHandler<GetSystemUserQuery, OperationResult<SystemUserDto>>
{
    private readonly ApplicationDbContext _context;
    public GetSystemUserQueryHandler(ApplicationDbContext context) => _context = context;
    public async Task<OperationResult<SystemUserDto>> Handle(GetSystemUserQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.SystemUsers.AsNoTracking().Where(u => u.Id == request.Id)
            .Select(u => new SystemUserDto { Id = u.Id, Name = u.FirstName + " " + u.LastName, Email = u.Email, IsAdmin = u.IsAdmin })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<SystemUserDto>(item);
    }
}
