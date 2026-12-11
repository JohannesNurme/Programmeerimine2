using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public;

public class ListMyPaymentsQuery : IRequest<OperationResult<List<MyPaymentDto>>>
{
    public PaymentStatus? Status { get; set; }
    public string? PaymentMethod { get; set; }
    public decimal? AmountFrom { get; set; }
    public decimal? AmountTo { get; set; }
    public System.DateTime? PaymentDateFrom { get; set; }
    public System.DateTime? PaymentDateTo { get; set; }
}

public class ListMyPaymentsQueryHandler : IRequestHandler<ListMyPaymentsQuery, OperationResult<List<MyPaymentDto>>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public ListMyPaymentsQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<List<MyPaymentDto>>> Handle(ListMyPaymentsQuery request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<List<MyPaymentDto>>().AddError("Sisselogitud kasutajat ei leitud.");

        if ((request.AmountFrom.HasValue && request.AmountTo.HasValue && request.AmountFrom > request.AmountTo) ||
            (request.PaymentDateFrom.HasValue && request.PaymentDateTo.HasValue && request.PaymentDateFrom > request.PaymentDateTo))
            return new OperationResult<List<MyPaymentDto>>(new List<MyPaymentDto>());

        var rows = await _context.Payments
            .Where(p => p.Invoice.Registration.Customer.Email == _context.SystemUsers.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault())
            .Where(p => !request.Status.HasValue || p.Status == request.Status.Value)
            .Where(p => request.PaymentMethod == null || request.PaymentMethod == "" || p.PaymentMethod.Contains(request.PaymentMethod.Trim()))
            .Where(p => !request.AmountFrom.HasValue || p.Amount >= request.AmountFrom.Value)
            .Where(p => !request.AmountTo.HasValue || p.Amount <= request.AmountTo.Value)
            .Where(p => !request.PaymentDateFrom.HasValue || p.PaymentDate >= request.PaymentDateFrom.Value)
            .Where(p => !request.PaymentDateTo.HasValue || p.PaymentDate <= request.PaymentDateTo.Value)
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
