using OrganiceDLoad.Core;

namespace OrganiceDLoad.Tests;

public class PlanBuilderTests
{
    private const string Root = @"C:\Descargas";

    private readonly PlanBuilder _builder =
        new(ExtensionCatalog.CreateDefault(), new OrganizerOptions());

    private static string P(params string[] parts) =>
        Path.Combine(new[] { Root }.Concat(parts).ToArray());

    [Fact]
    public void Installer_goes_to_Installers_folder()
    {
        var plan = _builder.Build(Root, [P("setup.exe")], _ => false);

        var move = Assert.Single(plan.Moves);
        Assert.Equal(P("Installers", "setup.exe"), move.Destination);
        Assert.Equal(FileCategory.Installers, move.Category);
    }

    [Fact]
    public void Unrecognized_files_go_to_Unknown_and_are_listed()
    {
        var plan = _builder.Build(Root, [P("raro.xyz")], _ => false);

        var unknown = Assert.Single(plan.UnknownMoves);
        Assert.Equal(P("Unknown", "raro.xyz"), unknown.Destination);
    }

    [Fact]
    public void Partial_downloads_are_skipped()
    {
        var plan = _builder.Build(Root, [P("video.mp4.crdownload")], _ => false);

        Assert.Empty(plan.Moves);
        Assert.Single(plan.Skipped);
    }

    [Fact]
    public void Existing_destination_gets_a_numbered_suffix()
    {
        var taken = P("Installers", "setup.exe");

        var plan = _builder.Build(Root, [P("setup.exe")], path => path == taken);

        var move = Assert.Single(plan.Moves);
        Assert.Equal(P("Installers", "setup (1).exe"), move.Destination);
    }

    [Fact]
    public void Two_files_with_the_same_name_in_one_plan_do_not_collide()
    {
        var plan = _builder.Build(
            Root, [P("a", "setup.exe"), P("b", "setup.exe")], _ => false);

        Assert.Equal(2, plan.Moves.Select(m => m.Destination).Distinct().Count());
    }
}