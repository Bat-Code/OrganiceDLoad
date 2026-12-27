namespace OrganiceDLoad.Core;

public sealed record OrganizationPlan(
    IReadOnlyList<PlannedMove> Moves,
    IReadOnlyList<string> Skipped)
{
    public IEnumerable<PlannedMove> UnknownMoves =>
        Moves.Where(m => m.Category == FileCategory.Unknown);
}