using DragonSword.Companion.Core.Provenance;

namespace DragonSword.Companion.Core.Accounts;

public sealed record AccountSnapshotV1(
    string Format,
    int FormatVersion,
    string ExecutableSha256,
    string CatalogVersion,
    string SnapshotSha256,
    ProvenancedValueV1<DateTimeOffset> CapturedAtUtc,
    ProvenancedValueV1<string> ActiveCharacterId,
    IReadOnlyList<CharacterSnapshotV1> Characters,
    IReadOnlyList<EquipmentSnapshotV1> Equipment,
    IReadOnlyList<KarmaSnapshotV1> Karmas,
    IReadOnlyList<RuneSnapshotV1> Runes,
    IReadOnlyList<string> Warnings,
    IReadOnlyList<string> UnresolvedFields)
{
    public const string FormatName = "dragon-sword-companion-snapshot";
    public const int CurrentFormatVersion = 1;
}

public sealed record CharacterSnapshotV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<int> Level,
    ProvenancedValueV1<int> Awakening,
    ProvenancedValueV1<IReadOnlyList<string>> EquippedEquipmentIds,
    ProvenancedValueV1<IReadOnlyList<string>> EquippedRuneIds,
    ProvenancedValueV1<string?> EquippedKarmaId);

public sealed record EquipmentSnapshotV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<string> CatalogId,
    ProvenancedValueV1<string?> OwnerCharacterId,
    ProvenancedValueV1<string> Slot,
    ProvenancedValueV1<int> Level,
    ProvenancedValueV1<bool> IsLocked);

public sealed record KarmaSnapshotV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<string> CatalogId,
    ProvenancedValueV1<string?> BoundCharacterId,
    ProvenancedValueV1<int> Level,
    ProvenancedValueV1<int> Transcendence);

public sealed record RuneSnapshotV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<string> CatalogId,
    ProvenancedValueV1<string?> OwnerCharacterId,
    ProvenancedValueV1<string?> SocketId,
    ProvenancedValueV1<int> Level);
