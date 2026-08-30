namespace DragonSword.Companion.Storage;

/// <summary>
/// Marks the local-only storage boundary. Persistence begins in a later phase.
/// </summary>
public static class StorageBoundary
{
    public const bool AllowsNetworkStorage = false;
}
