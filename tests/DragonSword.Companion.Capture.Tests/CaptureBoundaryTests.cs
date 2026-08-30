using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using DragonSword.Companion.Capture.Contracts;
using DragonSword.Companion.Capture.Memory;
using DragonSword.Companion.Capture.Processes;

namespace DragonSword.Companion.Capture.Tests;

public sealed class CaptureBoundaryTests
{
    [Fact]
    public void Capture_contract_exposes_read_operations_only()
    {
        var contract = typeof(IAccountCaptureReader);
        var methods = contract.GetMethods(BindingFlags.Public | BindingFlags.Instance);

        var method = Assert.Single(methods);
        Assert.StartsWith("Read", method.Name, StringComparison.Ordinal);
        Assert.Equal(typeof(Task<CaptureReadResultV1>), method.ReturnType);
        Assert.Empty(contract.GetProperties());
        Assert.Empty(contract.GetEvents());
    }

    [Fact]
    public void Capture_project_references_core_only()
    {
        var root = FindRepositoryRoot();
        var path = Path.Combine(
            root,
            "src",
            "DragonSword.Companion.Capture",
            "DragonSword.Companion.Capture.csproj");
        var project = XDocument.Load(path);
        var references = project.Descendants("ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension(reference.Attribute("Include")!.Value))
            .ToList();

        Assert.Equal(["DragonSword.Companion.Core"], references);
        Assert.Empty(project.Descendants("PackageReference"));
    }

    [Fact]
    public void Capture_native_entry_points_are_read_only_and_use_the_exact_access_mask()
    {
        var assembly = typeof(IAccountCaptureReader).Assembly;
        var methods = assembly.GetTypes()
            .SelectMany(type => type.GetMethods(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Static |
                BindingFlags.Instance));

        var nativeMethods = methods
            .Where(method => method.GetCustomAttribute<DllImportAttribute>() is not null)
            .Select(method => method.Name)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal(["OpenProcess", "ReadProcessMemory"], nativeMethods);
        Assert.DoesNotContain(methods, method => method.GetCustomAttribute<LibraryImportAttribute>() is not null);
        Assert.Equal(0x0410u, ReadOnlyProcessMemory.ProcessAccessMask);

        var sourceRoot = Path.Combine(FindRepositoryRoot(), "src", "DragonSword.Companion.Capture");
        var source = Directory.EnumerateFiles(sourceRoot, "*.cs", SearchOption.AllDirectories)
            .Where(path => !IsBuildOutput(path))
            .Select(File.ReadAllText)
            .ToList();
        var forbidden = new[]
        {
            "WriteProcessMemory",
            "CreateRemoteThread",
            "VirtualAllocEx",
            "Marshal.Write",
            "HttpClient",
        };

        foreach (var term in forbidden)
        {
            Assert.DoesNotContain(source, text => text.Contains(term, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Process_selection_rejects_zero_or_multiple_matches()
    {
        Assert.Throws<GameProcessSelectionException>(() =>
            ExactProcessSelection.SelectExactlyOne(Array.Empty<int>()));
        Assert.Equal(7, ExactProcessSelection.SelectExactlyOne([7]));
        Assert.Throws<GameProcessSelectionException>(() =>
            ExactProcessSelection.SelectExactlyOne([7, 8]));
    }

    private static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null && !File.Exists(Path.Combine(current.FullName, "DragonSword.Companion.sln")))
        {
            current = current.Parent;
        }

        return current?.FullName
            ?? throw new DirectoryNotFoundException("Could not locate the repository root.");
    }

    private static bool IsBuildOutput(string path) =>
        path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
        path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase);
}
