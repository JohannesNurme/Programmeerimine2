using System.IO;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class AddFileCommand : IRequest<OperationResult<EventFileDto>>
    {
        public int EventId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public Stream InputStream { get; set; } = Stream.Null;
    }
}