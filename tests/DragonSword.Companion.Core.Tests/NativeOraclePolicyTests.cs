using DragonSword.Companion.Core.Calculation;

namespace DragonSword.Companion.Core.Tests;

public sealed class NativeOraclePolicyTests
{
    [Fact]
    public void Native_oracle_is_rejected_until_detached_call_safety_is_proven()
    {
        var policy = NativeOraclePolicyV1.Current;

        Assert.Equal(NativeOracleDecisionV1.Rejected, policy.Decision);
        Assert.Contains(
            "observer-hook-abi-is-not-a-proven-callable-api",
            policy.EvidenceReasons);
        Assert.Contains(
            "live-ue4ss-account-reflection-traversal-triggered-access-violation",
            policy.EvidenceReasons);
        Assert.Contains("pure-csharp-calculation", policy.FallbackArchitecture, StringComparison.Ordinal);
    }
}
