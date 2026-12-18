# Update progress — local validation

Development branch only. The percentage describes downloaded bytes only. Checking for a release, verifying integrity and handing off to Windows use indeterminate progress. Cancel is available during staging. A pending network call may take until its timeout before cancellation completes. Windows attachment checks and separate setup confirmation remain in place. Portable updates still use the browser.

## Results

- Windows x64 preview build and 173 native tests passed. In-memory streams exercised two chunks (50%, 100%, then verification), cancellation, truncated, oversized and altered input.
- Local package build and static checks passed for the manifest, MSI scope, workflow rules, translations and portable contents. Test outputs must not be distributed.
- No live installation, Defender verdict, performance measurement or visual sign-off is implied.

## Next attended test on a disposable Windows guest

1. Check PT, EN and ES at 100% and 150% scaling. Confirm keyboard focus and readable progress.
2. Cancel a slow download. Confirm no setup starts and staging files are removed. Retry.
3. Time download, Windows checks and MSI separately. Confirm a canceled Windows prompt leaves the app usable. Stop on security alerts.
4. Verify four synthetic profiles and shortcuts survive the upgrade. Assess native MSI progress before changing setup UI.

## Single setup window

The existing About dialog handles download, cancellation, hash and version checks. The Windows attachment service still owns policy checks and security prompts. Once Windows launches setup the WPF process exits to release the installed executable. Setup is a separate process and requires a visible Install or Update click. Its WinForms window stays open throughout the per-user MSI transaction and displays completion or a numeric error. The MSI runs without a second progress dialog, with automatic restart disabled. The animated bar indicates work in progress, not a measured MSI percentage. A 3010 result requests a later restart. Canceling before installation leaves the existing installation on disk and may require reopening the panel from Start.

## Local Windows results

Verify.ps1 passed with 173 native tests, the setup screen suite (three languages times five outcomes), MSI payload and ZIP integrity checks, the tampered archive negative test, profile label migration and twelve WPF renders. The setup suite calls a simulated backend and checks cancel, success, restart, failure and exception handling. The Portuguese update preview was inspected visually. This does not establish speed, Windows reputation, live profile preservation or a successful real upgrade.

The current hosted installation workflow requires a protected main build. The local environment had no Windows Sandbox executable and denied VM enumeration. No installation, release or deployment was attempted. Keep the release on hold for a disposable Windows test including an attended upgrade and Defender checks.

## Branch QA

Push to codex/update-progress as the repository owner to exercise two fresh Windows Server 2025 guests. Each job verifies its own checkout and builds the baseline locally. The clean job tests installation, reinstall and uninstall. The upgrade job uses a disposable 0.2.6 package and synthetic profile data. Neither publishes artifacts. The interactive button test remains a separate manual check on protected main.
