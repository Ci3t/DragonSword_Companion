using System.Reflection;
using System.Text.Json;
using DragonSword.Companion.Core.Serialization;

namespace DragonSword.Companion.Core.Versions;

public sealed record SupportedGameBuildManifestV1(
    string Format,
    int FormatVersion,
    IReadOnlyList<SupportedGameBuildV1> Builds)
{
    public const string FormatName = "dragon-sword-supported-builds";
    public const int CurrentFormatVersion = 1;
}

public sealed record SupportedGameBuildV1(
    string BuildId,
    string ExecutableSha256,
    string EvidenceState);

public static class SupportedGameBuildManifest
{
    private const string ResourceName =
        "DragonSword.Companion.Core.Versions.supported-game-builds.v1.json";

    public static SupportedGameBuildManifestV1 Load()
    {
        using var stream = typeof(SupportedGameBuildManifest).Assembly
            .GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded manifest '{ResourceName}' was not found.");

        var manifest = JsonSerializer.Deserialize<SupportedGameBuildManifestV1>(stream, CompanionJson.StrictOptions)
            ?? throw new InvalidOperationException("Supported game build manifest was empty.");

        if (manifest.Format != SupportedGameBuildManifestV1.FormatName ||
            manifest.FormatVersion != SupportedGameBuildManifestV1.CurrentFormatVersion)
        {
            throw new InvalidOperationException("Unsupported game build manifest format.");
        }

        return manifest;
    }
}
