using System.Text.Json;

namespace OrganiceDLoad.Core;

public sealed class PlanExecutor
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _journalFolder;

    public PlanExecutor(string journalFolder)
    {
        _journalFolder = journalFolder;
    }

    public ExecutionResult Execute(OrganizationPlan plan)
    {
        var done = new List<JournalEntry>();
        var failed = new List<FailedMove>();
        string? journalPath = null;

        try
        {
            foreach (var move in plan.Moves)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(move.Destination)!);
                    File.Move(move.Source, move.Destination); // sin sobrescribir
                    done.Add(new JournalEntry(move.Source, move.Destination));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    failed.Add(new FailedMove(move.Source, ex.Message));
                }
            }
        }
        finally
        {
            if (done.Count > 0)
                journalPath = SaveJournal(done);
        }

        return new ExecutionResult(done.Count, failed, journalPath);
    }

    public UndoResult Undo(string journalPath)
    {
        var journal = JsonSerializer.Deserialize<Journal>(File.ReadAllText(journalPath))!;
        var restored = 0;
        var failed = new List<FailedMove>();

        foreach (var entry in journal.Entries.Reverse())
        {
            try
            {
                if (!File.Exists(entry.Destination))
                {
                    failed.Add(new FailedMove(entry.Destination, "El archivo ya no está en su lugar."));
                    continue;
                }

                if (File.Exists(entry.Source))
                {
                    failed.Add(new FailedMove(entry.Source, "Ya existe un archivo en la ubicación original."));
                    continue;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(entry.Source)!);
                File.Move(entry.Destination, entry.Source);
                restored++;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failed.Add(new FailedMove(entry.Destination, ex.Message));
            }
        }

        if (failed.Count == 0)
            File.Delete(journalPath);

        return new UndoResult(restored, failed);
    }

    public string? FindLatestJournal() =>
        Directory.Exists(_journalFolder)
            ? Directory.GetFiles(_journalFolder, "*.json").OrderBy(f => f).LastOrDefault()
            : null;

    private string SaveJournal(List<JournalEntry> entries)
    {
        Directory.CreateDirectory(_journalFolder);
        var path = Path.Combine(_journalFolder, $"{DateTime.UtcNow:yyyyMMdd-HHmmssfff}.json");
        var journal = new Journal(DateTime.UtcNow, entries);
        File.WriteAllText(path, JsonSerializer.Serialize(journal, JsonOptions));
        return path;
    }
}