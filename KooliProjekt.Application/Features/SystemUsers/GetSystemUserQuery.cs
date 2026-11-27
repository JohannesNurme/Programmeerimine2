using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.SystemUsers
{
    public class GetSystemUserQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Dto.SystemUserDto>>
    {
        public int Id { get; set; }
    }
}
