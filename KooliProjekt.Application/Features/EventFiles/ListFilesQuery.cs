using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EventFiles;

public class ListFilesQuery : IRequest<OperationResult<PagedResult<EventFileDto>>>
{
    public int EventId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? FileName { get; set; }
    public System.DateTime? UploadedFrom { get; set; }
    public System.DateTime? UploadedTo { get; set; }
}
