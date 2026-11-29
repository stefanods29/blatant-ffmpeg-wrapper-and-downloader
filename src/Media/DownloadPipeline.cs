using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static FFmpegStudio.Localization.AppLanguage;

namespace FFmpegStudio;

internal sealed record DownloadRequest(Uri Link, DownloadKind Kind, MediaProfile Profile,
    string? CustomExtension = null, string? CustomArguments = null);

internal static class DownloadPipeline
{
    internal static async Task<IReadOnlyList<string>> RunAsync(string? executable, DownloadRequest request,
        string destination, Action<string> log, Action<int, int>? onSaved, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        destination = ValidateDestination(destination);
        var saved = new List<string>();
        try
        {
            await FetchAndSaveAsync(executable, request, destination, saved, log, onSaved, cancellationToken);
        }
        catch (Exception exception) when (IsDownloadFailure(exception))
        {
            cancellationToken.ThrowIfCancellationRequested();
            string error = RedactLinkSecrets(exception.Message, request.Link);
            if (saved.Count > 0) error = $"{SavedCount(saved.Count)} before the download failed. {error}";
            throw new InvalidOperationException(error, exception);
        }

        return saved;
    }

    internal static async Task<BatchResult> RunBatchAsync(string? executable, IReadOnlyList<DownloadRequest> requests,
        string destination, Action<BatchUpdate> onUpdate, Action<string> log, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        destination = ValidateDestination(destination);
        int succeeded = 0;
        int failed = 0;

        for (int index = 0; index < requests.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var request = requests[index];
            var saved = new List<string>();
            onUpdate(new(index, BatchState.Running));

            try
            {
                await FetchAndSaveAsync(executable, request, destination, saved, log, null, cancellationToken);
            }
            catch (Exception exception) when (IsDownloadFailure(exception))
            {
                var output = DescribeOutput(saved);
                if (cancellationToken.IsCancellationRequested)
                {
                    onUpdate(new(index, BatchState.Canceled, Output: output));
                    cancellationToken.ThrowIfCancellationRequested();
                }

                string error = RedactLinkSecrets(exception.Message, request.Link);
                failed++;
                onUpdate(new(index, BatchState.Failed, output, error));
                log($"Download {index + 1} failed: {error}");
                continue;
            }

            succeeded++;
            onUpdate(new(index, BatchState.Complete, Output: DescribeOutput(saved)));
        }

        return new(succeeded, failed);
    }

    private static string ValidateDestination(string destination)
    {
        if (!Directory.Exists(destination))
            throw new DirectoryNotFoundException("Choose an existing save folder.");

        var path = Path.GetFullPath(destination);
        using var writeCheck = new FileStream(Path.Combine(path, $".ffmpegstudio-{Guid.NewGuid():N}.tmp"),
            FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 1, FileOptions.DeleteOnClose);
        return path;
    }

    private static async Task FetchAndSaveAsync(string? executable, DownloadRequest request, string destination,
        List<string> saved, Action<string> log, Action<int, int>? onSaved, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        bool keepOriginal = MediaProfiles.KeepsOriginal(request.Profile);
        if (!keepOriginal && string.IsNullOrWhiteSpace(executable))
            throw new FileNotFoundException(Format("{0} was not found. Set its location under Tools.", "ffmpeg"));

        string extension = request.Profile.Extension;
        List<string> options = [.. request.Profile.OutputOptions()];
        if (MediaProfiles.IsCustom(request.Profile))
        {
            extension = request.CustomExtension?.Trim().TrimStart('.') ?? "";
            if (request.Kind == DownloadKind.Image) options.AddRange(["-frames:v", "1"]);
            if (request.Kind == DownloadKind.Audio) options.Add("-vn");
            options.AddRange(MediaProcess.ParseArguments(request.CustomArguments ?? ""));
        }
        if (!keepOriginal && (extension.Length is 0 or > 16 || !extension.All(char.IsAsciiLetterOrDigit)))
            throw new InvalidOperationException("Enter an output extension such as mp4, png, or flac.");

        // Stage on the destination volume so the final move is atomic.
        var scratch = Path.Combine(destination, $".ffmpegstudio-{Guid.NewGuid():N}");
        Directory.CreateDirectory(scratch);
        try
        {
            void Report(string line) => log(RedactLinkSecrets(line, request.Link));
            var files = await MediaDownload.FetchAsync(request.Link, request.Kind, Path.Combine(scratch, "source"),
                executable, Report, cancellationToken, allowCrossKind: !keepOriginal);

            foreach (var source in files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string actualExtension = keepOriginal ? Path.GetExtension(source) : $".{extension}";
                var staged = source;
                if (!keepOriginal)
                {
                    staged = Path.Combine(scratch, $"encoded.{extension}");
                    Report($"Encoding {Path.GetFileName(source)} as {actualExtension} with FFmpeg…");
                    var result = await EncodeAsync(executable!, source, options, staged, Report, cancellationToken);
                    if (result.ExitCode != 0)
                        throw new InvalidOperationException(Format("{0} exited with code {1}. See Activity for details.", "FFmpeg", result.ExitCode));
                }

                if (!File.Exists(staged) || new FileInfo(staged).Length == 0)
                    throw new IOException("The download produced no usable output file.");

                var output = Publish(staged, destination, Path.GetFileNameWithoutExtension(source), actualExtension, cancellationToken);
                saved.Add(output);
                Report($"Saved {output}");
                onSaved?.Invoke(saved.Count, files.Count);
            }
        }
        finally
        {
            try { Directory.Delete(scratch, recursive: true); }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                log($"Could not remove the temporary directory {scratch}: {exception.Message}");
            }
        }
    }

    private static async Task<ProcessResult> EncodeAsync(string executable, string source, IReadOnlyList<string> options,
        string staged, Action<string> log, CancellationToken cancellationToken)
    {
        // Read %03d in a filename literally so FFmpeg does not open a numbered sibling.
        bool useLiteralPattern = Regex.IsMatch(source, "%[0-9]*d", RegexOptions.CultureInvariant);
        bool patternOptionRejected = false;
        var result = await RunFfmpegAsync(useLiteralPattern).ConfigureAwait(false);
        if (result.ExitCode != 0 && patternOptionRejected)
            return await RunFfmpegAsync(false).ConfigureAwait(false);
        return result;

        Task<ProcessResult> RunFfmpegAsync(bool literalPattern)
        {
            List<string> arguments = ["-hide_banner", "-nostdin", "-n"];
            if (literalPattern) arguments.AddRange(["-pattern_type", "none"]);
            arguments.AddRange(["-i", source, .. options, staged]);
            return MediaProcess.RunAsync(new(executable, arguments), log, line =>
            {
                if (literalPattern && line.Contains("Option pattern_type not found", StringComparison.Ordinal))
                    patternOptionRejected = true;
                log(line);
            }, cancellationToken);
        }
    }

    private static string Publish(string staged, string destination, string stem, string extension,
        CancellationToken cancellationToken)
    {
        const int fileExists = 80;
        const int alreadyExists = 183;

        stem = string.Concat(stem.EnumerateRunes().Take(110)).TrimEnd('.', ' ');
        if (stem.Length == 0) stem = "media";
        for (int copy = 1; ; copy++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var name = copy == 1 ? stem : $"{stem} ({copy})";
            var output = Path.Combine(destination, name + extension);
            if (File.Exists(output) || Directory.Exists(output)) continue;

            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                File.Move(staged, output, overwrite: false);
                return output;
            }
            catch (IOException exception) when ((exception.HResult & 0xffff) is fileExists or alreadyExists
                || File.Exists(output) || Directory.Exists(output))
            {
            }
        }
    }

    private static bool IsDownloadFailure(Exception exception) => exception is IOException or UnauthorizedAccessException
        or Win32Exception or HttpRequestException or InvalidDataException or JsonException or ArgumentException
        or FormatException or InvalidOperationException or NotSupportedException or OperationCanceledException;

    private static string? DescribeOutput(IReadOnlyList<string> saved) => saved.Count switch
    {
        0 => null,
        1 => saved[0],
        _ => SavedCount(saved.Count)
    };

    private static string SavedCount(int count) => count == 1 ? "1 file saved" : $"{count} files saved";

    private static string RedactLinkSecrets(string message, Uri link)
    {
        if (!link.IsAbsoluteUri) return message;
        if (link.Query.Length > 1) message = message.Replace(link.Query, "?[redacted]", StringComparison.Ordinal);
        if (link.Fragment.Length > 1) message = message.Replace(link.Fragment, "#[redacted]", StringComparison.Ordinal);
        return message;
    }
}
