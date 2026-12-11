using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.SystemUsers;

public class GetSystemUserListQueryHandler : IRequestHandler<GetSystemUserListQuery, OperationResult<PagedResult<SystemUserDto>>>
{
    private readonly ApplicationDbContext _context;
    public GetSystemUserListQueryHandler(ApplicationDbContext context) => _context = context;

    public async Task<OperationResult<PagedResult<SystemUserDto>>> Handle(GetSystemUserListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.SystemUsers.AsNoTracking().Where(u => request.Name == null || request.Name == "" || (u.FirstName + " " + u.LastName).Contains(request.Name.Trim()) || u.FirstName.Contains(request.Name.Trim()) || u.LastName.Contains(request.Name.Trim())).Where(u => request.Email == null || request.Email == "" || u.Email.Contains(request.Email.Trim())).Where(u => !request.IsAdmin.HasValue || u.IsAdmin == request.IsAdmin.Value).OrderBy(u => u.Id).Select(u => new SystemUserDto
        {
            Id = u.Id,
            Name = u.FirstName + " " + u.LastName,
            Email = u.Email,
            IsAdmin = u.IsAdmin
        });

        return new OperationResult<PagedResult<SystemUserDto>>(
            await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
