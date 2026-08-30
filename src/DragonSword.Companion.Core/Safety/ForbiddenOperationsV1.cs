namespace DragonSword.Companion.Core.Safety;

public static class ForbiddenOperationsV1
{
    public static IReadOnlySet<string> All { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "change-character-or-inventory",
        "write-save-data",
        "network-upload",
        "remote-thread-execution",
        "call-unknown-game-build",
        "accept-invalid-ownership-links",
    };
}
