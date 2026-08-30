using System.Xml.Linq;
using DragonSword.Companion.Core.Accounts;

namespace DragonSword.Companion.Core.Tests;

public sealed class ArchitectureBoundaryTests
{
    private static readonly string[] ForbiddenCoreNamespaces =
    [
        "System.Windows",
        "System.Diagnostics.Process",
        "System.Net",
        "Microsoft.Data.Sqlite",
    ];

    [Fact]
    public void Core_has_no_package_or_project_dependencies()
    {
        var project = LoadProject("src", "DragonSword.Companion.Core", "DragonSword.Companion.Core.csproj");

        Assert.Empty(project.Descendants("PackageReference"));
        Assert.Empty(project.Descendants("ProjectReference"));
        Assert.Equal("net8.0", project.Descendants("TargetFramework").Single().Value);
    }

    [Fact]
    public void Core_source_has_no_forbidden_runtime_namespaces()
    {
        var root = RepositoryPath.FindRoot();
        var coreRoot = Path.Combine(root, "src", "DragonSword.Companion.Core");
        var source = Directory.EnumerateFiles(coreRoot, "*.cs", SearchOption.AllDirectories)
            .Where(path => !RepositoryPath.IsBuildOutput(path))
            .Select(File.ReadAllText)
            .ToList();

        foreach (var forbidden in ForbiddenCoreNamespaces)
        {
            Assert.DoesNotContain(source, text => text.Contains(forbidden, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Production_project_references_match_the_dependency_rule()
    {
        Assert.Equal([], ProjectReferences("DragonSword.Companion.Core"));
        Assert.Equal(["DragonSword.Companion.Core"], ProjectReferences("DragonSword.Companion.Capture"));
        Assert.Equal(["DragonSword.Companion.Core"], ProjectReferences("DragonSword.Companion.Storage"));
        Assert.Equal(
            [
                "DragonSword.Companion.Capture",
                "DragonSword.Companion.Core",
                "DragonSword.Companion.Storage",
            ],
            ProjectReferences("DragonSword.Companion.Desktop"));
    }

    [Fact]
    public void Core_compiled_assembly_does_not_reference_forbidden_frameworks()
    {
        var references = typeof(AccountSnapshotV1).Assembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .ToList();

        Assert.DoesNotContain(references, name => name.StartsWith("Presentation", StringComparison.Ordinal));
        Assert.DoesNotContain("WindowsBase", references);
        Assert.DoesNotContain("Microsoft.Data.Sqlite", references);
        Assert.DoesNotContain("System.Diagnostics.Process", references);
        Assert.DoesNotContain("System.Net.Http", references);
    }

    private static string[] ProjectReferences(string projectName)
    {
        var project = LoadProject("src", projectName, $"{projectName}.csproj");
        return project.Descendants("ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension(reference.Attribute("Include")!.Value))
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private static XDocument LoadProject(params string[] pathSegments)
    {
        var path = pathSegments.Aggregate(RepositoryPath.FindRoot(), Path.Combine);
        return XDocument.Load(path);
    }
}

internal static class RepositoryPath
{
    public static string FindRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null && !File.Exists(Path.Combine(current.FullName, "DragonSword.Companion.sln")))
        {
            current = current.Parent;
        }

        return current?.FullName
            ?? throw new DirectoryNotFoundException("Could not locate the repository root.");
    }

    public static bool IsBuildOutput(string path) =>
        path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
        path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase);
}
