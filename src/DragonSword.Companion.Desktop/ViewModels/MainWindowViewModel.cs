using System.Windows.Input;
using DragonSword.Companion.Desktop.Commands;
using DragonSword.Companion.Desktop.Fixtures;
using DragonSword.Companion.Desktop.Models;

namespace DragonSword.Companion.Desktop.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private readonly IReadOnlyDictionary<ShellPage, PageViewModel> pages;
    private PageViewModel currentPage;

    public MainWindowViewModel()
        : this(Phase2FixtureFactory.CreateWorkspace())
    {
    }

    public MainWindowViewModel(Phase2Workspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);

        NavigationItems =
        [
            new(ShellPage.Dashboard, "Dashboard", "\uE80F", "Connection and snapshot health"),
            new(ShellPage.Characters, "Characters", "\uE77B", "Roster and equipped builds"),
            new(ShellPage.Inventory, "Inventory", "\uE7B8", "Equipment and resources"),
            new(ShellPage.Optimizer, "Optimizer", "\uE9D2", "Search configuration and results"),
            new(ShellPage.Builds, "Builds", "\uE8A5", "Saved local comparisons"),
            new(ShellPage.ImportExport, "Import / Export", "\uE8B5", "Sanitized JSON files"),
            new(ShellPage.Diagnostics, "Diagnostics", "\uE9D9", "Provenance and unresolved fields", true),
        ];

        var pageList = new PageViewModel[]
        {
            new DashboardViewModel(workspace),
            new CharactersViewModel(workspace),
            new InventoryViewModel(workspace),
            new OptimizerViewModel(workspace),
            new BuildsViewModel(workspace),
            new ImportExportViewModel(),
            new DiagnosticsViewModel(workspace),
        };

        pages = pageList.ToDictionary(page => page.Page);
        currentPage = pages[ShellPage.Dashboard];
        NavigateCommand = new RelayCommand<ShellNavigationItem>(Navigate, item => item is not null);
        FixtureLabel = workspace.FixtureLabel;
    }

    public IReadOnlyList<ShellNavigationItem> NavigationItems { get; }

    public IReadOnlyList<ShellNavigationItem> PrimaryNavigationItems =>
        NavigationItems.Where(item => !item.IsSupportPage).ToArray();

    public IReadOnlyList<ShellNavigationItem> SupportNavigationItems =>
        NavigationItems.Where(item => item.IsSupportPage).ToArray();

    public ICommand NavigateCommand { get; }

    public string FixtureLabel { get; }

    public string ProductStatus => "Offline preview";

    public PageViewModel CurrentPage
    {
        get => currentPage;
        private set => SetProperty(ref currentPage, value);
    }

    public void Navigate(ShellNavigationItem? item)
    {
        if (item is not null && pages.TryGetValue(item.Page, out var page))
        {
            CurrentPage = page;
        }
    }
}
