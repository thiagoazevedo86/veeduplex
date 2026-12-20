[English](README.md) · [Português (Brasil)](README.pt-BR.md) · [Español](README.es.md)

# VeeDuplex · Beta

[Support on GitHub Sponsors](https://github.com/sponsors/thiagoazevedo86) · One-time or monthly contributions are optional. All features remain free.

Use **Add profile** again after setting up profile 3.

If Windows takes time to identify the windows, the visible panel retries automatically. Choose **Refresh list** to check sooner. Refreshing never launches a profile.

If a launch remains pending after two minutes, select **Recover** on that profile. Review the prompt before archiving. Recovery keeps your data and never repeats a launch.

**0.2.7** · Use separate ChatGPT accounts side by side on Windows 11. Keep your original window open and launch up to three more profiles from the system tray or Start menu.

[Try the interactive demo](https://veeduplex.veelix.com.br/?lang=en) · [MIT license](LICENSE)

> [!IMPORTANT]
> **Unsigned Beta 0.2.7**
>
> Microsoft is reviewing the Veelix developer account. VeeDuplex is not yet on the Microsoft Store. Our SignPath Foundation application is under review. If Windows warns you, stop and leave security protections on.

**[Download and verify](https://veeduplex.veelix.com.br/?lang=en#download)** · [GitHub Releases](https://github.com/thiagoazevedo86/veeduplex/releases)

**About → Check for updates → Install update** downloads and verifies a newer installer, then asks Windows to open it. Confirm setup and reopen VeeDuplex from Start. The portable edition offers a ZIP. When updating from 0.2.4 or earlier, exit only the old VeeDuplex panel via its tray menu and run setup manually. Keep ChatGPT open.

<details>
<summary>How to check the installer</summary>

Select the downloaded EXE or ZIP in the verifier. The file stays on your device. A matching SHA-256 confirms the release contents, not the publisher or the absence of malware.

![Example of a matching installer checksum](https://raw.githubusercontent.com/thiagoazevedo86/veeduplex/main/docs/checksum-en.png)

</details>

![VeeDuplex showing three profiles with Show, Restore and Open controls](docs/painel-en.png)

## Choose a download

Requires Windows 11 x64 and the official ChatGPT app from the Microsoft Store. Neither option requires administrator rights.

| File | How to use it |
| --- | --- |
| **VeeDuplex-Setup.exe** | Install for your Windows user and launch from Start. |
| **VeeDuplex-Portable.zip** | Extract the folder and run VeeDuplex.exe. |
| **SHA256SUMS.txt** | Compare the file hashes with the output of Get-FileHash in PowerShell. |

Extra profiles can store credentials in local files accessible to other programs running as your Windows user. Read the [privacy policy](PRIVACY.md) and [Code signing policy](SECURITY.md).

VeeDuplex is an independent project, unaffiliated with OpenAI. The official app handles sign-in.

## Get started

1. Open ChatGPT from the Start menu and keep the original window open.
2. Run **VeeDuplex-Setup.exe** and open **VeeDuplex Desktop** from Start, or extract **VeeDuplex-Portable.zip** and open **VeeDuplex.exe**. Both run without administrator rights.
3. Select **+ Add profile**. Read the local storage notice. Confirm only if you agree and your organization allows it.
4. Sign in with another account **only in the new official ChatGPT window**. Check the account and plan in both windows.
5. Select **+ Add profile** again for the third and fourth windows. The button disappears when all available slots are in use.

## Choose a language

Select **Português**, **English** or **Español** at the top of the panel. The first launch uses the Windows display language and falls back to English. Your choice is saved locally. Profile names and the language of ChatGPT stay unchanged.

## Personalize your profiles

Click the pencil beside a profile, enter a short name and choose a color. Check **Create a Start menu shortcut** and select **Save**. Search for VeeDuplex in Start and choose the numbered shortcut. Keep the original ChatGPT window open.

![Example profile editor](docs/personalizar-en.png)

Names and colors appear in the manager and shortcuts. The ChatGPT window keeps its own appearance. VeeDuplex cannot verify your account. An open window may still be waiting for you to sign in.

## Return to a window

Click the purple V icon near the clock to open the panel, or right-click it to choose a profile. Check the hidden icons arrow if necessary. You can also launch VeeDuplex.exe again.

| Status | Action |
|---|---|
| In the background | **Restore** brings back the existing window. |
| Saved profile | **Open** starts the profile again. You may need to sign in if your session expired. |
| Open | **Show** switches to the window. If Windows keeps the current window in front, use Alt + Tab. |
| Out of date | Select **Refresh list** and wait for verification. |

The X hides the panel. To exit the manager, right-click the tray icon and choose **Quit VeeDuplex**. ChatGPT windows stay open. To remove a shortcut, remove only the shortcut from the Start menu. Removing the manager does not delete profile data.

## Before you use it

- Tested with OpenAI.Codex **26.1209.5187.0**. Older builds are blocked. Newer Store builds must pass compatibility checks and require confirmation before launching extra profiles. Optionally remember consent for that version and newer builds that pass the checks. Reset in About. If unsure, cancel. Verify your account before working. This beta is unsigned. Keep Windows protections enabled and run as a standard user.
- The C# app uses built-in Appx and Windows PowerShell libraries without running scripts. Quit from the tray before switching copies. Use Settings → Installed apps to uninstall or remove the extracted folder for portable use. Profiles stay on this PC.
- Credentials may be stored in files under %LOCALAPPDATA%\VeeDuplex\profiles. Keep this folder private. Profiles share a Windows user. Use separate project directories for concurrent tasks.
- Stop if an unexpected account appears or the browser cannot identify the destination window. Do not sign out of the original or delete lock files.
- Two accounts ran tasks concurrently. The fourth window reached sign-in and was restored after closing it with X. Three authenticated accounts, three simultaneous tasks, complete write isolation, Windows restart and two workspaces on one account still need testing.

## Building from source

Close only VeeDuplex, open PowerShell in the project root and run the following commands. Building uses the Windows .NET Framework compiler and WPF.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Build.ps1
powershell.exe -NoProfile -File .\scripts\Test-Native.ps1
~~~

[Packaging and troubleshooting in Portuguese](docs/distribution.md)
