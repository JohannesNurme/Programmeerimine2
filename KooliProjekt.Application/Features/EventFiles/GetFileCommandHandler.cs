using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class GetFileCommandHandler : IRequestHandler<GetFileCommand, OperationResult<EventFileDownload>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileClient _fileClient;

        public GetFileCommandHandler(IUnitOfWork unitOfWork, IFileClient fileClient)
        {
            _unitOfWork = unitOfWork;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<EventFileDownload>> Handle(GetFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<EventFileDownload>();
            var file = await _unitOfWork.EventFiles.Query.AsNoTracking().FirstOrDefaultAsync(
                f => f.Id == request.FileId && f.EventId == request.EventId, cancellationToken);
            if (file == null)
            {
                return result.AddPropertyError(nameof(request.FileId), "The specified file does not exist for this event.");
            }

            result.Value = new EventFileDownload
            {
                Content = await _fileClient.OpenRead(file.FilePath, FileStore.ForEventPhotos(file.EventId), cancellationToken),
                FileName = file.FileName,
                ContentType = GetContentType(file.FileName)
            };
            return result;
        }

        private static string GetContentType(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }
    }
}