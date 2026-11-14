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

    internal static string DisplayCommand(string executable, IEnumerable<string> args) =>
        string.Join(' ', args.Prepend(executable).Select(QuoteArgument));

    private static string QuoteArgument(string argument)
    {
        if (argument.Length > 0 && !argument.Any(character => IsSeparator(character) || character == '"'))
        {
            return argument;
        }

        var result = new StringBuilder().Append('"');
        var slashes = 0;
        foreach (var character in argument)
        {
            if (character == '\\')
            {
                slashes++;
                continue;
            }

            if (character == '"')
            {
                result.Append('\\', slashes * 2 + 1);
            }
            else
            {
                result.Append('\\', slashes);
            }

            result.Append(character);
            slashes = 0;
        }

        return result.Append('\\', slashes * 2).Append('"').ToString();
    }

    internal static IReadOnlyList<string> ParseArguments(string text)
    {
        var arguments = new List<string>();
        var index = 0;
        while (index < text.Length)
        {
            if (IsSeparator(text[index]))
            {
                index++;
                continue;
            }

            var argument = new StringBuilder();
            var quoted = false;
            while (index < text.Length && (quoted || !IsSeparator(text[index])))
            {
                var start = index;
                while (index < text.Length && text[index] == '\\') index++;
                var slashes = index - start;

                if (index == text.Length || text[index] != '"')
                {
                    argument.Append('\\', slashes);
                    if (index < text.Length && (quoted || !IsSeparator(text[index])))
                    {
                        argument.Append(text[index++]);
                    }

                    continue;
                }

                argument.Append('\\', slashes / 2);
                index++;
                if (slashes % 2 != 0)
                {
                    argument.Append('"');
                }
                else if (quoted && index < text.Length && text[index] == '"')
                {
                    argument.Append('"');
                    index++;
                }
                else
                {
                    quoted = !quoted;
                }
            }

            if (quoted) throw new FormatException("An argument has an unclosed double quote.");
            arguments.Add(argument.ToString());
        }

        return arguments;
    }

    private static bool IsSeparator(char character) => character is ' ' or '\t' or '\r' or '\n';

}
