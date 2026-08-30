namespace DragonSword.Companion.Capture.Processes;

internal static class ExactProcessSelection
{
    public static T SelectExactlyOne<T>(IReadOnlyList<T> matches)
    {
        return matches.Count switch
        {
            1 => matches[0],
            0 => throw new GameProcessSelectionException("Dragon Sword is not running."),
            _ => throw new GameProcessSelectionException(
                $"Expected exactly one Dragon Sword process but found {matches.Count}."),
        };
    }
}
