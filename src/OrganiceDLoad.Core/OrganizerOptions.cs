namespace OrganiceDLoad.Core;

public sealed class OrganizerOptions
{
    public IReadOnlyDictionary<FileCategory, string> FolderNames { get; init; } =
        new Dictionary<FileCategory, string>
        {
            [FileCategory.Installers] = "Installers",
            [FileCategory.Documents] = "Documents",
            [FileCategory.Images] = "Images",
            [FileCategory.Videos] = "Videos",
            [FileCategory.Dev] = "Dev",
            [FileCategory.Archives] = "Archives",
            [FileCategory.Unknown] = "Unknown"
        };

    // Descargas a medias: nunca se deben mover.
    public IReadOnlySet<string> IgnoredExtensions { get; init; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".crdownload", ".part", ".tmp", ".download", ".opdownload"
        };
}