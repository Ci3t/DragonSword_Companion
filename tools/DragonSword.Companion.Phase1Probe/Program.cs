using System.Text.Json;
using DragonSword.Companion.Capture.Memory;
using DragonSword.Companion.Capture.Processes;
using DragonSword.Companion.Core.Serialization;

var identity = await GameProcessIdentityReader.ReadExactlyOneAsync();
var build = SupportedGameProcessVerifier.EnsureSupported(identity);

using var memory = ReadOnlyProcessMemory.Open(identity.ProcessId);
var executableHeader = memory.ReadExactly(identity.MainModuleBaseAddress, 2);
if (executableHeader is not [0x4D, 0x5A])
{
    throw new InvalidOperationException("The game main module did not have a valid PE header.");
}

var result = new Phase1ProcessProbeResultV1(
    "dragon-sword-phase-1-process-probe",
    1,
    identity.ProcessId,
    identity.StartedAtUtc,
    identity.ProcessStartIdentity,
    identity.ExecutablePath,
    identity.ExecutableSha256,
    build.BuildId,
    build.EvidenceState,
    $"0x{ReadOnlyProcessMemory.ProcessAccessMask:X4}",
    true,
    "unresolved",
    "Current-sheet identity/stat discovery requires a current-process reflection address; the available UE4SS address was stale.");

Console.WriteLine(JsonSerializer.Serialize(result, CompanionJson.StrictOptions));

internal sealed record Phase1ProcessProbeResultV1(
    string Format,
    int FormatVersion,
    int ProcessId,
    DateTimeOffset StartedAtUtc,
    string ProcessStartIdentity,
    string ExecutablePath,
    string ExecutableSha256,
    string BuildId,
    string EvidenceState,
    string ProcessAccessMask,
    bool MainModuleReadVerified,
    string CurrentSheetStatus,
    string CurrentSheetUnresolvedReason);
