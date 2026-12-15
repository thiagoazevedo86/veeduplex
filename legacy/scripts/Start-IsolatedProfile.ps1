# Windows PowerShell 5.1 only. Single attempt, no automatic restart.
param([ValidateSet(2,3)][int]$VdSlot=2,[switch]$AcceptLocalFileStore)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
if (!$AcceptLocalFileStore) { throw 'File storage may persist credentials on disk. Read README first.' }
if ($PSVersionTable.PSVersion.Major -ne 5 -or ![Environment]::Is64BitProcess -or
    [Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole(
        [Security.Principal.WindowsBuiltInRole]::Administrator)) { throw 'Use non-elevated Windows PowerShell x64 5.1' }
$app = Get-Desktop
if (!$app -or !$app.Candidate) { throw 'Review package before launch' }
$before = @(Get-NativeOnly $app (Get-LabRoot))
if ($before.Count -ne 1) { throw 'Expected one visible native process' }
$original = $before[0].StartTime
$root = Get-LabRoot
if (!(Test-Path -LiteralPath $root)) { $root = New-Lab }
if (Test-Path -LiteralPath "$root\attempt") { throw 'Already attempted. No retry.' }
Assert-FreshLab $root
[IO.File]::Open("$root\attempt",'CreateNew','Write','None').Dispose()
$worker = Join-Path $PSScriptRoot 'Worker.ps1'
if ($worker -match '[%"]') { throw 'Unsupported worker path' }
Invoke-CommandInDesktopPackage -PackageFamilyName $app.Family -AppId $app.AppId -PreventBreakaway -Command "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -Args ('-NoProfile -NonInteractive -WindowStyle Hidden -File "'+$worker+'" -VdSlot '+$VdSlot)
for ($i=0;$i -lt 30;$i++) {
    Start-Sleep 1
    $windows = @(Get-DesktopWindows $app.Exe)
    if (!($windows | Where-Object { $_.Id -eq $before[0].Id -and $_.StartTime -eq $original })) {
        throw 'Original window missing. Stop validation.'
    }
    if (Test-Path -LiteralPath "$root\failed") { throw 'Worker failed. Do not authenticate.' }
    if (Test-Path -LiteralPath "$root\started") {
        $child = [int][IO.File]::ReadAllText("$root\started")
        if ($windows.Count -eq 2 -and $child -ne $before[0].Id -and $child -in $windows.Id) {
            'Original and lab main windows detected. Identity unverified. Do not sign in yet.'
            return
        }
    }
}
throw 'Windows not confirmed. Do not retry or authenticate.'
