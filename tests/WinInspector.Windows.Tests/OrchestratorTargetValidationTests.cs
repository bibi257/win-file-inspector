using WinInspector.Cli;
using WinInspector.Core.Cli;
using Xunit;

namespace WinInspector.Windows.Tests;

public sealed class OrchestratorTargetValidationTests
{
    // UNC paths are rejected by ValidateLocalPath before any I/O, so this target fails validation without touching the network.
    private static readonly string[] FailingTargets = [@"\\server\share\folder"];
    private static readonly string[] NoExcludes = [];

    [Fact]
    public void AppsModeDoesNotCountTargetValidationFailures()
    {
        var errors = Execute("Apps");
        Assert.DoesNotContain("ValidateTarget", errors);
    }

    [Fact]
    public void FilesModeReportsTargetValidationFailures()
    {
        var errors = Execute("Files");
        Assert.Contains("ValidateTarget", errors);
    }

    // Runs one inspection into a fresh temp output folder and returns the text of its errors CSV.
    private static string Execute(string mode)
    {
        var output = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            var options = new CliOptions(mode, FailingTargets, NoExcludes, output);
            var result = Orchestrator.Execute(options, CancellationToken.None, null);
            var errorFile = Assert.Single(Directory.GetFiles(result.RunDirectory, "errors_*.csv"));
            return File.ReadAllText(errorFile);
        }
        finally
        {
            if (Directory.Exists(output)) Directory.Delete(output, true);
        }
    }
}
