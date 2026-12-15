param([ValidateSet(2,3)][int]$VdSlot=2,[ValidatePattern('^[a-f0-9]{32}$')][string]$Request,[switch]$Restore)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
Assert-StandardHost
if ($Restore -and !$Request) { throw 'Missing restore ticket' }
$root = Get-LabRoot
try {
    $app = Get-Desktop
    if (!$app -or !$app.Candidate -or !(Test-Path -LiteralPath "$root\attempt")) { throw 'Not prepared' }
    if ($Request) {
        Assert-ExistingLab $root
        if ($Restore) {
            . "$PSScriptRoot\RestoreCore.ps1"
            $pair = Get-RestoreState $app $root
            if ($pair.Visible) { throw 'Already visible' }
            $expected = "$Request-restore-$($pair.Key)"
        } else {
            $native = Get-NativeOnly $app $root
            $expected = "$Request-$(Get-NativeKey $native)"
        }
        $ticket = Get-Item -LiteralPath "$root\reopen.pending" -Force
        if ($ticket.PSIsContainer -or $ticket.Length -gt 256 -or
            ($ticket.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
            ([datetime]::UtcNow - $ticket.CreationTimeUtc).TotalSeconds -gt 30 -or
            [IO.File]::ReadAllText($ticket.FullName) -cne $expected) {
            throw 'Stale request'
        }
        New-LaunchMarker "$root\$Request.claim" $Request
        if ($Restore) { $receipt = "$root\$Request.activation" }
        else { $receipt = "$root\$Request.started" }
    } else {
        [void](Get-NativeOnly $app $root)
        Assert-FreshLab $root
        New-LaunchMarker "$root\claimed" ''
        $receipt = "$root\started"
    }
    $info = [Diagnostics.ProcessStartInfo]::new()
    $info.UseShellExecute = $false
    $info.FileName = $app.Exe
    $info.WorkingDirectory = $root
    foreach ($name in @($info.EnvironmentVariables.Keys)) {
        if ($name -match '^(CODEX_|OPENAI_|CHATGPT_|ELECTRON_|NODE_OPTIONS$|GIT_CONFIG_)') {
            $info.EnvironmentVariables.Remove($name)
        }
    }
    $info.EnvironmentVariables['CODEX_HOME'] = "$root\codex-home"
    $info.Arguments = '--user-data-dir="' + $root + '\user-data"'
    $proc = [Diagnostics.Process]::Start($info)
    New-LaunchMarker $receipt ([string]$proc.Id)
} catch {
    if ($Request) { New-LaunchMarker "$root\$Request.failed" '' }
    else { New-LaunchMarker "$root\failed" '' }
    exit 1
}
