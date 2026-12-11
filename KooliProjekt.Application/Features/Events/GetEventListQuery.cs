using System.Collections.Generic;
using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Events
{
    public class GetEventListQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Infrastructure.Paging.PagedResult<KooliProjekt.Application.Dto.EventDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Name { get; set; }
        public System.DateTime? StartFrom { get; set; }
        public System.DateTime? StartTo { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
        public int? MinimumCapacity { get; set; }
    }
}
