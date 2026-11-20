using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class SaveSystemUserCommandHandler : IRequestHandler<SaveSystemUserCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveSystemUserCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveSystemUserCommand request, CancellationToken cancellationToken)
        {
            SystemUser? systemUser;

            if (request.Id == 0)
            {
                systemUser = new SystemUser();
                _context.SystemUsers.Add(systemUser);
            }
            else
            {
                systemUser = await _context.SystemUsers.FindAsync(new object[] { request.Id }, cancellationToken);
                if (systemUser == null)
                {
                    return new OperationResult<int>();
                }
            }

            systemUser.FirstName = request.FirstName;
            systemUser.LastName = request.LastName;
            systemUser.Email = request.Email;
            systemUser.IsAdmin = request.IsAdmin;
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                systemUser.PasswordHash = KooliProjekt.Application.Security.PasswordHelper.HashPassword(request.Password);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int> { Value = systemUser.Id };
        }
    }
}
