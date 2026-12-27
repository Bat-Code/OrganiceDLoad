namespace OrganiceDLoad.Core;

public sealed class PlanBuilder
{
    private readonly ExtensionCatalog _catalog;
    private readonly OrganizerOptions _options;

    public PlanBuilder(ExtensionCatalog catalog, OrganizerOptions options)
    {
        _catalog = catalog;
        _options = options;
    }

    public OrganizationPlan Build(
        string rootFolder,
        IEnumerable<string> filePaths,
        Func<string, bool>? exists = null)
    {
        exists ??= File.Exists;
        var moves = new List<PlannedMove>();
        var skipped = new List<string>();
        var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var path in filePaths)
        {
            var fileName = Path.GetFileName(path);

            if (_options.IgnoredExtensions.Contains(Path.GetExtension(fileName)))
            {
                skipped.Add(path);
                continue;
            }

            var category = _catalog.Classify(fileName);
            var folder = Path.Combine(rootFolder, _options.FolderNames[category]);
            var destination = ResolveConflict(Path.Combine(folder, fileName), exists, reserved);

            reserved.Add(destination);
            moves.Add(new PlannedMove(path, destination, category));
        }

        return new OrganizationPlan(moves, skipped);
    }

    // Nunca se sobrescribe: si el destino ya existe, se numera "archivo (1).ext".
    private static string ResolveConflict(
        string destination, Func<string, bool> exists, HashSet<string> reserved)
    {
        if (!exists(destination) && !reserved.Contains(destination))
            return destination;

        var folder = Path.GetDirectoryName(destination)!;
        var name = Path.GetFileNameWithoutExtension(destination);
        var extension = Path.GetExtension(destination);

        for (var i = 1; ; i++)
        {
            var candidate = Path.Combine(folder, $"{name} ({i}){extension}");
            if (!exists(candidate) && !reserved.Contains(candidate))
                return candidate;
        }
    }
}