using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices;

public class GetInvoiceListQueryHandler : IRequestHandler<GetInvoiceListQuery, OperationResult<PagedResult<InvoiceDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetInvoiceListQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<InvoiceDto>>> Handle(GetInvoiceListQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Invoices.Query.AsNoTracking().OrderByDescending(i => i.IssueDate).Select(i => new InvoiceDto
        {
            Id = i.Id, InvoiceNumber = i.InvoiceNumber, IssueDate = i.IssueDate, DueDate = i.DueDate,
            Amount = i.Amount, Status = i.Status, RegistrationId = i.RegistrationId, SystemUserId = i.SystemUserId
        });
        return new OperationResult<PagedResult<InvoiceDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
