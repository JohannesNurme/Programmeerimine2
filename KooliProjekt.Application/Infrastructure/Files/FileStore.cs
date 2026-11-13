using System.IO;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public static class FileStore
    {
        public const string EventPhotos = "event-photos";

        public static string ForEventPhotos(int eventId)
        {
            return Path.Combine(EventPhotos, eventId.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}