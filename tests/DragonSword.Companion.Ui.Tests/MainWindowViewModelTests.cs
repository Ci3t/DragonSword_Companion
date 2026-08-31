using DragonSword.Companion.Desktop.Fixtures;
using DragonSword.Companion.Desktop.Models;
using DragonSword.Companion.Desktop.ViewModels;

namespace DragonSword.Companion.Ui.Tests;

public sealed class MainWindowViewModelTests
{
    [Fact]
    public void Shell_opens_on_dashboard_and_exposes_all_seven_pages()
    {
        var viewModel = new MainWindowViewModel(Phase2FixtureFactory.CreateWorkspace(120));

        Assert.Equal(ShellPage.Dashboard, viewModel.CurrentPage.Page);
        Assert.Equal(7, viewModel.NavigationItems.Count);
        Assert.Equal(6, viewModel.PrimaryNavigationItems.Count);
        Assert.Single(viewModel.SupportNavigationItems);
        Assert.Equal(
            Enum.GetValues<ShellPage>(),
            viewModel.NavigationItems.Select(item => item.Page));
    }

    [Fact]
    public void Navigation_command_switches_content_without_process_or_capture_work()
    {
        var viewModel = new MainWindowViewModel(Phase2FixtureFactory.CreateWorkspace(120));
        var inventory = viewModel.NavigationItems.Single(item => item.Page == ShellPage.Inventory);

        viewModel.NavigateCommand.Execute(inventory);

        var current = Assert.IsType<InventoryViewModel>(viewModel.CurrentPage);
        Assert.Equal(120, current.VisibleCount);
    }

    [Fact]
    public void Inventory_filtering_is_deterministic_and_case_insensitive()
    {
        var workspace = Phase2FixtureFactory.CreateWorkspace(120);
        var viewModel = new InventoryViewModel(workspace)
        {
            SelectedType = "Rune",
            SearchText = "synthetic RUNE",
        };

        Assert.NotEmpty(viewModel.VisibleItems);
        Assert.All(viewModel.VisibleItems, item => Assert.Equal("Rune", item.Type));
        Assert.Equal(viewModel.VisibleItems.Count, viewModel.VisibleCount);
    }
}
