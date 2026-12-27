using OrganiceDLoad.Core;

namespace OrganiceDLoad.Tests;

public sealed class PlanExecutorTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "OrganiceDLoadTests", Guid.NewGuid().ToString("N"));

    private readonly PlanBuilder _builder =
        new(ExtensionCatalog.CreateDefault(), new OrganizerOptions());

    private string Downloads => Path.Combine(_root, "Downloads");
    private string Journals => Path.Combine(_root, "Journals");

    public PlanExecutorTests()
    {
        Directory.CreateDirectory(Downloads);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private string CreateFile(string relativePath, string content = "x")
    {
        var path = Path.Combine(Downloads, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    private OrganizationPlan PlanForDownloads() =>
        _builder.Build(Downloads, Directory.GetFiles(Downloads));

    [Fact]
    public void Execute_moves_files_into_their_category_folder()
    {
        var original = CreateFile("setup.exe");
        var executor = new PlanExecutor(Journals);

        var result = executor.Execute(PlanForDownloads());

        Assert.Equal(1, result.MovedCount);
        Assert.False(File.Exists(original));
        Assert.True(File.Exists(Path.Combine(Downloads, "Installers", "setup.exe")));
        Assert.NotNull(result.JournalPath);
    }

    [Fact]
    public void Execute_never_overwrites_an_existing_file()
    {
        CreateFile(Path.Combine("Installers", "setup.exe"), "viejo");
        CreateFile("setup.exe", "nuevo");
        var executor = new PlanExecutor(Journals);

        executor.Execute(_builder.Build(Downloads, [Path.Combine(Downloads, "setup.exe")]));

        Assert.Equal("viejo", File.ReadAllText(Path.Combine(Downloads, "Installers", "setup.exe")));
        Assert.Equal("nuevo", File.ReadAllText(Path.Combine(Downloads, "Installers", "setup (1).exe")));
    }

    [Fact]
    public void Undo_restores_files_to_their_original_location()
    {
        var original = CreateFile("setup.exe");
        var executor = new PlanExecutor(Journals);
        var result = executor.Execute(PlanForDownloads());

        var undo = executor.Undo(result.JournalPath!);

        Assert.Equal(1, undo.RestoredCount);
        Assert.Empty(undo.Failed);
        Assert.True(File.Exists(original));
    }

    [Fact]
    public void Undo_reports_a_failure_when_the_file_is_no_longer_there()
    {
        CreateFile("setup.exe");
        var executor = new PlanExecutor(Journals);
        var result = executor.Execute(PlanForDownloads());
        File.Delete(Path.Combine(Downloads, "Installers", "setup.exe"));

        var undo = executor.Undo(result.JournalPath!);

        Assert.Equal(0, undo.RestoredCount);
        Assert.Single(undo.Failed);
    }
}