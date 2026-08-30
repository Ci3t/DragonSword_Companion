using DragonSword.Companion.Core.Accounts;

namespace DragonSword.Companion.Capture.Contracts;

/// <summary>
/// Defines the read-only account capture boundary. Phase 0 provides no implementation.
/// </summary>
public interface IAccountCaptureReader
{
    Task<CaptureReadResultV1> ReadAsync(
        CaptureReadRequestV1 request,
        CancellationToken cancellationToken = default);
}

public sealed record CaptureReadRequestV1(
    int ProcessId,
    string ProcessStartIdentity,
    string ExpectedExecutableSha256);

public sealed record CaptureReadResultV1(
    RawAccountCaptureV1 Capture,
    IReadOnlyList<string> Warnings);
