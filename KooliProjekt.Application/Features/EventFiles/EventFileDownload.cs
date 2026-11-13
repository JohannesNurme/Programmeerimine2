using System.IO;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class EventFileDownload
    {
        public Stream Content { get; set; } = Stream.Null;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "application/octet-stream";
    }
}