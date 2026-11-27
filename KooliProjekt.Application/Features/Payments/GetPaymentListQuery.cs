using System.Collections.Generic;
using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Payments
{
    public class GetPaymentListQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Infrastructure.Paging.PagedResult<KooliProjekt.Application.Dto.PaymentDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
