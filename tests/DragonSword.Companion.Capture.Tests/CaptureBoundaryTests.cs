using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using DragonSword.Companion.Capture.Contracts;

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
    public void Phase_zero_capture_contains_no_native_entry_points_or_write_primitives()
    {
        var assembly = typeof(IAccountCaptureReader).Assembly;
        var methods = assembly.GetTypes()
            .SelectMany(type => type.GetMethods(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Static |
                BindingFlags.Instance));

        Assert.DoesNotContain(methods, method => method.GetCustomAttribute<DllImportAttribute>() is not null);
        Assert.DoesNotContain(methods, method => method.GetCustomAttribute<LibraryImportAttribute>() is not null);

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
