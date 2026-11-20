using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(ApplicationDbContext context, IFileClient fileClient)
        {
            _context = context;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var file = await _context.EventFiles.FirstOrDefaultAsync(
                f => f.Id == request.FileId && f.EventId == request.EventId, cancellationToken);
            if (file == null)
            {
                return result.AddPropertyError(nameof(request.FileId), "The specified file does not exist for this event.");
            }

            await _fileClient.Delete(file.FilePath, FileStore.ForEventPhotos(file.EventId), cancellationToken);
            _context.EventFiles.Remove(file);
            await _context.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}