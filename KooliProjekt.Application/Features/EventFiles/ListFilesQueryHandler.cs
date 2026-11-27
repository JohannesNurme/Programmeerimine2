using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles;

public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<PagedResult<EventFileDto>>>
{
    private readonly ApplicationDbContext _context;
    public ListFilesQueryHandler(ApplicationDbContext context) => _context = context;
    public async Task<OperationResult<PagedResult<EventFileDto>>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.EventFiles.AsNoTracking().Where(f => f.EventId == request.EventId)
            .OrderBy(f => f.UploadedAt)
            .Select(f => new EventFileDto { Id = f.Id, EventId = f.EventId, FileName = f.FileName, UploadedAt = f.UploadedAt });
        return new OperationResult<PagedResult<EventFileDto>>(await query.ToPagedResultAsync(request.Page, request.PageSize, cancellationToken));
    }
}
