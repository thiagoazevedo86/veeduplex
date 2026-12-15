# Contributing

Português, English and Español are welcome. Use synthetic examples. For sensitive issues see [SECURITY.md](SECURITY.md).

1. Start from main and make a focused branch. Source lives in src, packaging in installer and scripts. The legacy folder is archived for regression tests only.
2. Follow [build instructions](docs/distribution.md) on Windows x64. From Windows PowerShell 5.1 run **.\scripts\Verify.ps1** using Windows Installer and MakeCab from Windows. This builds both packages, runs isolated tests and renders six localized previews. No ChatGPT account is needed for that check.
3. Add regression tests. Use **.\scripts\Test-Native.ps1 -Live** only for authorized local checks with the original app already open. Never run live checks on hosted runners.
4. Keep translations synchronized. Document assumptions, residual risks and tests skipped. Do not commit credentials, real accounts, release binaries or screenshots with personal data.
5. Open a pull request for review. Contributions must be original or appropriately licensed and submitted under the [MIT license](LICENSE). Explain any new third-party rights or build tools.

The Windows workflow has read-only repository permissions. Pushes and pull requests targeting main run verification. A manual run on main may store only the unsigned installer, portable ZIP and checksum manifest for five days. There is no automated publication or signing.
