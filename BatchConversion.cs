using System.ComponentModel;
using System.IO;
using System.Text.RegularExpressions;

namespace FFmpegStudio;

internal sealed record BatchRequest(string Source, MediaProfile Profile);

internal enum BatchState { Ready, Running, Complete, Failed, Canceled }

internal sealed record BatchUpdate(int Index, BatchState State, string? Output = null, string? Error = null);

internal sealed record BatchResult(int Succeeded, int Failed);

internal static class BatchConversion
{
    internal static async Task<BatchResult> RunAsync(string executable, IReadOnlyList<BatchRequest> requests,
        string? outputFolder, Action<BatchUpdate> onUpdate, Action<string> log, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var destination = outputFolder is null ? null : ValidateOutputFolder(outputFolder);
        int succeeded = 0;
        int failed = 0;

        for (int index = 0; index < requests.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var request = requests[index];
            onUpdate(new(index, BatchState.Running));

            string output;
            try
            {
                output = await ConvertAsync(executable, request, destination, log, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                onUpdate(new(index, BatchState.Canceled));
                throw;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or Win32Exception
                or ArgumentException or InvalidOperationException or NotSupportedException)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    onUpdate(new(index, BatchState.Canceled));
                    cancellationToken.ThrowIfCancellationRequested();
                }

                failed++;
                onUpdate(new(index, BatchState.Failed, Error: exception.Message));
                log($"Conversion failed for {request.Source}: {exception.Message}");
                continue;
            }

            succeeded++;
            onUpdate(new(index, BatchState.Complete, Output: output));
            log($"Saved {output}");
        }

        return new(succeeded, failed);
    }

    private static string ValidateOutputFolder(string folder)
    {
        var path = Path.GetFullPath(folder);
        if (!Directory.Exists(path))
            throw new DirectoryNotFoundException($"The batch output folder does not exist: {path}");

        using var writeCheck = new FileStream(Path.Combine(path, $".ffmpegstudio-{Guid.NewGuid():N}.tmp"),
            FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 1, FileOptions.DeleteOnClose);
        return path;
    }

    private static async Task<string> ConvertAsync(string executable, BatchRequest request, string? outputFolder,
        Action<string> log, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var source = Path.GetFullPath(request.Source);
        var folder = outputFolder ?? Path.GetDirectoryName(source)
            ?? throw new InvalidOperationException("Choose a source file with a containing folder.");
        var stem = Path.GetFileNameWithoutExtension(source);
        if (stem.Length == 0) stem = Path.GetFileName(source);
        if (stem.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("The source requires a valid file name.");

        var extension = request.Profile.Extension;
        if (extension.Length is 0 or > 16 || !extension.All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("Choose a format with a valid output extension.");

        using var sourceGuard = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read);
        var temporaryPath = Path.Combine(folder, $".ffmpegstudio-{Guid.NewGuid():N}.{extension}");
        bool ownsTemporary = false;
        try
        {
            // Keep the temporary file open so it cannot be replaced while FFmpeg writes.
            using (var temporaryOutput = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite))
            {
                ownsTemporary = true;
                var result = await EncodeAsync(executable, source, request.Profile, temporaryPath, log, cancellationToken)
                    .ConfigureAwait(false);
                if (result.ExitCode != 0)
                    throw new InvalidOperationException($"FFmpeg exited with code {result.ExitCode}. See Activity Log for details.");
                if (temporaryOutput.Length == 0)
                    throw new IOException("FFmpeg produced an empty output file.");
            }

            var output = Publish(temporaryPath, folder, stem, extension, cancellationToken);
            ownsTemporary = false;
            return output;
        }
        finally
        {
            if (ownsTemporary)
            {
                try { File.Delete(temporaryPath); }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    log($"Could not remove temporary file {temporaryPath}: {exception.Message}");
                }
            }
        }
    }

    private static async Task<ProcessResult> EncodeAsync(string executable, string source, MediaProfile profile,
        string temporaryPath, Action<string> log, CancellationToken cancellationToken)
    {
        // Read %03d in a filename literally so FFmpeg does not open a numbered sibling.
        bool useLiteralPattern = Regex.IsMatch(source, "%[0-9]*d", RegexOptions.CultureInvariant);
        bool patternOptionRejected = false;
        var result = await RunFfmpegAsync(useLiteralPattern).ConfigureAwait(false);
        if (useLiteralPattern && result.ExitCode != 0 && patternOptionRejected)
            return await RunFfmpegAsync(false).ConfigureAwait(false);
        return result;

        Task<ProcessResult> RunFfmpegAsync(bool literalPattern)
        {
            List<string> arguments = ["-hide_banner", "-nostdin", "-nostats", "-y"];
            if (literalPattern) arguments.AddRange(["-pattern_type", "none"]);
            arguments.AddRange(["-i", source, .. profile.OutputOptions(), temporaryPath]);
            log($"> {MediaProcess.DisplayCommand(executable, arguments)}");
            return MediaProcess.RunAsync(new(executable, arguments), log, line =>
            {
                if (literalPattern && line.Contains("Option pattern_type not found", StringComparison.Ordinal))
                    patternOptionRejected = true;
                log(line);
            }, cancellationToken);
        }
    }

    private static string Publish(string temporaryPath, string folder, string stem, string extension,
        CancellationToken cancellationToken)
    {
        const int maxFileNameLength = 255;
        const int fileExists = 80;
        const int alreadyExists = 183;

        for (int number = 1; ; number++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string suffix = number == 1 ? $"-converted.{extension}" : $"-converted-{number}.{extension}";
            int stemLength = Math.Min(stem.Length, maxFileNameLength - suffix.Length);
            if (stemLength < stem.Length && char.IsHighSurrogate(stem[stemLength - 1])) stemLength--;
            string output = Path.Combine(folder, stem[..stemLength] + suffix);
            if (File.Exists(output) || Directory.Exists(output)) continue;

            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                File.Move(temporaryPath, output, overwrite: false);
                return output;
            }
            catch (IOException exception) when ((exception.HResult & 0xffff) is fileExists or alreadyExists)
            {
            }
        }
    }
}
