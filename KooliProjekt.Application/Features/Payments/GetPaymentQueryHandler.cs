using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Payments;

public class GetPaymentQueryHandler : IRequestHandler<GetPaymentQuery, OperationResult<PaymentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetPaymentQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PaymentDto>> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.Payments.Query.AsNoTracking().Where(p => p.Id == request.Id)
            .Select(p => new PaymentDto { Id = p.Id, PaymentDate = p.PaymentDate, Amount = p.Amount, Status = p.Status, PaymentMethod = p.PaymentMethod, InvoiceId = p.InvoiceId, SystemUserId = p.SystemUserId })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<PaymentDto>(item);
    }
}
