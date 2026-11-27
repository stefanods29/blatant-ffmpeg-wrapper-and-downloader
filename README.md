# blatant ffmpeg wrapper

blatant ffmpeg wrapper is a Windows desktop app for converting files with FFmpeg, inspecting media with FFprobe, and downloading media from links.

## Open the app

Download `blatant-ffmpeg-wrapper-win-x64.exe` and open it on Windows x64. The app includes .NET and downloads FFmpeg, FFprobe, yt-dlp, gallery-dl, and Deno from their publishers on first launch. Internet access is required during setup. Once the tools are cached, local conversion and inspection work offline. [Download the latest release](https://github.com/stefanods29/blatant-ffmpeg-wrapper-and-downloader/releases/latest)

Use **Tools** to select a different FFmpeg or FFprobe executable or to open third-party notices.

## Build from source

Open PowerShell in the project folder with the .NET 10 SDK installed. `dotnet run` starts the development build and discovers tools on `PATH`. To build the same one-EXE package as the GitHub release, run the `Public` profile. Find the executable in `dist\public-win-x64`.

```powershell
dotnet publish -c Release -p:PublishProfile=Public
```

To make a local build that works offline from first launch, place `ffmpeg.exe`, `ffprobe.exe`, and the DLLs from the FFmpeg build’s `bin` folder in `tools`. Copy the FFmpeg `.ffpreset` files into `tools\ffpresets`. Add `yt-dlp.exe`, `gallery-dl.exe`, `deno.exe`, and their notices, then run the `Standalone` profile. [Tool sources and licenses](THIRD-PARTY.md)

```powershell
dotnet publish -c Release -p:PublishProfile=Standalone
```

## Workspaces

- **Convert** starts with a local file. Choose **Video**, **Audio**, or **Image**, then select an output format. The app suggests a destination and uses the source extension to suggest a type when it recognizes one. Choose an audio format to extract sound from a video or an image format to save one frame. **More options** contains trimming, filters, overwrite, and the live command preview.
- **Download** starts with an HTTP or HTTPS link. Choose the media type, output format, and destination folder. Image galleries can produce multiple files. Downloads require a publicly accessible link and depend on the installed extractor and website. Use links you have permission to download.

### Batch conversion

Drop multiple files onto **Convert** or select them together with **Choose files**. Each row has its own output type and format. Use **Apply to all** to give every file the same type and format. Leave the output folder blank to save beside each source or browse to a shared folder. Click **Convert** to run the queue.

The queue shows each result separately. The app gives files unique names when needed, keeps completed outputs if you stop, and continues with the next file when one fails. You can retry unfinished and failed items from the same queue.

### Download from several links

Paste a list of links into **Download**, one per line or separated by spaces. The queue opens so you can choose the media type and output format for each link. Use **Apply to all** to set a shared format, choose the save folder, then click **Download** to run the queue. Use **Add links** in the queue to add more, or **Single link** to return to the original form.

Each link reports its own result. An unavailable link leaves the remaining downloads in the queue. Completed files keep their names, with a number added when a filename is already taken.

### Format choices and tools

Both workspaces show file formats by media type and check which built-in options are available in the selected FFmpeg build. Choose **Custom format** to use an extension and optional FFmpeg arguments. You can specify an output format explicitly with `-f` when the extension alone is ambiguous.

Open **Tools** for the other workspaces and tool locations.
- **Command editor** accepts FFmpeg and FFprobe arguments in their original order, including multiple inputs and outputs, filters, devices, and streams. Use Windows double quotes for arguments containing whitespace. Paste arguments alone or include an `ffmpeg` or `ffprobe` prefix. The editor passes arguments directly to the selected executable. Use the optional file fields for binary stdin and stdout. Use a new destination for stdout capture. Relative paths use the selected working directory. [FFmpeg options](https://ffmpeg.org/ffmpeg.html) · [FFprobe options](https://ffmpeg.org/ffprobe.html)
- **Media inspector** displays FFprobe JSON with container, stream, and chapter data.
- **FFmpeg reference** lists capabilities reported by your installed build. Try `encoder=libx264` or `filter=scale` in the detailed help field.
- **Appearance** applies changes immediately and saves them for the next launch. Choose a preset or edit individual palette colors with a color picker or six-digit hex values. Set the interface and command fonts, text size, density, and corner radius. Move and reorder navigation, resize or hide the command preview and activity panel, and control log wrapping, auto-scroll, page descriptions, the status bar, and the startup workspace. You can also remember the window size and position.

Use **Export** in Appearance to save your settings as a JSON profile. **Import** applies a saved profile. **Reset** restores the original appearance after confirmation. Profiles contain appearance settings and omit media paths, command history, and tool locations.

## Dockable layouts

Open **Layouts → Arrange panels** to move Navigation, Workspace, Command preview, and Activity independently. Drag a panel by its title or tab onto a docking guide to split or tab it with another panel. Drop it away from the docking guides to float it in its own window. Drag a divider to resize docked panels. The **Layouts** menu also offers keyboard-accessible commands to move panels to an edge, make them center tabs, float them, or reveal a missing panel.

Enter a name and choose **Save new** to keep a snapshot. Select another layout and choose **Apply** to switch, or use **Update** to replace the selected snapshot with the current arrangement. The app remembers the working arrangement separately and restores it on restart. **Return to classic** switches to Appearance’s placement settings. **Reset docking** rebuilds the working arrangement from those settings and keeps named snapshots.

**Activity** shows command output and errors. Use **Stop** for a running job. Stopping a conversion can leave an output file containing the portion already processed.

## Keyboard and accessibility

Use **Ctrl+1** through **Ctrl+6** to switch workspaces and **Ctrl+Enter** to run the current workspace’s primary action. **Ctrl+L** focuses the Layouts menu. Use **Ctrl+Shift+0** to reach the reset confirmation, even if your custom colors are hard to read. Use **Tab** and **Shift+Tab** to move through controls. Windows contrast themes override the app palette while enabled. The palette editor flags contrast issues in custom colors.

The layout keeps the main task in view and puts specialist controls behind labeled options. A persistent activity panel reports progress and gives you a place to diagnose errors. [Designing Interfaces](https://www.oreilly.com/library/view/designing-interfaces-3rd/9781492051954/) · [Nielsen Norman Group’s usability heuristics](https://www.nngroup.com/articles/ten-usability-heuristics/) · [Windows design guidance](https://learn.microsoft.com/en-us/windows/apps/design/guidelines-overview) · [WCAG2ICT desktop accessibility guidance](https://www.w3.org/TR/wcag2ict/)
