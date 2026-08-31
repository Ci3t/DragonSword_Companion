using System.Reflection;
using System.Runtime.InteropServices;
using DragonSword.Companion.Core.Calculation;
using DragonSword.Companion.Desktop.ViewModels;

namespace DragonSword.Companion.Ui.Tests;

public sealed class UiShellBoundaryTests
{
    [Fact]
    public void Desktop_shell_has_no_native_imports_or_network_runtime_dependency()
    {
        var assembly = typeof(MainWindowViewModel).Assembly;
        var nativeImports = assembly.GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance))
            .Where(method => method.GetCustomAttribute<DllImportAttribute>() is not null)
            .ToArray();
        var references = assembly.GetReferencedAssemblies().Select(reference => reference.Name).ToArray();

        Assert.Empty(nativeImports);
        Assert.DoesNotContain("System.Net.Http", references);
        Assert.DoesNotContain(references, name => name?.Contains("WebView", StringComparison.OrdinalIgnoreCase) == true);
        Assert.DoesNotContain(references, name => name?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true);
    }

    [Fact]
    public void Shell_inherits_the_fail_closed_native_oracle_decision()
    {
        Assert.Equal(NativeOracleDecisionV1.Rejected, NativeOraclePolicyV1.Current.Decision);
        Assert.Contains("pure-csharp-calculation", NativeOraclePolicyV1.Current.FallbackArchitecture, StringComparison.Ordinal);
    }
}
