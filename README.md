# blatant ffmpeg wrapper

A Windows desktop app for FFmpeg conversions, link downloads, and FFprobe inspection.

## Download

Download and run the EXE on Windows x64. First launch needs internet access to fetch FFmpeg, FFprobe, yt-dlp, gallery-dl, and Deno. Local conversion works offline after setup. [Latest release](https://github.com/stefanods29/blatant-ffmpeg-wrapper-and-downloader/releases/latest)

## What it does

- Under **Convert**, choose Video, Audio, Images, Subtitles, or Data and other. Add a file, pick an output format, and save. The app remembers your last save folder. Drop in multiple files to open the batch queue.
- **Download** from one or more links. Choose an output format per link or apply one to the queue.
- **Tools** runs FFmpeg and FFprobe commands, inspects media, and lists the formats, codecs, and filters in the active FFmpeg build.
- **Layouts** saves docked panel arrangements. **Appearance** changes colors, fonts, and spacing.

Change the interface language under **Tools → Language**, then reopen the app.

## Build

Use the .NET 10 SDK on Windows. Run `dotnet run` for development. Build the release with the `Public` profile.

```powershell
dotnet publish -c Release -p:PublishProfile=Public
```

The EXE is in `dist\public-win-x64`. To build for offline first launch, put the media binaries, FFmpeg DLLs and presets, and license files in `tools` and use the `Standalone` profile. [Tool sources and licenses](THIRD-PARTY.md)
