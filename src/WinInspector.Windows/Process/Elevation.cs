using System.Diagnostics;
using WinInspector.Core.Cli;

namespace WinInspector.Windows.Process;

public static class Elevation
{
    /// <summary>
    /// Reads the arguments from an argument file. The location is not checked, because the elevated account may have
    /// another TEMP folder than the one that wrote the file. The name and the identifier line are checked instead (see
    /// <see cref="ArgumentsFile"/>). A file with the argument-file name is deleted whatever the outcome, so none is left behind.
    /// </summary>
    public static string[] ReadArguments(string path)
    {
        var full = Path.GetFullPath(path);
        var fileName = Path.GetFileName(full);
        var isArgumentsFile = ArgumentsFile.IsArgumentsFileName(fileName);
        try
        {
            if (!isArgumentsFile) throw new InvalidOperationException("ArgumentsFile は wininspector-args- で始まる引数ファイルに限ります");
            if (!File.Exists(full)) throw new InvalidOperationException("引数ファイルが見つかりません");
            if (new FileInfo(full).Length > ArgumentsFile.MaxBytes) throw new InvalidOperationException("引数ファイルが大きすぎます");
            return ArgumentsFile.Parse(fileName, File.ReadAllLines(full));
        }
        finally
        {
            if (isArgumentsFile) DeleteQuietly(full);
        }
    }

    /// <summary>
    /// Starts this executable elevated with the arguments passed through an argument file.
    /// waitForExit=true (the CLI path): waits, returns the child's exit code, and drops -Elevate from the arguments.
    /// waitForExit=false (the GUI path): returns 0 once the child has started. The argument file is kept, because the
    /// child reads and deletes it; it is deleted here only when the start fails.
    /// </summary>
    public static int Relaunch(string[] args, bool waitForExit = true)
    {
        if (args.Any(a => a.Contains('\r') || a.Contains('\n'))) throw new InvalidOperationException("改行を含む引数は指定できません");
        var id = Guid.NewGuid().ToString("N");
        var path = Path.Combine(Path.GetTempPath(), ArgumentsFile.Prefix + id + ArgumentsFile.Extension);
        var forwarded = waitForExit ? args.Where(a => !a.Equals("-Elevate", StringComparison.OrdinalIgnoreCase)).ToArray() : args;
        var info = new ProcessStartInfo{FileName=Environment.ProcessPath??throw new InvalidOperationException("実行ファイルのパスを取得できません"),Verb="runas",UseShellExecute=true};
        // The first line repeats the identifier in the file name; the child checks it (ArgumentsFile.Parse).
        using (var writer = new StreamWriter(path, false, new System.Text.UTF8Encoding(false)))
        {
            writer.WriteLine(id);
            foreach (var argument in forwarded) writer.WriteLine(argument);
        }
        info.Arguments = "-ArgumentsFile \"" + path.Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";
        var keepArgumentsFile = false;
        try
        {
            using var child = System.Diagnostics.Process.Start(info) ?? throw new InvalidOperationException("昇格プロセスを起動できません");
            if (!waitForExit) { keepArgumentsFile = true; return 0; }
            child.WaitForExit();
            return child.ExitCode;
        }
        catch (System.ComponentModel.Win32Exception ex) when (ex.NativeErrorCode == 1223) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("昇格プロセスを起動できません: " + ex.Message, ex); }
        finally { if (!keepArgumentsFile) DeleteQuietly(path); }
    }

    private static void DeleteQuietly(string path)
    {
        try
        {
            if (File.Exists(path)) new FileInfo(path).Delete();
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
