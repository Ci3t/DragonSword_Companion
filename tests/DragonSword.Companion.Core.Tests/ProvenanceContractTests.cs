using DragonSword.Companion.Core.Provenance;

namespace DragonSword.Companion.Core.Tests;

public sealed class ProvenanceContractTests
{
    [Fact]
    public void Unresolved_value_preserves_reason_without_fallback_value()
    {
        var value = TestData.Unresolved<int>("Game field was not observed.");

        Assert.False(value.IsResolved);
        Assert.Equal(default, value.Value);
        Assert.Equal(ProvenanceConfidenceV1.Unresolved, value.Provenance.Confidence);
        Assert.Equal("Game field was not observed.", value.Provenance.UnresolvedReason);
    }

    [Fact]
    public void Resolved_value_rejects_unresolved_provenance()
    {
        var provenance = TestData.Unresolved<int>("Missing evidence.").Provenance;

        Assert.Throws<ArgumentException>(() => ProvenancedValueV1<int>.Resolved(0, provenance));
    }
}
