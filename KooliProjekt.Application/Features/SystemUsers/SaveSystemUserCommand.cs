using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class SaveSystemUserCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
    }

    public class SaveSystemUserCommandHandler : IRequestHandler<SaveSystemUserCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveSystemUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(SaveSystemUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = request.Id == 0
                ? new SystemUser()
                : await _unitOfWork.SystemUsers.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (item == null) return result.AddPropertyError(nameof(request.Id), "System user was not found.");
            if (request.Id == 0) _unitOfWork.SystemUsers.Add(item);

            item.FirstName = request.FirstName;
            item.LastName = request.LastName;
            item.Email = request.Email;
            item.IsAdmin = request.IsAdmin;
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                item.PasswordHash = KooliProjekt.Application.Security.PasswordHelper.HashPassword(request.Password);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

