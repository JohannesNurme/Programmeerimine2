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

namespace KooliProjekt.Application.Features.Payments;

public class GetPaymentListQueryHandler : IRequestHandler<GetPaymentListQuery, OperationResult<PagedResult<PaymentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetPaymentListQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<PaymentDto>>> Handle(GetPaymentListQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Payments.Query.AsNoTracking().OrderByDescending(p => p.PaymentDate).Select(p => new PaymentDto
        {
            Id = p.Id, PaymentDate = p.PaymentDate, Amount = p.Amount, Status = p.Status,
            PaymentMethod = p.PaymentMethod, InvoiceId = p.InvoiceId, SystemUserId = p.SystemUserId
        });
        return new OperationResult<PagedResult<PaymentDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
