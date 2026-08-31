using System.Windows.Input;
using DragonSword.Companion.Desktop.Commands;
using DragonSword.Companion.Desktop.Models;

namespace DragonSword.Companion.Desktop.ViewModels;

public abstract class PageViewModel(ShellPage page, string title, string subtitle) : ObservableObject
{
    public ShellPage Page { get; } = page;

    public string Title { get; } = title;

    public string Subtitle { get; } = subtitle;
}

public sealed class DashboardViewModel(Phase2Workspace workspace)
    : PageViewModel(ShellPage.Dashboard, "Dashboard", "Connection, snapshot health, and the next safe action")
{
    public string FixtureLabel { get; } = workspace.FixtureLabel;

    public IReadOnlyList<DashboardMetric> Metrics { get; } = workspace.DashboardMetrics;

    public IReadOnlyList<CharacterCard> Characters { get; } = workspace.Characters;

    public IReadOnlyList<string> UnresolvedFields { get; } = workspace.UnresolvedFields;

    public string ConnectionTitle { get; } = "Game not connected";

    public string ConnectionDetail { get; } = "Phase 2 stays offline. Live loading will be enabled only after a certified external read-only reader passes its evidence gate.";
}

public sealed class CharactersViewModel(Phase2Workspace workspace)
    : PageViewModel(ShellPage.Characters, "Characters", "Roster, progression, and equipped build overview")
{
    public IReadOnlyList<CharacterCard> Characters { get; } = workspace.Characters;

    public string Notice { get; } = "Preview names are synthetic. Live character identity, skills, and exact progression remain unresolved.";
}

public sealed class InventoryViewModel : PageViewModel
{
    private readonly IReadOnlyList<InventoryItemRow> allItems;
    private string searchText = string.Empty;
    private string selectedType = "All types";
    private IReadOnlyList<InventoryItemRow> visibleItems;

    public InventoryViewModel(Phase2Workspace workspace)
        : base(ShellPage.Inventory, "Inventory", "Virtualized equipment, Rune, Karma, and food browser")
    {
        allItems = workspace.Inventory;
        visibleItems = allItems;
        Types = ["All types", "Equipment", "Rune", "Karma", "Food"];
    }

    public IReadOnlyList<string> Types { get; }

    public string SearchText
    {
        get => searchText;
        set
        {
            if (SetProperty(ref searchText, value ?? string.Empty))
            {
                ApplyFilter();
            }
        }
    }

    public string SelectedType
    {
        get => selectedType;
        set
        {
            if (SetProperty(ref selectedType, value ?? "All types"))
            {
                ApplyFilter();
            }
        }
    }

    public IReadOnlyList<InventoryItemRow> VisibleItems
    {
        get => visibleItems;
        private set => SetProperty(ref visibleItems, value);
    }

    public int TotalCount => allItems.Count;

    public int VisibleCount => VisibleItems.Count;

    private void ApplyFilter()
    {
        var query = allItems.AsEnumerable();

        if (!string.Equals(SelectedType, "All types", StringComparison.Ordinal))
        {
            query = query.Where(item => string.Equals(item.Type, SelectedType, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            query = query.Where(item =>
                item.DisplayName.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase) ||
                item.Owner.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase) ||
                item.Slot.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        VisibleItems = query.ToArray();
        OnPropertyChanged(nameof(VisibleCount));
    }
}

public sealed class OptimizerViewModel : PageViewModel
{
    private readonly TimeSpan previewStepDelay;
    private CancellationTokenSource? previewCancellation;
    private bool isRunning;
    private int progress;
    private string status = "Calculation engine not implemented";

    public OptimizerViewModel(Phase2Workspace workspace, TimeSpan? previewStepDelay = null)
        : base(ShellPage.Optimizer, "Optimizer", "Configure a future search and inspect the responsive results layout")
    {
        Results = workspace.OptimizerPreview;
        Characters = workspace.Characters;
        this.previewStepDelay = previewStepDelay ?? TimeSpan.FromMilliseconds(20);
        RunPreviewCommand = new AsyncRelayCommand(RunPreviewAsync, () => !IsRunning);
        CancelCommand = new RelayCommand<object>(_ => Cancel(), _ => IsRunning);
    }

    public IReadOnlyList<OptimizerResultRow> Results { get; }

    public IReadOnlyList<CharacterCard> Characters { get; }

    public ICommand RunPreviewCommand { get; }

    public ICommand CancelCommand { get; }

    public bool IsRunning
    {
        get => isRunning;
        private set
        {
            if (SetProperty(ref isRunning, value))
            {
                ((AsyncRelayCommand)RunPreviewCommand).NotifyCanExecuteChanged();
                ((RelayCommand<object>)CancelCommand).NotifyCanExecuteChanged();
            }
        }
    }

    public int Progress
    {
        get => progress;
        private set => SetProperty(ref progress, value);
    }

    public string Status
    {
        get => status;
        private set => SetProperty(ref status, value);
    }

    public async Task RunPreviewAsync()
    {
        previewCancellation?.Dispose();
        previewCancellation = new CancellationTokenSource();
        var cancellationToken = previewCancellation.Token;

        IsRunning = true;
        Progress = 0;
        Status = "Preparing synthetic preview…";

        try
        {
            for (var step = 1; step <= 20; step++)
            {
                await Task.Delay(previewStepDelay, cancellationToken);
                Progress = step * 5;
                Status = $"Rendering preview layout… {Progress}%";
            }

            Status = "Preview complete — no optimization was calculated";
        }
        catch (OperationCanceledException)
        {
            Status = "Preview cancelled safely";
        }
        finally
        {
            IsRunning = false;
        }
    }

    public void Cancel() => previewCancellation?.Cancel();
}

public sealed class BuildsViewModel(Phase2Workspace workspace)
    : PageViewModel(ShellPage.Builds, "Builds", "Local comparison workspace")
{
    public IReadOnlyList<SavedBuildRow> Builds { get; } = workspace.Builds;

    public string Notice { get; } = "Builds are session-only previews. Durable local storage is scheduled for Phase 6.";
}

public sealed class ImportExportViewModel()
    : PageViewModel(ShellPage.ImportExport, "Import / Export", "Sanitized file sharing controls")
{
    public string Notice { get; } = "Import and export are unavailable until the versioned sanitizer and deterministic round-trip tests are implemented.";

    public bool CanImport => false;

    public bool CanExport => false;
}

public sealed class DiagnosticsViewModel(Phase2Workspace workspace)
    : PageViewModel(ShellPage.Diagnostics, "Diagnostics", "Version, provenance, and unresolved evidence")
{
    public IReadOnlyList<DiagnosticRow> Rows { get; } = workspace.Diagnostics;

    public IReadOnlyList<string> UnresolvedFields { get; } = workspace.UnresolvedFields;

    public string SnapshotId { get; } = workspace.Snapshot.SnapshotSha256[..12];

    public string CatalogVersion { get; } = workspace.Snapshot.CatalogVersion;
}
