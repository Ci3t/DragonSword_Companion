namespace DragonSword.Companion.Capture.Processes;

public sealed record GameProcessIdentityV1(
    int ProcessId,
    DateTimeOffset StartedAtUtc,
    string ExecutablePath,
    string ExecutableSha256,
    long MainModuleBaseAddress,
    int MainModuleSize)
{
    public string ProcessStartIdentity =>
        $"{ProcessId}:{StartedAtUtc:O}";
}

public sealed class GameProcessSelectionException : Exception
{
    public GameProcessSelectionException(string message)
        : base(message)
    {
    }
}
