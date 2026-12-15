param([ValidateSet(2,3)][int]$VdSlot=2,[switch]$CheckOnly)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
. "$PSScriptRoot\RestoreCore.ps1"
Assert-StandardHost
$app = Get-Desktop
if (!$app -or !$app.Candidate) { throw 'Revalidate package' }
$root = Get-LabRoot
Assert-ExistingLab $root
$pending = "$root\reopen.pending"
if (Test-Path -LiteralPath $pending) { throw 'Pending request. Inspect before retry.' }
$before = Get-RestoreState $app $root
if ($before.Visible) { 'Already visible. No activation.'; return }
$worker = Join-Path $PSScriptRoot 'Worker.ps1'
Assert-Directory $PSScriptRoot
if ($worker -match '[%"]' -or ((Get-Item -LiteralPath $worker).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
    throw 'Unsupported worker path'
}
if ($CheckOnly) { 'Hidden lab verified. No activation.'; return }
$request = [guid]::NewGuid().ToString('N')
New-LaunchMarker $pending "$request-restore-$($before.Key)"
Invoke-CommandInDesktopPackage -PackageFamilyName $app.Family -AppId $app.AppId -PreventBreakaway -Command "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -Args ('-NoProfile -NonInteractive -WindowStyle Hidden -File "'+$worker+'" -VdSlot '+$VdSlot+' -Request '+$request+' -Restore')
for ($i=0;$i -lt 30;$i++) {
    Start-Sleep 1
    if (Test-Path -LiteralPath "$root\$request.failed") { throw 'Activation failed. Inspect before retry.' }
    if (!(Test-Path -LiteralPath "$root\$request.activation")) { continue }
    $child = [int][IO.File]::ReadAllText("$root\$request.activation")
    if (Get-Process -Id $child -ErrorAction SilentlyContinue) { continue }
    $after = Get-RestoreState $app $root
    if ($after.Key -cne $before.Key) { throw 'Process or window changed. Inspect both sessions.' }
    if ($after.Visible -and $after.Responsive) {
        [IO.File]::Move($pending,"$root\$request.restored")
        'Restored existing lab window. Original window and both backends unchanged.'
        return
    }
}
throw 'Restore not confirmed. Do not retry without reviewing processes.'
