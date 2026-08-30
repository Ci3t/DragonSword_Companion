using System.Text.RegularExpressions;
using DragonSword.Companion.Core.Versions;

namespace DragonSword.Companion.Core.Tests;

public sealed partial class SupportedGameBuildManifestTests
{
    [Fact]
    public void Manifest_centralizes_exactly_one_supported_executable()
    {
        var manifest = SupportedGameBuildManifest.Load();

        Assert.Equal(SupportedGameBuildManifestV1.FormatName, manifest.Format);
        Assert.Equal(SupportedGameBuildManifestV1.CurrentFormatVersion, manifest.FormatVersion);
        var build = Assert.Single(manifest.Builds);
        Assert.Matches("^[0-9a-f]{64}$", build.ExecutableSha256);
        Assert.Equal("capture-evidence-only", build.EvidenceState);
    }

    [Fact]
    public void Executable_hash_literal_exists_only_in_the_version_manifest()
    {
        var root = RepositoryPath.FindRoot();
        var sourceRoot = Path.Combine(root, "src");
        var matches = Directory.EnumerateFiles(sourceRoot, "*", SearchOption.AllDirectories)
            .Where(path => !RepositoryPath.IsBuildOutput(path))
            .Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ||
                           path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            .SelectMany(path => Sha256Regex().Matches(File.ReadAllText(path)).Select(_ => path))
            .ToList();

        var match = Assert.Single(matches);
        Assert.EndsWith(
            Path.Combine("Versions", "supported-game-builds.v1.json"),
            match,
            StringComparison.OrdinalIgnoreCase);
    }

    [GeneratedRegex("(?<![0-9a-f])[0-9a-f]{64}(?![0-9a-f])", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Regex();
}
