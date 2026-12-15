[Português](README.md) · [English](README.en.md) · [Español](README.es.md)

# VeeDuplex

[Website and demo](https://veeduplex.veelix.com.br/) · [Privacy](PRIVACY.md) · [Code signing policy](SECURITY.md) · [GitHub Releases](https://github.com/thiagoazevedo86/veeduplex/releases)

**MIT license** · Unsigned preview. See SECURITY.md and CONTRIBUTING.md in the repository before reporting issues or contributing. [MIT](LICENSE)

Open up to three ChatGPT windows on Windows with one installation. Your original window stays open. The other two use separate local profiles.

**Experimental preview** · Windows 11 x64 · ChatGPT from the Microsoft Store · Independent project, not affiliated with or endorsed by OpenAI.

![Example profile panel](docs/painel-en.png)

## Choose a language

Select **Português**, **English** or **Español** at the top of the panel. The first launch uses the Windows display language and falls back to English. Your choice is saved locally. Profile names and the language of ChatGPT stay unchanged.

## Get started

1. Open ChatGPT from the Start menu and keep the original window open.
2. Run **VeeDuplex-Setup.exe** and open **VeeDuplex Desktop** from Start, or extract **VeeDuplex-Portable.zip** and open **VeeDuplex.exe**. Both run without administrator rights.
3. Select **+ Add profile**. Read the local storage notice. Confirm only if you agree and your organization allows it.
4. Sign in with another account **only in the new official ChatGPT window**. Check the account and plan in both windows.
5. Select **+ Add profile** again for a third window. The button disappears when all three slots are in use.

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
| Out of date | Select **Refresh** and wait for verification. |

The X hides the panel. To exit the manager, right-click the tray icon and choose **Quit VeeDuplex**. ChatGPT windows stay open. To remove a shortcut, remove only the shortcut from the Start menu. Removing the manager does not delete profile data.

## Before you use it

- Tested with OpenAI.Codex **26.1209.5187.0**. Older builds are blocked. Newer Store builds must pass compatibility checks and require confirmation before launching extra profiles until you quit VeeDuplex. If unsure, select No. Verify your account before working. This preview is unsigned. Keep Windows protections enabled and run as a standard user.
- The C# app uses built-in Appx and Windows PowerShell libraries without running scripts. Quit from the tray before switching copies. Use Settings → Installed apps to uninstall or remove the extracted folder for portable use. Profiles stay on this PC.
- Credentials may be stored in files under %LOCALAPPDATA%\VeeDuplex\profiles. Keep this folder private. Profiles share a Windows user. Use separate project directories for concurrent tasks.
- Stop if an unexpected account appears or the browser cannot identify the destination window. Do not sign out of the original or delete lock files.
- Two accounts ran tasks concurrently. A third window reached sign-in. Three authenticated accounts, three simultaneous tasks, complete write isolation, Windows restart and two workspaces on one account still need testing.

## Building from source

Close only VeeDuplex, open PowerShell in the project root and run the following commands. Building uses the Windows .NET Framework compiler and WPF.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Build.ps1
powershell.exe -NoProfile -File .\scripts\Test-Native.ps1
~~~

[Packaging and troubleshooting in Portuguese](docs/distribution.md)
