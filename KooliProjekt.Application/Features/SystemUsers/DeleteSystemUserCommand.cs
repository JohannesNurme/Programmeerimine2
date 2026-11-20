using MediatR;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class DeleteSystemUserCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }
}