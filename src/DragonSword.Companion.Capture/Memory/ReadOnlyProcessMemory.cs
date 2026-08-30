using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace DragonSword.Companion.Capture.Memory;

public sealed class ReadOnlyProcessMemory : IDisposable
{
    public const uint ProcessVmRead = 0x0010;
    public const uint ProcessQueryInformation = 0x0400;
    public const uint ProcessAccessMask = ProcessVmRead | ProcessQueryInformation;

    private readonly SafeProcessHandle _handle;

    private ReadOnlyProcessMemory(SafeProcessHandle handle)
    {
        _handle = handle;
    }

    public static ReadOnlyProcessMemory Open(int processId)
    {
        var handle = NativeMethods.OpenProcess(ProcessAccessMask, false, processId);
        if (handle.IsInvalid)
        {
            var error = Marshal.GetLastWin32Error();
            handle.Dispose();
            throw new Win32Exception(error, "Could not open the game process for read-only access.");
        }

        return new ReadOnlyProcessMemory(handle);
    }

    public byte[] ReadExactly(long address, int byteCount)
    {
        if (address <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(address));
        }

        if (byteCount <= 0 || byteCount > 1024 * 1024)
        {
            throw new ArgumentOutOfRangeException(nameof(byteCount));
        }

        var buffer = new byte[byteCount];
        if (!NativeMethods.ReadProcessMemory(
                _handle,
                new IntPtr(address),
                buffer,
                (nuint)buffer.Length,
                out var bytesRead) ||
            bytesRead != (nuint)buffer.Length)
        {
            throw new Win32Exception(
                Marshal.GetLastWin32Error(),
                $"Could not read {byteCount} bytes from the game process.");
        }

        return buffer;
    }

    public void Dispose() => _handle.Dispose();

    private static class NativeMethods
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern SafeProcessHandle OpenProcess(
            uint desiredAccess,
            [MarshalAs(UnmanagedType.Bool)] bool inheritHandle,
            int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadProcessMemory(
            SafeProcessHandle process,
            IntPtr baseAddress,
            [Out] byte[] buffer,
            nuint size,
            out nuint bytesRead);
    }
}
