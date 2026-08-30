namespace DragonSword.Companion.Core.Calculation;

public enum NativeOracleDecisionV1
{
    Rejected = 0,
    Approved = 1,
}

public sealed record NativeOraclePolicyV1(
    NativeOracleDecisionV1 Decision,
    IReadOnlyList<string> EvidenceReasons,
    string FallbackArchitecture)
{
    public static NativeOraclePolicyV1 Current { get; } = new(
        NativeOracleDecisionV1.Rejected,
        [
            "reflected-calc-functions-are-blueprint-dispatchers-not-native-formulas",
            "observer-hook-abi-is-not-a-proven-callable-api",
            "detached-input-safety-and-determinism-are-unproven",
            "live-ue4ss-account-reflection-traversal-triggered-access-violation",
        ],
        "exact-read-only-capture-plus-pure-csharp-calculation-plus-native-golden-parity");
}
