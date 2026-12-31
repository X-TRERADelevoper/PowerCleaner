# Code signing policy

Free code signing provided by SignPath.io, certificate by SignPath Foundation.

[SignPath.io](https://signpath.io) · [SignPath Foundation](https://signpath.org)

*Status: the application has not been approved yet, so current releases are unsigned.*

## Roles

PowerCleaner is maintained by X-TRERADeveloper (GitHub: [@X-TRERADelevoper](https://github.com/X-TRERADelevoper)), the repository owner.

| Role | Member |
| --- | --- |
| Committers | X-TRERADeveloper |
| Reviewers | X-TRERADeveloper (reviews every change from others before merging) |
| Approvers | X-TRERADeveloper |

Multi-factor authentication is required for every member on both GitHub and SignPath.

## Release rules

- Signed binaries are built only from this repository by `.github/workflows/release.yml` on GitHub-hosted runners.
- Every signing request is approved manually. Nothing is signed automatically.
- Only PowerCleaner's own files are signed.

## Privacy policy

This program will not transfer any information to other networked systems. It works fully offline, collects no data and has no telemetry.

## What the program changes on your computer

The installer needs administrator rights. It copies files to the chosen folder, creates shortcuts and adds an entry to the list of installed programs. The program can move files to quarantine and delete temporary files when you ask it to. To remove it, use the list of installed programs or the Start menu uninstall shortcut.
