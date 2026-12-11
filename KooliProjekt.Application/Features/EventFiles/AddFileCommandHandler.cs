using System;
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
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult<EventFileDto>>
    {
        private const long MaxFileSize = 10 * 1024 * 1024;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileClient _fileClient;

        public AddFileCommandHandler(IUnitOfWork unitOfWork, IFileClient fileClient)
        {
            _unitOfWork = unitOfWork;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<EventFileDto>> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<EventFileDto>();
            if (!await _unitOfWork.Events.Query.AnyAsync(e => e.Id == request.EventId, cancellationToken))
            {
                return result.AddPropertyError(nameof(request.EventId), "The specified event does not exist.");
            }

            var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
            var storedName = Guid.NewGuid().ToString("N") + extension;
            var file = new EventFile
            {
                EventId = request.EventId,
                FileName = Path.GetFileName(request.FileName),
                FilePath = storedName,
                UploadedAt = DateTime.UtcNow
            };

            await _fileClient.Save(storedName, FileStore.ForEventPhotos(request.EventId), request.InputStream, cancellationToken);
            try
            {
                _unitOfWork.EventFiles.Add(file);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await _fileClient.Delete(storedName, FileStore.ForEventPhotos(request.EventId), cancellationToken);
                throw;
            }

            result.Value = new EventFileDto
            {
                Id = file.Id,
                EventId = file.EventId,
                FileName = file.FileName,
                UploadedAt = file.UploadedAt
            };
            return result;
        }
    }
}