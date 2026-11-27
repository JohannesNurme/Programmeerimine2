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

public class ListMyInvoicesQuery : IRequest<OperationResult<List<MyInvoiceDto>>> { }

public class ListMyInvoicesQueryHandler : IRequestHandler<ListMyInvoicesQuery, OperationResult<List<MyInvoiceDto>>>
{
    private readonly ApplicationDbContext _context;
    private readonly IUserProvider _userProvider;
    public ListMyInvoicesQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
    {
        _context = context;
        _userProvider = userProvider;
    }

    public async Task<OperationResult<List<MyInvoiceDto>>> Handle(ListMyInvoicesQuery request, CancellationToken cancellationToken)
    {
        if (_userProvider.UserId is not int userId)
            return new OperationResult<List<MyInvoiceDto>>().AddError("Sisselogitud kasutajat ei leitud.");

        var rows = await _context.Invoices
            .Where(i => i.Registration.Customer.Email == _context.SystemUsers.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault())
            .OrderByDescending(i => i.IssueDate)
            .Select(i => new MyInvoiceDto
            {
                Id = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                IssueDate = i.IssueDate,
                DueDate = i.DueDate,
                Amount = i.Amount,
                Status = i.Status,
                EventName = i.Registration.Event.Name
            })
            .ToListAsync(cancellationToken);

        return new OperationResult<List<MyInvoiceDto>>(rows);
    }
}
