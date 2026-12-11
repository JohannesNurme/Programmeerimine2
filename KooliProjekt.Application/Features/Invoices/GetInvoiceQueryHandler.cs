using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices;

public class GetInvoiceQueryHandler : IRequestHandler<GetInvoiceQuery, OperationResult<InvoiceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetInvoiceQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<InvoiceDto>> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.Invoices.Query.AsNoTracking().Where(i => i.Id == request.Id)
            .Select(i => new InvoiceDto { Id = i.Id, InvoiceNumber = i.InvoiceNumber, IssueDate = i.IssueDate, DueDate = i.DueDate, Amount = i.Amount, Status = i.Status, RegistrationId = i.RegistrationId, SystemUserId = i.SystemUserId })
            .FirstOrDefaultAsync(cancellationToken);
        return new OperationResult<InvoiceDto>(item);
    }
}
