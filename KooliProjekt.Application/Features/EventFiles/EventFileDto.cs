using System;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class EventFileDto
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
}