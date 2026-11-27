using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Registrations
{
    public class GetRegistrationQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Dto.RegistrationDto>>
    {
        public int Id { get; set; }
    }
}
