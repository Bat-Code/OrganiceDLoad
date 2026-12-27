namespace OrganiceDLoad.Core;

public sealed class ExtensionCatalog
{
    private readonly Dictionary<string, FileCategory> _map =
        new(StringComparer.OrdinalIgnoreCase);

    public ExtensionCatalog Add(FileCategory category, params string[] extensions)
    {
        foreach (var extension in extensions)
            _map[extension] = category;
        return this;
    }

    public FileCategory Classify(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        return _map.TryGetValue(extension, out var category)
            ? category
            : FileCategory.Unknown;
    }

    public static ExtensionCatalog CreateDefault() => new ExtensionCatalog()
        .Add(FileCategory.Installers,
            ".exe", ".msi", ".msix", ".msixbundle",
            ".appx", ".appxbundle", ".msp", ".msu")
        .Add(FileCategory.Documents,
            ".pdf", ".docx", ".pptx", ".pbix", ".xlsx", ".txt", ".md",
            ".csv", ".doc", ".xls", ".ppt", ".odt", ".rtf")
        .Add(FileCategory.Images,
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tif",
            ".tiff", ".svg", ".heic", ".heif", ".avif", ".ico")
        .Add(FileCategory.Videos,
            ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".flv", ".webm",
            ".m4v", ".mpg", ".mpeg", ".3gp")
        .Add(FileCategory.Dev,
            ".py", ".html", ".css", ".js", ".ts", ".java", ".cs", ".cpp",
            ".c", ".h", ".json", ".xml", ".sql", ".sh", ".bat", ".ps1",
            ".php", ".go", ".rs", ".kt", ".yml", ".yaml")
        .Add(FileCategory.Archives, ".zip", ".rar", ".7z", ".tar", ".gz");
}