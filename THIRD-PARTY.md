# blatant ffmpeg wrapper dependencies

The GitHub release fetches the media tools directly from their publishers and runs them as separate processes. The local `Standalone` profile embeds the files supplied in `tools`. Keep the publisher license files under `tools\notices` when building with that profile.

- **FFmpeg and FFprobe 8.1** from Gyan’s full shared Windows x64 build, licensed GPLv3. The bundled publisher README lists the build configuration and upstream commit `9047fa1b08`. [Gyan’s 8.1 release](https://github.com/GyanD/codexffmpeg/releases/tag/8.1) · [FFmpeg source at the build commit](https://github.com/FFmpeg/FFmpeg/commit/9047fa1b08)
- **yt-dlp 2026.11.23** from the official Windows x64 release. The project is under the Unlicense and the bundled Windows executable has additional third-party license terms. [Release and source](https://github.com/yt-dlp/yt-dlp/releases/tag/2026.11.23) · [Licensing details](https://github.com/yt-dlp/yt-dlp/blob/2026.11.23/README.md#license)
- **gallery-dl 1.32.21** from the official Windows release, licensed GPL-2.0. [Release and source](https://codeberg.org/mikf/gallery-dl/releases/tag/v1.32.21)
- **Deno 2.9.8** from the official Windows x64 build, distributed under the MIT license and third-party notices. [Release and source](https://github.com/denoland/deno/releases/tag/v2.9.8)
- **AvalonDock 5.1.0** provides panel docking and layout serialization under the Microsoft Public License. [Release and source](https://github.com/Dirkster99/AvalonDock/releases/tag/v5.1.0) · [Bundled license](ThirdParty/AvalonDock-LICENSE.txt)
- **.NET and WPF** provide the runtime and user interface under the MIT license. Their notices are included in the executable. [.NET runtime source](https://github.com/dotnet/runtime) · [WPF source](https://github.com/dotnet/wpf)
