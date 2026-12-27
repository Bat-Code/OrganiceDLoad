namespace OrganiceDLoad.Core;

public sealed record JournalEntry(string Source, string Destination);

public sealed record Journal(DateTime TimestampUtc, IReadOnlyList<JournalEntry> Entries);

public sealed record FailedMove(string Path, string Reason);

public sealed record ExecutionResult(
    int MovedCount,
    IReadOnlyList<FailedMove> Failed,
    string? JournalPath);

public sealed record UndoResult(
    int RestoredCount,
    IReadOnlyList<FailedMove> Failed);