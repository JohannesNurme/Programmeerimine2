using System.Collections.Generic;
using MediatR;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Invoices
{
    public class GetInvoiceListQuery : IRequest<KooliProjekt.Application.Infrastructure.Results.OperationResult<KooliProjekt.Application.Infrastructure.Paging.PagedResult<KooliProjekt.Application.Dto.InvoiceDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? InvoiceNumber { get; set; }
        public InvoiceStatus? Status { get; set; }
        public bool? IsPaid { get; set; }
        public decimal? AmountFrom { get; set; }
        public decimal? AmountTo { get; set; }
        public System.DateTime? IssueDateFrom { get; set; }
        public System.DateTime? IssueDateTo { get; set; }
        public int? SystemUserId { get; set; }
    }
}
