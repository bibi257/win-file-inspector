namespace WinInspector.Core.Cli;

/// <summary>
/// Rules for the argument file that carries the arguments to an elevated child process.
/// The file is named wininspector-args-&lt;32 hex digits&gt;.txt and its first line repeats those digits.
/// The check does not depend on the location (the elevated account may have another TEMP folder), so the
/// name and the matching first line are what identify the file.
/// </summary>
public static class ArgumentsFile
{
    public const string Prefix = "wininspector-args-";
    public const string Extension = ".txt";
    public const int IdLength = 32;
    public const int MaxBytes = 64 * 1024;

    /// <summary>True when the file name has the argument-file form (prefix, 32 hex digits, extension).</summary>
    public static bool IsArgumentsFileName(string fileName) => TryGetId(fileName, out _);

    /// <summary>
    /// Parses the lines of an argument file. The first line must be the identifier from the file name;
    /// the rest are the arguments, one per line.
    /// </summary>
    /// <exception cref="InvalidOperationException">The name, the identifier line, or the size is not acceptable.</exception>
    public static string[] Parse(string fileName, IReadOnlyList<string> lines)
    {
        if (!TryGetId(fileName, out var id))
            throw new InvalidOperationException("ArgumentsFile は wininspector-args- で始まる引数ファイルに限ります");
        if (lines.Count == 0 || !string.Equals(lines[0].Trim(), id, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("引数ファイルの識別子が一致しません");
        var size = 0L;
        foreach (var line in lines) size += line.Length;
        if (size > MaxBytes) throw new InvalidOperationException("引数ファイルが大きすぎます");
        return lines.Skip(1).ToArray();
    }

    private static bool TryGetId(string fileName, out string id)
    {
        id = string.Empty;
        if (fileName.Length != Prefix.Length + IdLength + Extension.Length) return false;
        if (!fileName.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)) return false;
        if (!fileName.EndsWith(Extension, StringComparison.OrdinalIgnoreCase)) return false;
        var body = fileName[Prefix.Length..^Extension.Length];
        if (!body.All(Uri.IsHexDigit)) return false;
        id = body.ToLowerInvariant();
        return true;
    }
}
