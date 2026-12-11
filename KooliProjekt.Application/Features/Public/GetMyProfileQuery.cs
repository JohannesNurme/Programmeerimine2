using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetMyProfileQuery : IRequest<OperationResult<MyProfileDto>> { }

public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<MyProfileDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserProvider _userProvider;
    public GetMyProfileQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
    {
        _unitOfWork = unitOfWork;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<MyProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<MyProfileDto>().AddError("Sisselogitud kasutajat ei leitud.");

        var profile = await _unitOfWork.SystemUsers.Query
            .Where(u => u.Id == userId)
            .Join(_unitOfWork.Customers.Query, u => u.Email, c => c.Email, (u, c) => new MyProfileDto
            {
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new OperationResult<MyProfileDto>(profile);
    }
}
