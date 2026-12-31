<img width="1280" height="640" alt="NewYear@1x" src="https://github.com/user-attachments/assets/acfaba82-0185-4033-81c3-8820ab434db5" />
# 🎄 PowerCleaner

**Happy New Year 2027!** ❄️

A small offline antivirus and cleanup tool for Windows. I wanted something simple that runs without internet, doesn't collect anything and doesn't need extra libraries, so this is my take on it.

It's still a beta (0.5.0-beta-20261231-NYUP), so expect some rough edges.

## 🎁 New Year update

- Countdown to 2027
- Garland, falling snow and a Christmas tree
- Fireworks at midnight (click the countdown to preview)

## ✨ What it does

- Full system scan or just one folder
- Checks what starts with Windows
- Watches a folder for new suspicious files
- Quarantine, with restore if it got something wrong
- Cleans temp files
- Shows a quick "system health" score
- Dark and light theme
- Russian and English, plus 20 more languages (partly translated)

## ☃️ Running it

You need 64-bit Windows 7 SP1, 8.1 or 10 and .NET Framework 4.x (Windows 7 doesn't ship with it).

To build, just run `build.bat`. It uses the C# compiler that comes with .NET, so there's nothing else to install.

## ⚠️ Heads up

This is not a replacement for Windows Defender or any real antivirus. The detection is pretty basic: hashes and a few heuristics. It can flag clean files and miss bad ones, so check the path before you quarantine anything.

Found a bug? Open an issue.

## Code Signing

Free code signing provided by SignPath.io, certificate by SignPath Foundation.

See the [code signing policy](CODE_SIGNING_POLICY.md). The application is not approved yet, so current releases are unsigned.

## Credits

Built by X-TRERA with help from Claude, an AI model by Anthropic.

## License

MIT

Made by X-TRERA 🎅
