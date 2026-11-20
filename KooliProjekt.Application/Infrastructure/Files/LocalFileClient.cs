using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _filesRoot;

        public LocalFileClient(string filesRoot)
        {
            if (string.IsNullOrWhiteSpace(filesRoot))
            {
                throw new ArgumentException("Files root must be configured.", nameof(filesRoot));
            }

            _filesRoot = Path.GetFullPath(filesRoot);
        }

        public async Task Save(string fileName, string fileStore, Stream inputStream, CancellationToken cancellationToken = default)
        {
            var filePath = GetPath(fileName, fileStore);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await using var fileStream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
            await inputStream.CopyToAsync(fileStream, cancellationToken);
        }

        public Task Delete(string fileName, string fileStore, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var filePath = GetPath(fileName, fileStore);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        public Task<Stream> OpenRead(string fileName, string fileStore, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Stream stream = new FileStream(GetPath(fileName, fileStore), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
            return Task.FromResult(stream);
        }

        private string GetPath(string fileName, string fileStore)
        {
            if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
            {
                throw new ArgumentException("File name must be a base file name.", nameof(fileName));
            }

            if (string.IsNullOrWhiteSpace(fileStore) || Path.IsPathRooted(fileStore))
            {
                throw new ArgumentException("File store must be a relative path.", nameof(fileStore));
            }

            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(_filesRoot)) + Path.DirectorySeparatorChar;
            var path = Path.GetFullPath(Path.Combine(_filesRoot, fileStore, fileName));
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!path.StartsWith(root, comparison))
            {
                throw new ArgumentException("File path must stay inside the configured files root.");
            }

            return path;
        }
    }
}
