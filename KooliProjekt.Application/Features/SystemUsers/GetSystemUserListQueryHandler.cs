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

namespace KooliProjekt.Application.Features.SystemUsers;

public class GetSystemUserListQueryHandler : IRequestHandler<GetSystemUserListQuery, OperationResult<PagedResult<SystemUserDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetSystemUserListQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<PagedResult<SystemUserDto>>> Handle(GetSystemUserListQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.SystemUsers.Query.AsNoTracking().OrderBy(u => u.Id).Select(u => new SystemUserDto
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
