param([ValidateSet(2,3)][int]$VdSlot=2,[switch]$CheckOnly, [string]$ExpectedNativeKey)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
Assert-StandardHost
$app = Get-Desktop
if (!$app -or !$app.Candidate) { throw 'Revalidate package' }
$root = Get-LabRoot
Assert-ExistingLab $root
$native = Get-NativeOnly $app $root
$key = Get-NativeKey $native
if ($ExpectedNativeKey -and $ExpectedNativeKey -cne $key) { throw 'Original process changed' }
$pending = "$root\reopen.pending"
if (Test-Path -LiteralPath $pending) { throw 'Pending or incomplete launch. Inspect before retry.' }
$worker = Join-Path $PSScriptRoot 'Worker.ps1'
Assert-Directory $PSScriptRoot
if ($worker -match '[%"]' -or ((Get-Item -LiteralPath $worker).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
    throw 'Unsupported worker path'
}
if ($CheckOnly) { 'Ready for explicit reopen. No launch.'; return }
$request = [guid]::NewGuid().ToString('N')
$start = [DateTime]::UtcNow
New-LaunchMarker $pending "$request-$key"
Invoke-CommandInDesktopPackage -PackageFamilyName $app.Family -AppId $app.AppId -PreventBreakaway -Command "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -Args ('-NoProfile -NonInteractive -WindowStyle Hidden -File "'+$worker+'" -VdSlot '+$VdSlot+' -Request '+$request)
for ($i=0;$i -lt 40;$i++) {
    Start-Sleep 1
    $windows = @(Get-DesktopWindows $app.Exe)
    if (!($windows | Where-Object { (Get-NativeKey $_) -ceq $key })) { throw 'Original window missing' }
    if (Test-Path -LiteralPath "$root\$request.failed") { throw 'Worker stopped. Inspect before retry.' }
    if (!(Test-Path -LiteralPath "$root\$request.started")) { continue }
    $child = [int][IO.File]::ReadAllText("$root\$request.started")
    $match = @($windows | Where-Object {
        $_.Id -eq $child -and $_.Id -ne $native.Id -and $_.StartTime.ToUniversalTime() -ge $start
    })
    if ($match.Count -ne 1 -or $windows.Count -ne 2) { continue }
    $row = Get-CimInstance Win32_Process -Filter "ProcessId=$child" -Property CommandLine
    if (!$row.CommandLine.Contains('--user-data-dir="' + $root + '\user-data"')) { throw 'Profile mismatch' }
    $status = & "$PSScriptRoot\Test-Isolation.ps1" -VdSlot $VdSlot
    if ($status.MainProcesses -eq 2 -and $status.LabWithExpectedArgument -eq 1 -and
        $status.WithoutOverride -eq 1 -and $status.WindowsWithOwnServer -eq 2 -and
        $status.Responsive -eq 2 -and $status.LabChromiumState -and $status.LabBackendState -and
        (Get-NativeKey (Get-Process -Id $native.Id)) -ceq $key) {
        [IO.File]::Move($pending,"$root\$request.complete")
        $status
        return
    }
}
throw 'Reopen not verified. Inspect before retry.'
