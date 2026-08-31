using DragonSword.Companion.Core.Accounts;

namespace DragonSword.Companion.Desktop.Models;

public enum ShellPage
{
    Dashboard,
    Characters,
    Inventory,
    Optimizer,
    Builds,
    ImportExport,
    Diagnostics,
}

public sealed record ShellNavigationItem(
    ShellPage Page,
    string Title,
    string Glyph,
    string Description,
    bool IsSupportPage = false);

public sealed record DashboardMetric(string Label, string Value, string Detail, string Tone);

public sealed record CharacterCard(
    string Id,
    string DisplayName,
    string Initials,
    int Level,
    int Awakening,
    int EquipmentCount,
    int RuneCount,
    string KarmaName,
    string EvidenceLabel);

public sealed record InventoryItemRow(
    string Id,
    string DisplayName,
    string Type,
    string Slot,
    int Level,
    string Owner,
    bool IsLocked,
    string EvidenceLabel);

public sealed record OptimizerResultRow(
    int Rank,
    string BuildName,
    string Score,
    string ChangeSummary,
    string EvidenceLabel,
    bool IsPinned);

public sealed record SavedBuildRow(
    string Name,
    string CharacterName,
    string UpdatedLabel,
    string StatusLabel);

public sealed record DiagnosticRow(string Area, string Status, string Detail, string Tone);

public sealed record Phase2Workspace(
    AccountSnapshotV1 Snapshot,
    IReadOnlyList<DashboardMetric> DashboardMetrics,
    IReadOnlyList<CharacterCard> Characters,
    IReadOnlyList<InventoryItemRow> Inventory,
    IReadOnlyList<OptimizerResultRow> OptimizerPreview,
    IReadOnlyList<SavedBuildRow> Builds,
    IReadOnlyList<DiagnosticRow> Diagnostics,
    IReadOnlyList<string> UnresolvedFields,
    string FixtureLabel);
