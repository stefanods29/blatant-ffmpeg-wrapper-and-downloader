using System.Diagnostics;
using System.IO;
using System.Text;

namespace FFmpegStudio;

internal sealed record ProcessRequest(
    string Executable,
    IReadOnlyList<string> Arguments,
    string? WorkingDirectory = null,
    string? StandardInputFile = null,
    string? StandardOutputFile = null,
    ProcessInput? Input = null);

internal sealed record ProcessResult(int ExitCode);

internal static class MediaProcess
{
    private static readonly Encoding Utf8 = new UTF8Encoding(false);

    internal static string? FindExecutable(string tool, string overridePath)
    {
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            return ExistingFile(overridePath.Trim().Trim('"'));
        }

        var fileName = Path.HasExtension(tool) ? tool : tool + ".exe";
#if PUBLIC_RELEASE
        if (MediaToolSetup.IsInstalled && ExistingFile(Path.Combine(MediaToolSetup.ToolDirectory, fileName)) is { } installed)
            return installed;
#endif
        if (ExistingFile(Path.Combine(AppContext.BaseDirectory, "tools", fileName)) is { } bundled)
            return bundled;

        var pathEntries = (Environment.GetEnvironmentVariable("PATH") ?? "")
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var entry in pathEntries)
        {
            var directory = Environment.ExpandEnvironmentVariables(entry.Trim('"'));
            if (directory.Length > 0 && ExistingFile(Path.Combine(directory, fileName)) is { } executable)
            {
                return executable;
            }
        }

        var applicationDirectory = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
        return ExistingFile(Path.Combine(AppContext.BaseDirectory, fileName))
            ?? ExistingFile(Path.Combine(applicationDirectory, fileName));
    }

    private static string? ExistingFile(string path) => File.Exists(path) ? Path.GetFullPath(path) : null;

}
