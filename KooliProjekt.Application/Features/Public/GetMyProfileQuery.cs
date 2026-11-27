using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class GetMyProfileQuery : IRequest<OperationResult<MyProfileDto>> { }

public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<MyProfileDto>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public GetMyProfileQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<MyProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<MyProfileDto>().AddError("Sisselogitud kasutajat ei leitud.");

        var profile = await _context.SystemUsers
            .Where(u => u.Id == userId)
            .Join(_context.Customers, u => u.Email, c => c.Email, (u, c) => new MyProfileDto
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
