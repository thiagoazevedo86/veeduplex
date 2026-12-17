# VeeDuplex release history

## 0.2.5 Beta

- Offer an explicit installation action after the user checks for updates. Portable users get a ZIP link.
- Check release metadata, size, SHA-256 and file version before Windows handles setup. Updates from older versions remain manual.

## 0.2.4 Beta

- Open and restore a fourth local profile while retaining existing profiles and shortcuts.
- Support development through GitHub Sponsors from About or the website. All features remain free.

## 0.2.3 Beta

- Confirm delayed reopens from consistent live evidence without restarting ChatGPT. Retry transient observations and preserve ambiguous records.
- Keep the preview tag format for existing update clients.

## 0.2.2 Preview

- Added About with manual GitHub update checks and optional remembered ChatGPT consent.
- Detect conflicting panels, offer backed-up shortcut repairs and archive interrupted reopens with explicit permission.

- Generate the per-user MSI with Windows Installer and MakeCab. No WiX download is required.
- Keep the existing upgrade family, component identities, paths and Start shortcut. Assign a new product code.
- Verify the compiled MSI and test upgrades across both packaging pipelines on disposable Windows runners.

# 0.2.0-preview · Unreleased

- Windows x64 profile manager with three slots, tray controls and per-profile shortcuts.
- Portuguese, English and Spanish interface.
- C# runtime, per-user setup and portable ZIP. Both packages include the MIT license.
- Requires the original window. Newer Store builds than 26.1209.5187.0 require compatibility checks and session consent. Launch tickets bind to the package identity.
- Unsigned preview. Additional profiles may store credentials locally. Removing the manager preserves local settings and sessions.
