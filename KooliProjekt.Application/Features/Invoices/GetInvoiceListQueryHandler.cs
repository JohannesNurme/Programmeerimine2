using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices;

public class GetInvoiceListQueryHandler : IRequestHandler<GetInvoiceListQuery, OperationResult<PagedResult<InvoiceDto>>>
{
    private readonly ApplicationDbContext _context;
    public GetInvoiceListQueryHandler(ApplicationDbContext context) => _context = context;
    public async Task<OperationResult<PagedResult<InvoiceDto>>> Handle(GetInvoiceListQuery request, CancellationToken cancellationToken)
    {
        if ((request.AmountFrom.HasValue && request.AmountTo.HasValue && request.AmountFrom > request.AmountTo) || (request.IssueDateFrom.HasValue && request.IssueDateTo.HasValue && request.IssueDateFrom > request.IssueDateTo) || (request.SystemUserId.HasValue && request.SystemUserId <= 0)) return new OperationResult<PagedResult<InvoiceDto>>(PagedResult<InvoiceDto>.Empty(request.PageSize));
        var query = _context.Invoices.AsNoTracking().Where(i => request.InvoiceNumber == null || request.InvoiceNumber == "" || i.InvoiceNumber.Contains(request.InvoiceNumber.Trim())).Where(i => !request.Status.HasValue || i.Status == request.Status.Value).Where(i => !request.IsPaid.HasValue || (i.Status == InvoiceStatus.Paid) == request.IsPaid.Value).Where(i => !request.AmountFrom.HasValue || i.Amount >= request.AmountFrom.Value).Where(i => !request.AmountTo.HasValue || i.Amount <= request.AmountTo.Value).Where(i => !request.IssueDateFrom.HasValue || i.IssueDate >= request.IssueDateFrom.Value).Where(i => !request.IssueDateTo.HasValue || i.IssueDate <= request.IssueDateTo.Value).Where(i => !request.SystemUserId.HasValue || i.SystemUserId == request.SystemUserId.Value).OrderByDescending(i => i.IssueDate).Select(i => new InvoiceDto
        {
            Id = i.Id, InvoiceNumber = i.InvoiceNumber, IssueDate = i.IssueDate, DueDate = i.DueDate,
            Amount = i.Amount, Status = i.Status, RegistrationId = i.RegistrationId, SystemUserId = i.SystemUserId
        });
        return new OperationResult<PagedResult<InvoiceDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
