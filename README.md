# blatant ffmpeg wrapper

A Windows desktop app for FFmpeg conversions, link downloads, and FFprobe inspection.

## Download

Download and run the EXE on Windows x64. First launch needs internet access to fetch FFmpeg, FFprobe, yt-dlp, gallery-dl, and Deno. Local conversion works offline after setup. [Latest release](https://github.com/stefanods29/blatant-ffmpeg-wrapper-and-downloader/releases/latest)

## What it does

- **Convert** video, audio, and images. Drop in multiple files and choose formats individually or for the whole queue.
- **Download** from one or more links. Choose an output format per link or apply one to the queue.
- **Tools** runs FFmpeg and FFprobe commands, inspects media, and shows available codecs and filters.
- **Layouts** saves docked panel arrangements. **Appearance** changes colors, fonts, and spacing.

## Build

Use the .NET 10 SDK on Windows. Run `dotnet run` for development. Build the release with the `Public` profile.

```powershell
dotnet publish -c Release -p:PublishProfile=Public
```

The EXE is in `dist\public-win-x64`. To build for offline first launch, put the media binaries, FFmpeg DLLs and presets, and license files in `tools` and use the `Standalone` profile. [Tool sources and licenses](THIRD-PARTY.md)
