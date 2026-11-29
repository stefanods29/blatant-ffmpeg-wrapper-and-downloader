using System.Diagnostics;
using System.IO;
using System.Text;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

internal sealed record ProcessRequest(
    string Executable,
    IReadOnlyList<string> Arguments,
    string? WorkingDirectory = null,
    string? StandardInputFile = null,
    string? StandardOutputFile = null,
    ProcessInput? Input = null);

internal sealed record ProcessResult(int ExitCode);

internal sealed class ProcessInput
{
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private StreamWriter? _writer;

    internal void Attach(StreamWriter writer) => Volatile.Write(ref _writer, writer);

    internal void Detach(StreamWriter writer) => Interlocked.CompareExchange(ref _writer, null, writer);

    internal async Task<bool> SendAsync(string text)
    {
        await _writeLock.WaitAsync().ConfigureAwait(false);
        try
        {
            var writer = Volatile.Read(ref _writer);
            if (writer is null) return false;

            await writer.WriteLineAsync(text).ConfigureAwait(false);
            await writer.FlushAsync().ConfigureAwait(false);
            return true;
        }
        catch (Exception exception) when (exception is IOException or ObjectDisposedException)
        {
            return false;
        }
        finally
        {
            _writeLock.Release();
        }
    }
}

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

            if (quoted) throw new FormatException(T("An argument has an unclosed double quote."));
            arguments.Add(argument.ToString());
        }

        return arguments;
    }

    private static bool IsSeparator(char character) => character is ' ' or '\t' or '\r' or '\n';

    internal static Task<ProcessResult> RunAsync(
        ProcessRequest request,
        Action<string>? onStdout,
        Action<string>? onStderr,
        CancellationToken cancellationToken) =>
        Task.Run(() => RunProcessAsync(request, onStdout, onStderr, cancellationToken), cancellationToken);

    private static async Task<ProcessResult> RunProcessAsync(
        ProcessRequest request,
        Action<string>? onStdout,
        Action<string>? onStderr,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var workingDirectory = string.IsNullOrWhiteSpace(request.WorkingDirectory)
            ? Environment.CurrentDirectory
            : Path.GetFullPath(request.WorkingDirectory);
        if (!Directory.Exists(workingDirectory))
        {
            throw new DirectoryNotFoundException($"Working directory does not exist: {workingDirectory}");
        }

        var inputPath = ResolveFile(request.StandardInputFile, workingDirectory);
        var outputPath = ResolveFile(request.StandardOutputFile, workingDirectory);
        if (inputPath is not null && string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
        {
            throw new IOException("Choose a different file for standard output.");
        }

        await using var inputFile = inputPath is null ? null : new FileStream(
            inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.Asynchronous);
        await using var outputFile = outputPath is null ? null : new FileStream(
            outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.Read, 65536, FileOptions.Asynchronous);

        var startInfo = new ProcessStartInfo
        {
            FileName = request.Executable,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = Utf8,
            StandardOutputEncoding = Utf8,
            StandardErrorEncoding = Utf8
        };
        foreach (var argument in request.Arguments) startInfo.ArgumentList.Add(argument);

        cancellationToken.ThrowIfCancellationRequested();
        using var process = new Process { StartInfo = startInfo };
        if (!process.Start()) throw new InvalidOperationException($"Could not start {request.Executable}.");

        using var cancelProcess = cancellationToken.Register(() => TryStop(process));
        var stdin = process.StandardInput;
        stdin.NewLine = "\n";
        var interactiveInput = inputFile is null ? request.Input : null;
        interactiveInput?.Attach(stdin);

        try
        {
            // Drain both pipes so FFmpeg cannot block on a full buffer.
            var stdout = MonitorPipeAsync(process, () => outputFile is null
                ? ReadLinesAsync(process.StandardOutput, onStdout)
                : process.StandardOutput.BaseStream.CopyToAsync(outputFile, cancellationToken));
            var stderr = MonitorPipeAsync(process, () => ReadLinesAsync(process.StandardError, onStderr));
            var input = MonitorPipeAsync(process, () => inputFile is not null
                ? FeedInputAsync(stdin, inputFile, cancellationToken)
                : CloseNoninteractiveInput(stdin, interactiveInput));

            await Task.WhenAll(process.WaitForExitAsync(), stdout, stderr, input).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            return new ProcessResult(process.ExitCode);
        }
        finally
        {
            interactiveInput?.Detach(stdin);
            TryStop(process);
        }
    }

    private static string? ResolveFile(string? path, string workingDirectory) =>
        string.IsNullOrWhiteSpace(path) ? null : Path.GetFullPath(path, workingDirectory);

    private static async Task MonitorPipeAsync(Process process, Func<Task> work)
    {
        try
        {
            await work().ConfigureAwait(false);
        }
        catch
        {
            TryStop(process);
            throw;
        }
    }

    private static async Task ReadLinesAsync(StreamReader reader, Action<string>? onLine)
    {
        if (onLine is null)
        {
            await reader.BaseStream.CopyToAsync(Stream.Null).ConfigureAwait(false);
            return;
        }

        while (await reader.ReadLineAsync().ConfigureAwait(false) is { } line) onLine(line);
    }

    private static async Task FeedInputAsync(StreamWriter stdin, Stream input, CancellationToken cancellationToken)
    {
        const int brokenPipe = 109;
        const int noData = 232;
        const int pipeNotConnected = 233;
        var buffer = new byte[65536];
        try
        {
            int count;
            while ((count = await input.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
            {
                try
                {
                    await stdin.BaseStream.WriteAsync(buffer.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
                }
                catch (IOException exception) when ((exception.HResult & 0xFFFF) is brokenPipe or noData or pipeNotConnected)
                {
                    // The child can exit before reading all of stdin.
                    break;
                }
            }
        }
        finally
        {
            stdin.Close();
        }
    }

    private static Task CloseNoninteractiveInput(StreamWriter stdin, ProcessInput? interactiveInput)
    {
        if (interactiveInput is null) stdin.Close();
        return Task.CompletedTask;
    }

    private static void TryStop(Process process)
    {
        try
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
        }
    }
}
