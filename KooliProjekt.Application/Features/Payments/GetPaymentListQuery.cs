using System.Collections.Generic;
using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Payments
{
    public class GetPaymentListQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Infrastructure.Paging.PagedResult<KooliProjekt.Application.Dto.PaymentDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public PaymentStatus? Status { get; set; }
        public string? PaymentMethod { get; set; }
        public decimal? AmountFrom { get; set; }
        public decimal? AmountTo { get; set; }
        public System.DateTime? PaymentDateFrom { get; set; }
        public System.DateTime? PaymentDateTo { get; set; }
        public int? SystemUserId { get; set; }
        public int? InvoiceId { get; set; }
    }
}
