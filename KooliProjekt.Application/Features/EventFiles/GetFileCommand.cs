using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class GetFileCommand : IRequest<OperationResult<EventFileDownload>>
    {
        public int EventId { get; set; }
        public int FileId { get; set; }
    }
}