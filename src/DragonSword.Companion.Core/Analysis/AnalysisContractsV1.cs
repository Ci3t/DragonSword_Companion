using DragonSword.Companion.Core.Provenance;

namespace DragonSword.Companion.Core.Analysis;

public sealed record AnalysisRequestV1(
    string Format,
    int FormatVersion,
    string SnapshotSha256,
    ProvenancedValueV1<string> CharacterId,
    ProvenancedValueV1<IReadOnlyList<string>> SkillIds,
    ProvenancedValueV1<string> TargetId,
    ProvenancedValueV1<IReadOnlyList<string>> AllowedEquipmentIds,
    ProvenancedValueV1<IReadOnlyList<string>> LockedItemIds,
    ProvenancedValueV1<IReadOnlyDictionary<string, bool>> Conditions)
{
    public const string FormatName = "dragon-sword-analysis-request";
    public const int CurrentFormatVersion = 1;
}

public sealed record AnalysisResultV1(
    string Format,
    int FormatVersion,
    string SnapshotSha256,
    string RequestSha256,
    ProvenancedValueV1<IReadOnlyList<BuildAnalysisV1>> Builds,
    IReadOnlyList<string> Warnings,
    IReadOnlyList<string> UnresolvedMechanics)
{
    public const string FormatName = "dragon-sword-analysis-result";
    public const int CurrentFormatVersion = 1;
}

public sealed record BuildAnalysisV1(
    ProvenancedValueV1<string> BuildId,
    ProvenancedValueV1<IReadOnlyList<string>> EquipmentIds,
    ProvenancedValueV1<IReadOnlyDictionary<string, double>> Stats,
    ProvenancedValueV1<IReadOnlyList<SkillAnalysisV1>> Skills,
    ProvenancedValueV1<double> Score);

public sealed record SkillAnalysisV1(
    ProvenancedValueV1<string> SkillId,
    ProvenancedValueV1<double> NonCriticalDamage,
    ProvenancedValueV1<double> CriticalDamage,
    ProvenancedValueV1<double> AverageDamage,
    ProvenancedValueV1<int> HitCount,
    ProvenancedValueV1<double> TotalDamage,
    ProvenancedValueV1<double> StatusBuildup);
