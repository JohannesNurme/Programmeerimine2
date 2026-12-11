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
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(IUnitOfWork unitOfWork, IFileClient fileClient)
        {
            _unitOfWork = unitOfWork;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var file = await _unitOfWork.EventFiles.Query.FirstOrDefaultAsync(
                f => f.Id == request.FileId && f.EventId == request.EventId, cancellationToken);
            if (file == null)
            {
                return result.AddPropertyError(nameof(request.FileId), "The specified file does not exist for this event.");
            }

            await _fileClient.Delete(file.FilePath, FileStore.ForEventPhotos(file.EventId), cancellationToken);
            _unitOfWork.EventFiles.Remove(file);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}