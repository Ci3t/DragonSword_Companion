using System.Diagnostics;
using System.Security.Cryptography;

namespace DragonSword.Companion.Capture.Processes;

public static class GameProcessIdentityReader
{
    public const string DefaultProcessName = "DSClient-Win64-Shipping";

    public static async Task<GameProcessIdentityV1> ReadExactlyOneAsync(
        string processName = DefaultProcessName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var matches = Process.GetProcessesByName(processName);
        try
        {
            var process = ExactProcessSelection.SelectExactlyOne(matches);
            using var module = process.MainModule
                ?? throw new GameProcessSelectionException("The game main module could not be read.");

            var executablePath = module.FileName;
            var executableSha256 = await ComputeSha256Async(executablePath, cancellationToken)
                .ConfigureAwait(false);

            return new GameProcessIdentityV1(
                process.Id,
                process.StartTime.ToUniversalTime(),
                executablePath,
                executableSha256,
                module.BaseAddress.ToInt64(),
                module.ModuleMemorySize);
        }
        finally
        {
            foreach (var process in matches)
            {
                process.Dispose();
            }
        }
    }

    private static async Task<string> ComputeSha256Async(
        string executablePath,
        CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            executablePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete,
            bufferSize: 1024 * 1024,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
