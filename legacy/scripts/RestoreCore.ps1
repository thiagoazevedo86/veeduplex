# Restore is restricted to a known pair, including a receipt from a previous launch.
function Resolve-ProfilePair($Rows,$App,$Root) {
    $desktop = @($Rows | Where-Object Name -eq 'ChatGPT.exe')
    $expected = '"' + $App.Exe + '" --user-data-dir="' + $Root + '\user-data"'
    $native = @()
    $lab = @()
    foreach ($row in $desktop) {
        if (!$row.CommandLine -or $row.ExecutablePath -ine $App.Exe) { throw 'Unknown desktop process' }
        if ($row.CommandLine -ceq $expected) { $lab += $row; continue }
        if ($row.CommandLine -match '\s--type=') { continue }
        if ($row.CommandLine -match '--user-data-dir' -or $row.CommandLine.Contains($Root)) {
            throw 'Unexpected profile arguments'
        }
        $native += $row
    }
    if ($native.Count -ne 1 -or $lab.Count -ne 1 -or $native[0].ProcessId -eq $lab[0].ProcessId) {
        throw 'Expected one native and one existing lab process'
    }
    [pscustomobject]@{Native=$native[0].ProcessId;Lab=$lab[0].ProcessId}
}

function Assert-LabReceipt($Root,$Lab) {
    $receipts = @(Get-ChildItem -LiteralPath $Root -File -Force | Where-Object {
        $_.Name -cmatch '^(?:[a-f0-9]{32}\.)?started$' -and
        !($_.Attributes -band [IO.FileAttributes]::ReparsePoint) -and
        $_.Length -le 10 -and
        [Math]::Abs(($_.LastWriteTimeUtc - $Lab.StartTime.ToUniversalTime()).TotalSeconds) -lt 5
    })
    if ($receipts.Count -ne 1 -or [IO.File]::ReadAllText($receipts[0].FullName) -cne [string]$Lab.Id) {
        throw 'No unique launcher receipt for this process'
    }
    if ($receipts[0].Name -ne 'started' -and
        !(Test-Path -LiteralPath "$Root\$($receipts[0].BaseName).complete" -PathType Leaf)) {
        throw 'Incomplete previous launch'
    }
}

function Get-RestoreState($App,$Root) {
    $rows = @(Get-CimInstance Win32_Process -Filter "Name='ChatGPT.exe' OR Name='codex.exe'" -Property ProcessId,ParentProcessId,Name,CommandLine,ExecutablePath -ErrorAction Stop)
    $skip = Get-SiblingId $App.Exe $Root
    $pair = Resolve-ProfilePair @($rows | Where-Object { $_.ProcessId -ne $skip }) $App $Root
    $native = Get-Process -Id $pair.Native -ErrorAction Stop
    $lab = Get-Process -Id $pair.Lab -ErrorAction Stop
    $session = (Get-Process -Id $PID).SessionId
    if (!$native.Responding -or !$native.MainWindowHandle.ToInt64() -or $native.SessionId -ne $session -or
        $lab.SessionId -ne $session -or $lab.Path -ne $App.Exe -or $native.Path -ne $App.Exe) {
        throw 'Original or lab session unavailable'
    }
    Assert-LabReceipt $Root $lab
    $keys = @((Get-NativeKey $native),(Get-NativeKey $lab),$native.MainWindowHandle.ToInt64())
    $serverPath = Join-Path (Split-Path $App.Exe) 'resources\codex.exe'
    foreach ($main in $native,$lab) {
        $helpers = @($rows | Where-Object {
            $_.ParentProcessId -eq $main.Id -and $_.ExecutablePath -eq $App.Exe
        } | Select-Object -ExpandProperty ProcessId)
        $servers = @($rows | Where-Object {
            $_.ParentProcessId -in $helpers -and $_.ExecutablePath -eq $serverPath -and
            $_.CommandLine -match '\bapp-server\b'
        })
        if ($servers.Count -ne 1) { throw 'Unexpected backend topology' }
        $keys += Get-NativeKey (Get-Process -Id $servers[0].ProcessId -ErrorAction Stop)
    }
    [pscustomobject]@{Key=($keys -join '_');Visible=($lab.MainWindowHandle -ne 0);Responsive=$lab.Responding;WindowKey=(Get-NativeKey $lab)}
}
