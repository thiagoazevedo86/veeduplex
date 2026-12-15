[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"

function Measure-LabOverlap([string]$Root) {
    $times = @{}
    $missing = 0
    foreach ($side in 'A','B') {
        $folder = Join-Path $Root $side
        Assert-Directory $folder
        $expected = @('.git',"$side-inicio.txt","$side-fim.txt")
        foreach ($entry in Get-ChildItem -Force -LiteralPath $folder) {
            if ($entry.Name -notin $expected -or ($entry.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
                throw 'Unexpected entry or redirection in lab'
            }
        }
        foreach ($phase in 'inicio','fim') {
            $key = "$side-$phase"
            $path = Join-Path $folder "$key.txt"
            if (!(Test-Path -LiteralPath $path)) { $missing++; continue }
            $file = Get-Item -LiteralPath $path -Force
            if ($file.PSIsContainer -or $file.Length -gt 64 -or
                [IO.File]::ReadAllText($path).Trim() -cne $key) { throw 'Invalid marker' }
            $times[$key] = $file.LastWriteTimeUtc
        }
    }
    if ($missing) { return [pscustomobject]@{Status='Pending';Missing=$missing} }
    $secondsA = ($times['A-fim'] - $times['A-inicio']).TotalSeconds
    $secondsB = ($times['B-fim'] - $times['B-inicio']).TotalSeconds
    if ($secondsA -lt 19 -or $secondsB -lt 19) { throw 'Invalid order or short interval' }
    $start = @($times['A-inicio'],$times['B-inicio'] | Sort-Object)[-1]
    $end = @($times['A-fim'],$times['B-fim'] | Sort-Object)[0]
    $overlap = ($end - $start).TotalSeconds
    [pscustomobject]@{
        Status=if ($overlap -gt 0) {'OverlapObserved'} else {'NoOverlap'}
        SecondsA=[Math]::Round($secondsA,3)
        SecondsB=[Math]::Round($secondsB,3)
        OverlapSeconds=[Math]::Round([Math]::Max(0.0,$overlap),3)
        WindowAttribution='Manual'
    }
}
if ($MyInvocation.InvocationName -ne '.') {
    Measure-LabOverlap (Join-Path (Split-Path $PSScriptRoot) 'lab-T06')
}
