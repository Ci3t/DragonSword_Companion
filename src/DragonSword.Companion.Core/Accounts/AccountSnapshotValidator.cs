using System.Text.RegularExpressions;
using DragonSword.Companion.Core.Provenance;

namespace DragonSword.Companion.Core.Accounts;

public static partial class AccountSnapshotValidator
{
    public static IReadOnlyList<string> Validate(AccountSnapshotV1 snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var errors = new List<string>();

        if (snapshot.Format != AccountSnapshotV1.FormatName)
        {
            errors.Add($"Unsupported snapshot format '{snapshot.Format}'.");
        }

        if (snapshot.FormatVersion != AccountSnapshotV1.CurrentFormatVersion)
        {
            errors.Add($"Unsupported snapshot format version '{snapshot.FormatVersion}'.");
        }

        ValidateSha256(snapshot.ExecutableSha256, "executableSha256", errors);
        ValidateSha256(snapshot.SnapshotSha256, "snapshotSha256", errors);

        var characters = IndexResolvedIds(snapshot.Characters, character => character.Id, "character", errors);
        var equipment = IndexResolvedIds(snapshot.Equipment, item => item.Id, "equipment", errors);
        var karmas = IndexResolvedIds(snapshot.Karmas, karma => karma.Id, "karma", errors);
        var runes = IndexResolvedIds(snapshot.Runes, rune => rune.Id, "rune", errors);

        if (TryGetResolved(snapshot.ActiveCharacterId, "activeCharacterId", errors, out var activeCharacterId) &&
            !characters.ContainsKey(activeCharacterId))
        {
            errors.Add($"Active character '{activeCharacterId}' does not exist.");
        }

        foreach (var character in snapshot.Characters)
        {
            if (!TryGetResolved(character.Id, "character.id", errors, out var characterId))
            {
                continue;
            }

            ValidateCharacterEquipment(character, characterId, equipment, errors);
            ValidateCharacterRunes(character, characterId, runes, errors);
            ValidateCharacterKarma(character, characterId, karmas, errors);
        }

        foreach (var item in snapshot.Equipment)
        {
            ValidateOptionalOwner(item.Id, item.OwnerCharacterId, characters, "equipment", errors);
        }

        foreach (var karma in snapshot.Karmas)
        {
            ValidateOptionalOwner(karma.Id, karma.BoundCharacterId, characters, "karma", errors);
        }

        foreach (var rune in snapshot.Runes)
        {
            ValidateOptionalOwner(rune.Id, rune.OwnerCharacterId, characters, "rune", errors);
        }

        return errors;
    }

    public static void EnsureValid(AccountSnapshotV1 snapshot)
    {
        var errors = Validate(snapshot);
        if (errors.Count > 0)
        {
            throw new AccountSnapshotValidationException(errors);
        }
    }

    private static void ValidateCharacterEquipment(
        CharacterSnapshotV1 character,
        string characterId,
        IReadOnlyDictionary<string, EquipmentSnapshotV1> equipment,
        ICollection<string> errors)
    {
        if (!TryGetResolved(character.EquippedEquipmentIds, $"character[{characterId}].equippedEquipmentIds", errors, out var ids))
        {
            return;
        }

        foreach (var duplicate in ids.GroupBy(id => id, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            errors.Add($"Character '{characterId}' equips equipment '{duplicate.Key}' more than once.");
        }

        foreach (var id in ids.Distinct(StringComparer.Ordinal))
        {
            if (!equipment.TryGetValue(id, out var item))
            {
                errors.Add($"Character '{characterId}' references missing equipment '{id}'.");
                continue;
            }

            if (!TryGetResolved(item.OwnerCharacterId, $"equipment[{id}].ownerCharacterId", errors, out var ownerId) || ownerId != characterId)
            {
                errors.Add($"Equipment '{id}' does not reciprocally belong to character '{characterId}'.");
            }
        }
    }

    private static void ValidateCharacterRunes(
        CharacterSnapshotV1 character,
        string characterId,
        IReadOnlyDictionary<string, RuneSnapshotV1> runes,
        ICollection<string> errors)
    {
        if (!TryGetResolved(character.EquippedRuneIds, $"character[{characterId}].equippedRuneIds", errors, out var ids))
        {
            return;
        }

        foreach (var duplicate in ids.GroupBy(id => id, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            errors.Add($"Character '{characterId}' equips rune '{duplicate.Key}' more than once.");
        }

        var socketIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in ids.Distinct(StringComparer.Ordinal))
        {
            if (!runes.TryGetValue(id, out var rune))
            {
                errors.Add($"Character '{characterId}' references missing rune '{id}'.");
                continue;
            }

            if (!TryGetResolved(rune.OwnerCharacterId, $"rune[{id}].ownerCharacterId", errors, out var ownerId) || ownerId != characterId)
            {
                errors.Add($"Rune '{id}' does not reciprocally belong to character '{characterId}'.");
            }

            if (!TryGetResolved(rune.SocketId, $"rune[{id}].socketId", errors, out var socketId) || string.IsNullOrWhiteSpace(socketId))
            {
                errors.Add($"Equipped rune '{id}' has no resolved socket.");
            }
            else if (!socketIds.Add(socketId))
            {
                errors.Add($"Character '{characterId}' uses rune socket '{socketId}' more than once.");
            }
        }
    }

    private static void ValidateCharacterKarma(
        CharacterSnapshotV1 character,
        string characterId,
        IReadOnlyDictionary<string, KarmaSnapshotV1> karmas,
        ICollection<string> errors)
    {
        if (!TryGetResolved(character.EquippedKarmaId, $"character[{characterId}].equippedKarmaId", errors, out var karmaId) ||
            string.IsNullOrWhiteSpace(karmaId))
        {
            return;
        }

        if (!karmas.TryGetValue(karmaId, out var karma))
        {
            errors.Add($"Character '{characterId}' references missing Karma '{karmaId}'.");
            return;
        }

        if (!TryGetResolved(karma.BoundCharacterId, $"karma[{karmaId}].boundCharacterId", errors, out var boundId) || boundId != characterId)
        {
            errors.Add($"Karma '{karmaId}' is not reciprocally bound to character '{characterId}'.");
        }
    }

    private static void ValidateOptionalOwner<T>(
        ProvenancedValueV1<string> entityId,
        ProvenancedValueV1<string?> ownerId,
        IReadOnlyDictionary<string, T> characters,
        string entityKind,
        ICollection<string> errors)
    {
        if (!TryGetResolved(entityId, $"{entityKind}.id", errors, out var id) ||
            !TryGetResolved(ownerId, $"{entityKind}[{id}].owner", errors, out var owner) ||
            string.IsNullOrWhiteSpace(owner))
        {
            return;
        }

        if (!characters.ContainsKey(owner))
        {
            errors.Add($"{entityKind} '{id}' references missing owner character '{owner}'.");
        }
    }

    private static Dictionary<string, T> IndexResolvedIds<T>(
        IReadOnlyList<T> entities,
        Func<T, ProvenancedValueV1<string>> idSelector,
        string entityKind,
        ICollection<string> errors)
    {
        var index = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var entity in entities)
        {
            if (!TryGetResolved(idSelector(entity), $"{entityKind}.id", errors, out var id))
            {
                continue;
            }

            if (!index.TryAdd(id, entity))
            {
                errors.Add($"Duplicate {entityKind} id '{id}'.");
            }
        }

        return index;
    }

    private static bool TryGetResolved<T>(
        ProvenancedValueV1<T> value,
        string fieldName,
        ICollection<string> errors,
        out T resolved)
    {
        if (!value.IsResolved || !value.Provenance.IsResolved || value.Value is null)
        {
            errors.Add($"Field '{fieldName}' is unresolved.");
            resolved = default!;
            return false;
        }

        resolved = value.Value;
        return true;
    }

    private static void ValidateSha256(string value, string fieldName, ICollection<string> errors)
    {
        if (!LowercaseSha256Regex().IsMatch(value))
        {
            errors.Add($"Field '{fieldName}' must be a lowercase SHA-256 value.");
        }
    }

    [GeneratedRegex("^[0-9a-f]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex LowercaseSha256Regex();
}

public sealed class AccountSnapshotValidationException : Exception
{
    public AccountSnapshotValidationException(IReadOnlyList<string> errors)
        : base($"Account snapshot validation failed: {string.Join(" ", errors)}")
    {
        Errors = errors;
    }

    public IReadOnlyList<string> Errors { get; }
}
