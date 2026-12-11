using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.SystemUsers;

public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<AuthenticateResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtTokenBuilder _tokenBuilder;

    public AuthenticateCommandHandler(IUnitOfWork unitOfWork, JwtTokenBuilder tokenBuilder)
    {
        _unitOfWork = unitOfWork;
        _tokenBuilder = tokenBuilder;
    }

    public async Task<OperationResult<AuthenticateResult>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.SystemUsers.Query.SingleOrDefaultAsync(x => x.Email == request.Email, cancellationToken);
        if (user == null || !PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            return new OperationResult<AuthenticateResult>().AddError("E-post või parool on vale.");

        var (token, expiresAt) = _tokenBuilder.Build(user);
        return new OperationResult<AuthenticateResult>(new AuthenticateResult { Token = token, ExpiresAt = expiresAt });
    }
}
