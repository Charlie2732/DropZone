namespace DropZone.Core.Tests.Presentation;

/// <summary>
/// Regression: GitHub Pages lets browsers cache files, so a stylesheet or script with the same address in
/// every build can be paired with newer code (an unstyled title screen after the 004 deploy). Every one the
/// page loads must get an address that changes between builds.
/// </summary>
public class AssetCacheTests
{
    private static string Read(params string[] parts) => File.ReadAllText(RepoPaths.Combine(parts));

    [Fact]
    public void The_deploy_adds_the_commit_to_every_stylesheet_link_and_checks_it()
    {
        var workflow = Read(".github", "workflows", "pages.yml");

        Assert.Contains("""sed -i -E 's|(<link rel="stylesheet" href="[^"?]+)"|\1?v=${{ github.sha }}"|' index.html""", workflow);
        Assert.Contains("unversioned stylesheet", workflow);
        Assert.True(
            workflow.IndexOf("?v=${{ github.sha }}", StringComparison.Ordinal) < workflow.IndexOf("cp index.html 404.html", StringComparison.Ordinal),
            "404.html must be copied after the links are versioned");
    }

    [Fact]
    public void The_build_fingerprints_the_scripts()
    {
        Assert.Contains(
            "<StaticWebAssetFingerprintPattern Include=\"Js\" Pattern=\"*.js\"",
            Read("src", "DropZone.Web", "DropZone.Web.csproj"));
    }
}
