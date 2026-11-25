using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace FFmpegStudio;

internal sealed class DockLayouts
{
    private const int CurrentVersion = 1;
    private const int MaxNameLength = 70;
    private const int MaxSnapshotBytes = 2 * 1024 * 1024;
    private const int MaxStoreBytes = 32 * 1024 * 1024;
    private const int MaxElementDepth = 128;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        AllowDuplicateProperties = false,
        WriteIndented = true
    };

    private readonly Dictionary<string, Snapshot> layouts = new(StringComparer.OrdinalIgnoreCase);
    private string? active;
    private string? working;

    internal IReadOnlyList<string> Names => layouts.Keys.Order(StringComparer.OrdinalIgnoreCase).ToArray();
    internal bool Arranging { get; set; }

    internal string? Active
    {
        get => active;
        set
        {
            if (value is null) active = null;
            else if (layouts.TryGetValue(value.Trim(), out var snapshot)) active = snapshot.Name;
            else throw new ArgumentException($"No saved layout is named '{value.Trim()}'.", nameof(value));
        }
    }

    internal string? Working
    {
        get => working;
        set
        {
            if (value == working) return;
            if (value is not null) ValidateSnapshot(value, "The working layout");
            working = value;
        }
    }

    internal string? Read(string name) => layouts.TryGetValue(name.Trim(), out var snapshot) ? snapshot.Xml : null;

    internal void Set(string name, string layout)
    {
        string cleanName = ValidateName(name);
        ValidateSnapshot(layout, $"Layout '{cleanName}'");
        if (layouts.TryGetValue(cleanName, out var existing)) cleanName = existing.Name;
        layouts[cleanName] = new Snapshot(cleanName, layout);
    }

    internal bool Delete(string name)
    {
        if (!layouts.Remove(name.Trim(), out var removed)) return false;
        if (removed.Name == active) active = null;
        return true;
    }

    internal static DockLayouts Load(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            ValidateStoreLength(stream.Length);
            var document = JsonSerializer.Deserialize<Document>(stream, JsonOptions)
                ?? throw new InvalidDataException("The layout file is empty.");
            if (document.Version != CurrentVersion)
                throw new InvalidDataException($"Layout file version {document.Version} is unsupported. This app reads version {CurrentVersion}.");
            if (document.Layouts is null) throw new InvalidDataException("The layout file has no list of saved layouts.");

            var result = new DockLayouts { Arranging = document.Arranging, Working = document.Working };
            foreach (var snapshot in document.Layouts)
            {
                if (snapshot is null) throw new InvalidDataException("The layout file contains an empty saved layout.");
                string name = ValidateName(snapshot.Name);
                if (result.layouts.ContainsKey(name))
                    throw new InvalidDataException($"The layout file contains more than one layout named '{name}'.");
                ValidateSnapshot(snapshot.Xml, $"Layout '{name}'");
                result.layouts.Add(name, new Snapshot(name, snapshot.Xml));
            }
            result.Active = document.Active;
            return result;
        }
        catch (FileNotFoundException) { return new DockLayouts(); }
        catch (DirectoryNotFoundException) { return new DockLayouts(); }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The layout file does not contain valid layout settings.", exception);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidDataException($"The layout file contains invalid settings. {exception.Message}", exception);
        }
    }

    internal void Save(string path)
    {
        string destination = Path.GetFullPath(path);
        string folder = Path.GetDirectoryName(destination)
            ?? throw new ArgumentException("Choose a file for the layout settings.", nameof(path));
        Directory.CreateDirectory(folder);
        string temporaryPath = Path.Combine(folder, $".dock-layouts-{Guid.NewGuid():N}.tmp");
        var document = new Document(CurrentVersion, Arranging, Active, Working, Names.Select(name => layouts[name]).ToArray());
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, document, JsonOptions);
                ValidateStoreLength(stream.Length);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporaryPath, destination, overwrite: true);
        }
        finally
        {
            try { File.Delete(temporaryPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static string ValidateName(string? name)
    {
        string cleanName = name?.Trim() ?? "";
        if (cleanName.Length is 0 or > MaxNameLength || cleanName.Any(char.IsControl))
            throw new ArgumentException($"Enter a layout name with 1 to {MaxNameLength} characters and no control characters.", nameof(name));
        return cleanName;
    }

    private static void ValidateSnapshot(string? xml, string description)
    {
        if (string.IsNullOrWhiteSpace(xml)) throw new InvalidDataException($"{description} is empty.");
        if (xml.Length > MaxSnapshotBytes || Encoding.UTF8.GetByteCount(xml) > MaxSnapshotBytes)
            throw new InvalidDataException($"{description} is larger than 2 MB.");

        using var text = new StringReader(xml);
        using var reader = XmlReader.Create(text, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = MaxSnapshotBytes
        });
        try
        {
            while (reader.Read())
            {
                if (reader.Depth > MaxElementDepth)
                    throw new InvalidDataException($"{description} contains too many nested elements.");
            }
        }
        catch (XmlException exception)
        {
            throw new InvalidDataException($"{description} is not valid layout XML. {exception.Message}", exception);
        }
    }

    private static void ValidateStoreLength(long bytes)
    {
        if (bytes > MaxStoreBytes) throw new InvalidDataException("The saved layouts exceed the 32 MB limit.");
    }

    private sealed record Document(int Version, bool Arranging, string? Active, string? Working, Snapshot[] Layouts);
    private sealed record Snapshot(string Name, string Xml);
}
