# PowerCleaner

A small offline antivirus and cleanup tool for Windows. I wanted something simple that runs without internet, doesn't collect anything and doesn't need extra libraries, so this is my take on it.

It's still a beta (0.3.0-beta-20261229), so expect some rough edges.

## What it does

- Full system scan or just one folder
- Checks what starts with Windows
- Watches a folder for new suspicious files
- Quarantine, with restore if it got something wrong
- Cleans temp files
- Shows a quick "system health" score
- Dark and light theme

The interface is in Russian for now (the installer also speaks English).

## Running it

You need 64-bit Windows 7 SP1, 8.1 or 10 and .NET Framework 4.x (Windows 7 doesn't ship with it).

To build, just run `build.bat`. It uses the C# compiler that comes with .NET, so there's nothing else to install.

## Heads up

This is not a replacement for Windows Defender or any real antivirus. The detection is pretty basic: hashes and a few heuristics. It can flag clean files and miss bad ones, so check the path before you quarantine anything.

Found a bug? Open an issue.

## License

MIT

Made by X-TRERA

## Credits

Built by X-TRERA with help from Claude, an AI model by Anthropic, which wrote much of the code and docs.

Co-authored-by: Claude <noreply@anthropic.com>
