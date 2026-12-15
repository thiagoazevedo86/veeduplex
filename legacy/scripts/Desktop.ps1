param([ValidateSet(2,3)][int]$VdSlot=2,[ValidateSet('Status','Open','Create','Original')][string]$Action='Status')
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
. "$PSScriptRoot\RestoreCore.ps1"
. "$PSScriptRoot\Launcher.ps1"
try {
    Assert-StandardHost
    Assert-Directory $PSScriptRoot
    $app = Get-Desktop
    if (!$app -or !$app.Candidate) { 'Unsupported'; exit 1 }
    if ($Action -eq 'Original') {
        $session = (Get-Process -Id $PID).SessionId
        $mains = @(Get-CimInstance Win32_Process -Filter "Name='ChatGPT.exe'" -Property ProcessId,ExecutablePath,CommandLine,SessionId |
            Where-Object { $_.SessionId -eq $session -and $_.ExecutablePath -eq $app.Exe -and
                $_.CommandLine -and $_.CommandLine -notmatch '\s--type=|--user-data-dir' })
        if ($mains.Count -ne 1) { throw 'OpenOriginal' }
        $main = Get-Process -Id $mains[0].ProcessId -ErrorAction Stop
        if (!$main.MainWindowHandle.ToInt64() -or $main.Path -ne $app.Exe) { throw 'OpenOriginal' }
        'Window-' + (Get-NativeKey $main)
        exit 0
    }
    if ($Action -eq 'Status') {
        $result = foreach ($i in 2,3) {
            $script:VdSlot=$i
            $root=Get-LabRoot
            if ($i -eq 3 -and !(Test-Path -LiteralPath $root)) { 'Create'; continue }
            Get-OpenAction $app $root
        }
        $result -join ','
        exit 0
    }
    $root = Get-LabRoot
    $choice = Get-OpenAction $app $root
    if (($choice -eq 'Create') -ne ($Action -eq 'Create')) { throw 'Changed' }
    switch ($choice) {
        'Create' { & "$PSScriptRoot\Start-IsolatedProfile.ps1" -VdSlot $VdSlot -AcceptLocalFileStore | Out-Null }
        'Reopen' { & "$PSScriptRoot\Reopen-IsolatedProfile.ps1" -VdSlot $VdSlot | Out-Null }
        'Restore' { & "$PSScriptRoot\Restore-IsolatedProfile.ps1" -VdSlot $VdSlot | Out-Null }
        'Visible' {
            $state = Get-RestoreState $app $root
            if (!$state.Visible -or !$state.Responsive) { throw 'Changed' }
            'Window-' + $state.WindowKey
            exit 0
        }
        default { throw 'Unknown' }
    }
    for ($i=0;$i -lt 10;$i++) {
        $status = & "$PSScriptRoot\Test-Isolation.ps1" -VdSlot $VdSlot
        if ($status.MainProcesses -eq 2 -and $status.Responsive -eq 2 -and
            $status.WindowsWithOwnServer -eq 2 -and $status.WithoutOverride -eq 1 -and
            $status.LabWithExpectedArgument -eq 1 -and $status.LabChromiumState -and $status.LabBackendState) {
            'Ready'
            exit 0
        }
        Start-Sleep 1
    }
    throw 'Unverified'
} catch {
    if ($_.Exception.Message -in 'OpenOriginal','PendingLaunch','IncompleteProfile') { $_.Exception.Message }
    else { 'Blocked' }
    exit 1
}
