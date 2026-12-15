# Microsoft Store preparation

**Experimental. Do not submit TEST-ONLY.msix.** The existing GitHub installer and portable ZIP remain separate. This pipeline never installs a package, submits it to Microsoft or signs any binary.

## Reproduce

From a clean checkout in Windows PowerShell on Windows 11 x64 with the Windows 11 SDK, run `.\scripts\Build-Store.ps1 -TestIdentity`. The script builds an independent executable, creates three PNG logos from the repository icon, runs MakeAppx with validation, unpacks into a unique build directory, compares six payload hashes and exercises two offline preview modes in three languages. It writes the package path and SHA-256 to the job log. CI does not distribute this test package.

[First hosted verification](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49595734912) passed on Windows Server 2025 with the ordinary desktop checks. The screenshots exercise the unpacked application without package registration. They do not test the WindowsApps installation, authentication, Store eligibility or certification.

## Prepare a real candidate

1. Verify the publisher in [Microsoft Store Developer](https://storedeveloper.microsoft.com/), then reserve the product name. Use Partner Center's Product identity values exactly. Keep legal and contact documents outside this repository.
2. Increment the Store package version in AppxManifest.xml for subsequent releases, keeping the fourth field zero. The Store sequence starts at 1.0.201.0 and is independent from the 0.2.1 preview executable.
3. Run `.\scripts\Build-Store.ps1 -IdentityName $name -Publisher $publisher -PublisherDisplayName $displayName` after setting those values from the reservation. Only use VeeDuplex.msix after inspecting its manifest, validating the reserved identity and completing the tests below. The script does not query Partner Center.
4. Prepare a private test flight with Microsoft approval before public availability. Run the Windows App Certification Kit and test an actual registered build on Windows 11 x64. Use authorized test accounts only. Do not change the original account, weaken identity checks or install test certificates on a user's PC.
5. Confirm that standard user activation, tray restoration, Store updates and removal work. Start with no extra profiles. Verify the original stays connected, a second profile prompts for its own login, simultaneous tasks stay separate and reopening restores only the intended account. Check an upgrade and uninstall with synthetic data. Re-test the separate desktop build afterwards.
6. Use [listing copy](listing.md), screenshots of the real registered build with fictitious data, support information, privacy URL, age rating and reviewer notes. Set price to free. Check name and brand rights, supported markets and dependency disclosure before submitting.

## Restricted capabilities and blockers

- `runFullTrust` is requested for the standard-user WPF manager, tray, process and window checks and Windows Appx APIs. The executable retains asInvoker. No elevation or service is needed.
- `unvirtualizedResources` is requested for a single [virtualization exclusion](https://learn.microsoft.com/en-us/windows/msix/desktop/flexible-virtualization) under LocalAppData, VeeDuplex/profiles. The desktop manager and the worker must see the same request and profile files. Check restricted ACLs, marker cleanup and survival of profiles after removal. No blanket registry or file system exclusion is requested.
- The manager calls [Invoke-CommandInDesktopPackage](https://learn.microsoft.com/en-us/powershell/module/appx/invoke-commandindesktoppackage) for the separately installed Store application. This diagnostic API and cross-package launch need explicit review. The worker checks package identity. If identity, file visibility, launch or Microsoft policy blocks activation, stop distribution and keep the GitHub workflow independent.
- The Store variant omits per-profile Start menu shortcuts because package paths change across updates. Existing desktop shortcuts are left alone. Capture Store-specific screenshots. Do not advertise per-profile shortcuts in this edition.

See [Store policies](https://learn.microsoft.com/windows/uwp/publish/store-policies) and [account types](https://learn.microsoft.com/en-us/windows/apps/publish/prepare-developer-account).
