using DragonSword.Companion.Core.Accounts;
using DragonSword.Companion.Core.Provenance;
using DragonSword.Companion.Core.Versions;
using DragonSword.Companion.Desktop.Models;

namespace DragonSword.Companion.Desktop.Fixtures;

public static class Phase2FixtureFactory
{
    public const string FixtureLabel = "Synthetic preview — not live account data";

    private const string CatalogVersion = "phase2-synthetic-v1";
    private static readonly string ExecutableSha256 =
        SupportedGameBuildManifest.Load().Builds.Single().ExecutableSha256;

    public static Phase2Workspace CreateWorkspace(int syntheticInventorySize = 5000)
    {
        if (syntheticInventorySize < 12)
        {
            throw new ArgumentOutOfRangeException(nameof(syntheticInventorySize), "The fixture requires at least twelve inventory rows.");
        }

        var snapshot = CreateSnapshot();
        AccountSnapshotValidator.EnsureValid(snapshot);

        var characters = CreateCharacterCards(snapshot);
        var inventory = CreateInventory(snapshot, characters, syntheticInventorySize);
        var unresolved = new[]
        {
            "Live character identity is unresolved.",
            "Full account and unequipped inventory capture is unavailable.",
            "Skill levels, food, titles, and exact item substats are not present in the current contract.",
            "Optimization results require the Phase 4 calculation engine.",
        };

        return new Phase2Workspace(
            snapshot,
            [
                new("Connection", "Offline", "No game connection is attempted at startup.", "Neutral"),
                new("Data source", "Fixture", "A validated synthetic snapshot is loaded for UI review.", "Accent"),
                new("Roster", characters.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), "Synthetic characters available across the shell.", "Success"),
                new("Unresolved", unresolved.Length.ToString(System.Globalization.CultureInfo.InvariantCulture), "Unsupported fields remain visible and fail closed.", "Warning"),
            ],
            characters,
            inventory,
            [
                new(1, "Current fixture build", "Unavailable", "Baseline only", "Calculation engine not implemented", true),
                new(2, "Balanced preview", "Unavailable", "Preview layout", "Synthetic UI row", false),
                new(3, "Defensive preview", "Unavailable", "Preview layout", "Synthetic UI row", false),
            ],
            [
                new("Fixture baseline", characters[0].DisplayName, "This session", "Local preview"),
                new("Comparison pin", characters[1].DisplayName, "This session", "Not persisted"),
                new("Empty template", "No character", "Never", "Unresolved"),
            ],
            [
                new("Application", "Ready", ".NET 8 native Windows shell", "Success"),
                new("Network", "Offline", "No server, browser runtime, telemetry, or Internet connection", "Success"),
                new("Game capture", "Not connected", "Live loading is deferred to a certified external read-only reader", "Neutral"),
                new("Native oracle", "Rejected", "Pure C# calculation with native golden parity is required", "Warning"),
                new("Account completeness", "Unresolved", "Character identity and full inventory have not been reconciled", "Warning"),
            ],
            unresolved,
            FixtureLabel);
    }

    private static AccountSnapshotV1 CreateSnapshot()
    {
        var characters = new[]
        {
            CreateCharacter("fixture-character-a", 70, 5, "fixture-karma-a", 0),
            CreateCharacter("fixture-character-b", 70, 5, "fixture-karma-b", 4),
            CreateCharacter("fixture-character-c", 70, 5, "fixture-karma-c", 8),
        };

        var equipment = Enumerable.Range(0, 12)
            .Select(index => CreateEquipment(index, characters[index / 4].Id.Value!))
            .ToArray();
        var karmas = Enumerable.Range(0, 3)
            .Select(index => CreateKarma(index, characters[index].Id.Value!))
            .ToArray();
        var runes = Enumerable.Range(0, 6)
            .Select(index => CreateRune(index, characters[index / 2].Id.Value!))
            .ToArray();

        return new AccountSnapshotV1(
            AccountSnapshotV1.FormatName,
            AccountSnapshotV1.CurrentFormatVersion,
            ExecutableSha256,
            CatalogVersion,
            new string('2', 64),
            Value(DateTimeOffset.UnixEpoch),
            Value("fixture-character-a"),
            characters,
            equipment,
            karmas,
            runes,
            ["Synthetic Phase 2 fixture. This is not a live account capture."],
            ["characterIdentity", "skills", "food", "titles", "equipment.substats"]);
    }

    private static CharacterSnapshotV1 CreateCharacter(string id, int level, int awakening, string karmaId, int equipmentOffset) =>
        new(
            Value(id),
            Value(level),
            Value(awakening),
            Value<IReadOnlyList<string>>(Enumerable.Range(equipmentOffset, 4).Select(index => $"fixture-equipment-{index:D3}").ToArray()),
            Value<IReadOnlyList<string>>(Enumerable.Range(equipmentOffset / 2, 2).Select(index => $"fixture-rune-{index:D3}").ToArray()),
            Value<string?>(karmaId));

    private static EquipmentSnapshotV1 CreateEquipment(int index, string ownerId) =>
        new(
            Value($"fixture-equipment-{index:D3}"),
            Value($"fixture-catalog-equipment-{index % 7:D3}"),
            Value<string?>(ownerId),
            Value(new[] { "Weapon", "Core", "Guard", "Charm" }[index % 4]),
            Value(20 - (index % 5)),
            Value(index % 6 == 0));

    private static KarmaSnapshotV1 CreateKarma(int index, string ownerId) =>
        new(
            Value($"fixture-karma-{(char)('a' + index)}"),
            Value($"fixture-catalog-karma-{index:D3}"),
            Value<string?>(ownerId),
            Value(10 - index),
            Value(index + 1));

    private static RuneSnapshotV1 CreateRune(int index, string ownerId) =>
        new(
            Value($"fixture-rune-{index:D3}"),
            Value($"fixture-catalog-rune-{index % 4:D3}"),
            Value<string?>(ownerId),
            Value<string?>($"socket-{index % 2 + 1}"),
            Value(5 + index));

    private static IReadOnlyList<CharacterCard> CreateCharacterCards(AccountSnapshotV1 snapshot)
    {
        var names = new[] { "Aster Preview", "Vale Preview", "Nyx Preview" };
        var karmaNames = new[] { "Vanguard Echo", "Ember Echo", "Night Echo" };

        return snapshot.Characters.Select((character, index) =>
            new CharacterCard(
                character.Id.Value!,
                names[index],
                string.Concat(names[index].Split(' ').Select(word => word[0])),
                character.Level.Value,
                character.Awakening.Value,
                character.EquippedEquipmentIds.Value!.Count,
                character.EquippedRuneIds.Value!.Count,
                karmaNames[index],
                "Synthetic fixture"))
            .ToArray();
    }

    private static IReadOnlyList<InventoryItemRow> CreateInventory(
        AccountSnapshotV1 snapshot,
        IReadOnlyList<CharacterCard> characters,
        int size)
    {
        var ownerNames = characters.ToDictionary(character => character.Id, character => character.DisplayName, StringComparer.Ordinal);
        var slots = new[] { "Weapon", "Core", "Guard", "Charm" };
        var types = new[] { "Equipment", "Rune", "Karma", "Food" };

        return Enumerable.Range(0, size)
            .Select(index =>
            {
                var source = snapshot.Equipment[index % snapshot.Equipment.Count];
                var ownerId = source.OwnerCharacterId.Value;
                var owner = ownerId is not null && ownerNames.TryGetValue(ownerId, out var displayName)
                    ? displayName
                    : "Unassigned";

                return new InventoryItemRow(
                    $"fixture-row-{index:D5}",
                    $"Synthetic {types[index % types.Length]} {index + 1:D4}",
                    types[index % types.Length],
                    slots[index % slots.Length],
                    1 + (index % 20),
                    index % 5 == 0 ? "Unassigned" : owner,
                    index % 17 == 0,
                    "Synthetic fixture");
            })
            .ToArray();
    }

    private static ProvenancedValueV1<T> Value<T>(T value) =>
        ProvenancedValueV1<T>.Resolved(
            value,
            new FieldProvenanceV1(
                ProvenanceSourceV1.Derived,
                ProvenanceConfidenceV1.Verified,
                ExecutableSha256,
                CatalogVersion,
                ["Synthetic Phase 2 fixture."],
                null));
}
