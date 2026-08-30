using DragonSword.Companion.Core.Provenance;

namespace DragonSword.Companion.Core.Accounts;

public sealed record RawAccountCaptureV1(
    string Format,
    int FormatVersion,
    string ExecutableSha256,
    string CatalogVersion,
    ProvenancedValueV1<DateTimeOffset> CapturedAtUtc,
    ProvenancedValueV1<string> ProcessStartIdentity,
    ProvenancedValueV1<string> ActiveCharacterId,
    ProvenancedValueV1<IReadOnlyList<RawCharacterV1>> Characters,
    ProvenancedValueV1<IReadOnlyList<RawEquipmentV1>> Equipment,
    ProvenancedValueV1<IReadOnlyList<RawKarmaV1>> Karmas,
    ProvenancedValueV1<IReadOnlyList<RawRuneV1>> Runes,
    IReadOnlyList<string> Warnings)
{
    public const string FormatName = "dragon-sword-raw-account-capture";
    public const int CurrentFormatVersion = 1;
}

public sealed record RawCharacterV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<int> Level,
    ProvenancedValueV1<int> Awakening,
    ProvenancedValueV1<IReadOnlyList<string>> EquippedEquipmentIds,
    ProvenancedValueV1<IReadOnlyList<string>> EquippedRuneIds,
    ProvenancedValueV1<string?> EquippedKarmaId);

public sealed record RawEquipmentV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<string> CatalogId,
    ProvenancedValueV1<string?> OwnerCharacterId,
    ProvenancedValueV1<string> Slot,
    ProvenancedValueV1<int> Level,
    ProvenancedValueV1<bool> IsLocked);

public sealed record RawKarmaV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<string> CatalogId,
    ProvenancedValueV1<string?> BoundCharacterId,
    ProvenancedValueV1<int> Level,
    ProvenancedValueV1<int> Transcendence);

public sealed record RawRuneV1(
    ProvenancedValueV1<string> Id,
    ProvenancedValueV1<string> CatalogId,
    ProvenancedValueV1<string?> OwnerCharacterId,
    ProvenancedValueV1<string?> SocketId,
    ProvenancedValueV1<int> Level);
