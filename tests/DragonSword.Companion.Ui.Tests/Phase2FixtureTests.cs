using DragonSword.Companion.Core.Accounts;
using DragonSword.Companion.Desktop.Fixtures;

namespace DragonSword.Companion.Ui.Tests;

public sealed class Phase2FixtureTests
{
    [Fact]
    public void Synthetic_workspace_is_valid_and_populates_every_shell_surface()
    {
        var workspace = Phase2FixtureFactory.CreateWorkspace();

        Assert.Empty(AccountSnapshotValidator.Validate(workspace.Snapshot));
        Assert.Equal(Phase2FixtureFactory.FixtureLabel, workspace.FixtureLabel);
        Assert.NotEmpty(workspace.DashboardMetrics);
        Assert.NotEmpty(workspace.Characters);
        Assert.True(workspace.Inventory.Count >= 5000);
        Assert.NotEmpty(workspace.OptimizerPreview);
        Assert.NotEmpty(workspace.Builds);
        Assert.NotEmpty(workspace.Diagnostics);
        Assert.NotEmpty(workspace.UnresolvedFields);
        Assert.Contains(workspace.Snapshot.Warnings, warning =>
            warning.Contains("not a live account", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Fixture_size_is_bounded_by_a_minimum_that_preserves_contract_links()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
            Phase2FixtureFactory.CreateWorkspace(11));

        Assert.Equal("syntheticInventorySize", error.ParamName);
    }
}
