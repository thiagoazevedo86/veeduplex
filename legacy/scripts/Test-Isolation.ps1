param([ValidateSet(2,3)][int]$VdSlot=2)
# No window titles, raw command lines or file contents in the report.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
$app = Get-Desktop
if (!$app -or !$app.Candidate) { throw 'Revalidate build' }
$root = Get-LabRoot
Assert-Directory $root
$windows = @(Get-DesktopWindows $app.Exe)
$rows = @(Get-CimInstance Win32_Process -Filter "Name='ChatGPT.exe' OR Name='codex.exe'" -Property ProcessId,ParentProcessId,Name,CommandLine,ExecutablePath,CreationDate)
$serverPath = Join-Path (Split-Path $app.Exe) 'resources\codex.exe'
$labCount = 0
$otherCount = 0
$servers = 0
foreach ($w in $windows) {
    $main = @($rows | Where-Object { $_.ProcessId -eq $w.Id })
    if ($main.Count -ne 1 -or !$main[0].CommandLine) { throw 'Window association unavailable' }
    if ($main[0].CommandLine.Contains('--user-data-dir="' + $root + '\user-data"')) {
        $labCount++
    } elseif (!$main[0].CommandLine.Contains('--user-data-dir')) { $otherCount++ }
    $children = @($rows | Where-Object {
        $_.ParentProcessId -eq $w.Id -and $_.ExecutablePath -eq $app.Exe -and $_.CreationDate -ge $w.StartTime.AddSeconds(-1)
    } | Select-Object -ExpandProperty ProcessId)
    $linked = @($rows | Where-Object {
        $_.ExecutablePath -eq $serverPath -and $_.ParentProcessId -in $children -and
        $_.CommandLine -match '\bapp-server\b' -and $_.CreationDate -ge $w.StartTime.AddSeconds(-1)
    })
    if ($linked.Count -eq 1) { $servers++ }
}
[pscustomobject]@{
    MainProcesses=$windows.Count
    LabWithExpectedArgument=$labCount
    WithoutOverride=$otherCount
    WindowsWithOwnServer=$servers
    Responsive=@($windows | Where-Object Responding).Count
    LabChromiumState=Test-Path -LiteralPath "$root\user-data\Local State" -PathType Leaf
    LabBackendState=Test-Path -LiteralPath "$root\codex-home\state_5.sqlite" -PathType Leaf
    Identity='Check manually'
    ExclusiveWrites='Unverified'
}
