using DragonSword.Companion.Core.Accounts;
using DragonSword.Companion.Core.Provenance;
using DragonSword.Companion.Core.Versions;

namespace DragonSword.Companion.Core.Tests;

internal static class TestData
{
    private static readonly string ExecutableSha256 =
        SupportedGameBuildManifest.Load().Builds.Single().ExecutableSha256;

    public static FieldProvenanceV1 Provenance(
        ProvenanceSourceV1 source = ProvenanceSourceV1.MemoryAndReflection,
        ProvenanceConfidenceV1 confidence = ProvenanceConfidenceV1.Reconciled) =>
        new(source, confidence, ExecutableSha256, "catalog-test-v1", [], null);

    public static ProvenancedValueV1<T> Value<T>(T value) =>
        ProvenancedValueV1<T>.Resolved(value, Provenance());

    public static ProvenancedValueV1<T> Unresolved<T>(string reason) =>
        ProvenancedValueV1<T>.Unresolved(
            new FieldProvenanceV1(
                ProvenanceSourceV1.Unknown,
                ProvenanceConfidenceV1.Unresolved,
                ExecutableSha256,
                "catalog-test-v1",
                [],
                reason));

    public static AccountSnapshotV1 ValidSnapshot()
    {
        var character = new CharacterSnapshotV1(
            Value("character-1"),
            Value(80),
            Value(2),
            Value<IReadOnlyList<string>>(["equipment-1"]),
            Value<IReadOnlyList<string>>(["rune-1"]),
            Value<string?>("karma-1"));

        var equipment = new EquipmentSnapshotV1(
            Value("equipment-1"),
            Value("equipment-catalog-1"),
            Value<string?>("character-1"),
            Value("weapon"),
            Value(20),
            Value(false));

        var karma = new KarmaSnapshotV1(
            Value("karma-1"),
            Value("karma-catalog-1"),
            Value<string?>("character-1"),
            Value(10),
            Value(1));

        var rune = new RuneSnapshotV1(
            Value("rune-1"),
            Value("rune-catalog-1"),
            Value<string?>("character-1"),
            Value<string?>("weapon-1"),
            Value(5));

        return new AccountSnapshotV1(
            AccountSnapshotV1.FormatName,
            AccountSnapshotV1.CurrentFormatVersion,
            ExecutableSha256,
            "catalog-test-v1",
            new string('a', 64),
            Value(DateTimeOffset.UnixEpoch),
            Value("character-1"),
            [character],
            [equipment],
            [karma],
            [rune],
            [],
            []);
    }
}
