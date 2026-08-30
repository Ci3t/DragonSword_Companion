using DragonSword.Companion.Core.Accounts;

namespace DragonSword.Companion.Core.Tests;

public sealed class AccountSnapshotValidatorTests
{
    [Fact]
    public void Valid_reciprocal_ownership_contract_passes()
    {
        var errors = AccountSnapshotValidator.Validate(TestData.ValidSnapshot());

        Assert.Empty(errors);
    }

    [Fact]
    public void Invalid_ownership_link_fails_closed()
    {
        var snapshot = TestData.ValidSnapshot();
        var item = snapshot.Equipment.Single() with
        {
            OwnerCharacterId = TestData.Value<string?>("missing-character"),
        };

        var errors = AccountSnapshotValidator.Validate(snapshot with { Equipment = [item] });

        Assert.Contains(errors, error => error.Contains("does not reciprocally belong", StringComparison.Ordinal));
        Assert.Contains(errors, error => error.Contains("missing owner character", StringComparison.Ordinal));
    }

    [Fact]
    public void Unresolved_ownership_link_fails_closed()
    {
        var snapshot = TestData.ValidSnapshot();
        var item = snapshot.Equipment.Single() with
        {
            OwnerCharacterId = TestData.Unresolved<string?>("Ownership was not observed."),
        };

        var errors = AccountSnapshotValidator.Validate(snapshot with { Equipment = [item] });

        Assert.Contains(errors, error => error.Contains("ownerCharacterId' is unresolved", StringComparison.Ordinal));
    }

    [Fact]
    public void Duplicate_equipment_reference_is_rejected()
    {
        var snapshot = TestData.ValidSnapshot();
        var character = snapshot.Characters.Single() with
        {
            EquippedEquipmentIds = TestData.Value<IReadOnlyList<string>>(["equipment-1", "equipment-1"]),
        };

        var errors = AccountSnapshotValidator.Validate(snapshot with { Characters = [character] });

        Assert.Contains(errors, error => error.Contains("more than once", StringComparison.Ordinal));
    }
}
