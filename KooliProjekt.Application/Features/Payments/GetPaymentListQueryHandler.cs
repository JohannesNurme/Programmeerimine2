using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Payments;

public class GetPaymentListQueryHandler : IRequestHandler<GetPaymentListQuery, OperationResult<PagedResult<PaymentDto>>>
{
    private readonly ApplicationDbContext _context;
    public GetPaymentListQueryHandler(ApplicationDbContext context) => _context = context;
    public async Task<OperationResult<PagedResult<PaymentDto>>> Handle(GetPaymentListQuery request, CancellationToken cancellationToken)
    {
        if ((request.AmountFrom.HasValue && request.AmountTo.HasValue && request.AmountFrom > request.AmountTo) || (request.PaymentDateFrom.HasValue && request.PaymentDateTo.HasValue && request.PaymentDateFrom > request.PaymentDateTo) || (request.SystemUserId.HasValue && request.SystemUserId <= 0) || (request.InvoiceId.HasValue && request.InvoiceId <= 0)) return new OperationResult<PagedResult<PaymentDto>>(PagedResult<PaymentDto>.Empty(request.PageSize));
        var query = _context.Payments.AsNoTracking().Where(p => !request.Status.HasValue || p.Status == request.Status.Value).Where(p => request.PaymentMethod == null || request.PaymentMethod == "" || p.PaymentMethod.Contains(request.PaymentMethod.Trim())).Where(p => !request.AmountFrom.HasValue || p.Amount >= request.AmountFrom.Value).Where(p => !request.AmountTo.HasValue || p.Amount <= request.AmountTo.Value).Where(p => !request.PaymentDateFrom.HasValue || p.PaymentDate >= request.PaymentDateFrom.Value).Where(p => !request.PaymentDateTo.HasValue || p.PaymentDate <= request.PaymentDateTo.Value).Where(p => !request.SystemUserId.HasValue || p.SystemUserId == request.SystemUserId.Value).Where(p => !request.InvoiceId.HasValue || p.InvoiceId == request.InvoiceId.Value).OrderByDescending(p => p.PaymentDate).Select(p => new PaymentDto
        {
            Id = p.Id, PaymentDate = p.PaymentDate, Amount = p.Amount, Status = p.Status,
            PaymentMethod = p.PaymentMethod, InvoiceId = p.InvoiceId, SystemUserId = p.SystemUserId
        });
        return new OperationResult<PagedResult<PaymentDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
