using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class DeleteFileCommand : IRequest<OperationResult>
    {
        public int EventId { get; set; }
        public int FileId { get; set; }
    }
}