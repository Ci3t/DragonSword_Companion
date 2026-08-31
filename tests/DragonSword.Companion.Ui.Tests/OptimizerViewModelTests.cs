using DragonSword.Companion.Desktop.Fixtures;
using DragonSword.Companion.Desktop.ViewModels;

namespace DragonSword.Companion.Ui.Tests;

public sealed class OptimizerViewModelTests
{
    [Fact]
    public async Task Layout_preview_reports_progress_without_claiming_a_calculation()
    {
        var viewModel = new OptimizerViewModel(
            Phase2FixtureFactory.CreateWorkspace(120),
            TimeSpan.Zero);

        await viewModel.RunPreviewAsync();

        Assert.Equal(100, viewModel.Progress);
        Assert.False(viewModel.IsRunning);
        Assert.Contains("no optimization was calculated", viewModel.Status, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Layout_preview_can_be_cancelled_safely()
    {
        var viewModel = new OptimizerViewModel(
            Phase2FixtureFactory.CreateWorkspace(120),
            TimeSpan.FromMilliseconds(20));

        var run = viewModel.RunPreviewAsync();
        viewModel.Cancel();
        await run;

        Assert.False(viewModel.IsRunning);
        Assert.Contains("cancelled safely", viewModel.Status, StringComparison.OrdinalIgnoreCase);
    }
}
