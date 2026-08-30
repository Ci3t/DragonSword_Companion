namespace DragonSword.Companion.Core.Provenance;

public enum ProvenanceSourceV1
{
    Unknown = 0,
    Memory = 1,
    Reflection = 2,
    MemoryAndReflection = 3,
    Catalog = 4,
    UserInput = 5,
    Derived = 6,
}

public enum ProvenanceConfidenceV1
{
    Unresolved = 0,
    Observed = 1,
    Reconciled = 2,
    Verified = 3,
}

public sealed record FieldProvenanceV1(
    ProvenanceSourceV1 Source,
    ProvenanceConfidenceV1 Confidence,
    string ExecutableSha256,
    string CatalogVersion,
    IReadOnlyList<string> Warnings,
    string? UnresolvedReason)
{
    public bool IsResolved =>
        Confidence is not ProvenanceConfidenceV1.Unresolved &&
        string.IsNullOrWhiteSpace(UnresolvedReason);
}

public sealed record ProvenancedValueV1<T>(
    bool IsResolved,
    T? Value,
    FieldProvenanceV1 Provenance)
{
    public static ProvenancedValueV1<T> Resolved(T value, FieldProvenanceV1 provenance)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!provenance.IsResolved)
        {
            throw new ArgumentException("Resolved values require resolved provenance.", nameof(provenance));
        }

        return new ProvenancedValueV1<T>(true, value, provenance);
    }

    public static ProvenancedValueV1<T> Unresolved(FieldProvenanceV1 provenance)
    {
        if (provenance.IsResolved || string.IsNullOrWhiteSpace(provenance.UnresolvedReason))
        {
            throw new ArgumentException("Unresolved values require an unresolved reason.", nameof(provenance));
        }

        return new ProvenancedValueV1<T>(false, default, provenance);
    }
}
