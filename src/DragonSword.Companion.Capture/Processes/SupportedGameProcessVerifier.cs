using DragonSword.Companion.Core.Versions;

namespace DragonSword.Companion.Capture.Processes;

public static class SupportedGameProcessVerifier
{
    public static SupportedGameBuildV1 EnsureSupported(GameProcessIdentityV1 identity)
    {
        ArgumentNullException.ThrowIfNull(identity);

        var build = SupportedGameBuildManifest.Load().Builds.SingleOrDefault(
            candidate => string.Equals(
                candidate.ExecutableSha256,
                identity.ExecutableSha256,
                StringComparison.Ordinal));

        return build ?? throw new UnsupportedGameBuildException(identity.ExecutableSha256);
    }
}

public sealed class UnsupportedGameBuildException : Exception
{
    public UnsupportedGameBuildException(string executableSha256)
        : base($"Unsupported Dragon Sword executable SHA-256: {executableSha256}")
    {
        ExecutableSha256 = executableSha256;
    }

    public string ExecutableSha256 { get; }
}
