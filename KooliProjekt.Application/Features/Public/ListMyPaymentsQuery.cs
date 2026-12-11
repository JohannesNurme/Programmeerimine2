using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class ListMyPaymentsQuery : IRequest<OperationResult<List<MyPaymentDto>>> { }

public class ListMyPaymentsQueryHandler : IRequestHandler<ListMyPaymentsQuery, OperationResult<List<MyPaymentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserProvider _userProvider;
    public ListMyPaymentsQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
    {
        _unitOfWork = unitOfWork;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<List<MyPaymentDto>>> Handle(ListMyPaymentsQuery request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<List<MyPaymentDto>>().AddError("Sisselogitud kasutajat ei leitud.");

        var rows = await _unitOfWork.Payments.Query
            .Where(p => p.Invoice.Registration.Customer.Email == _unitOfWork.SystemUsers.Query.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault())
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => new MyPaymentDto
            {
                Id = p.Id,
                PaymentDate = p.PaymentDate,
                Amount = p.Amount,
                Status = p.Status,
                PaymentMethod = p.PaymentMethod,
                InvoiceNumber = p.Invoice.InvoiceNumber
            })
            .ToListAsync(cancellationToken);

        return new OperationResult<List<MyPaymentDto>>(rows);
    }
}
