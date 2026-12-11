using System.Collections.Generic;
using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Registrations
{
    public class GetRegistrationListQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Infrastructure.Paging.PagedResult<KooliProjekt.Application.Dto.RegistrationDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public RegistrationStatus? Status { get; set; }
        public int? EventId { get; set; }
        public int? CustomerId { get; set; }
        public System.DateTime? RegisteredFrom { get; set; }
        public System.DateTime? RegisteredTo { get; set; }
    }
}
