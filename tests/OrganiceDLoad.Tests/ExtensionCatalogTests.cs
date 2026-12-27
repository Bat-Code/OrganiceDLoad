using OrganiceDLoad.Core;

namespace OrganiceDLoad.Tests;

public class ExtensionCatalogTests
{
    private readonly ExtensionCatalog _catalog = ExtensionCatalog.CreateDefault();

    [Theory]
    [InlineData("setup.exe")]
    [InlineData("driver.msi")]
    [InlineData("app.msix")]
    [InlineData("app.msixbundle")]
    [InlineData("store.appx")]
    [InlineData("store.appxbundle")]
    [InlineData("parche.msp")]
    [InlineData("update.msu")]
    public void Installer_extensions_are_classified_as_installers(string fileName)
    {
        Assert.Equal(FileCategory.Installers, _catalog.Classify(fileName));
    }

    [Theory]
    [InlineData("SETUP.EXE")]
    [InlineData("Informe.PDF")]
    public void Classification_ignores_letter_case(string fileName)
    {
        Assert.NotEqual(FileCategory.Unknown, _catalog.Classify(fileName));
    }

    [Theory]
    [InlineData("archivo.xyz")]
    [InlineData("README")]
    public void Unrecognized_files_are_classified_as_unknown(string fileName)
    {
        Assert.Equal(FileCategory.Unknown, _catalog.Classify(fileName));
    }

    [Fact]
    public void Typescript_files_are_dev_not_video()
    {
        Assert.Equal(FileCategory.Dev, _catalog.Classify("app.ts"));
    }
}