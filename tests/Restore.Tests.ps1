. "$PSScriptRoot\..\legacy\scripts\Core.ps1"
. "$PSScriptRoot\..\legacy\scripts\RestoreCore.ps1"
Describe 'Background restore' {
    $app = [pscustomobject]@{Exe='C:\Example\ChatGPT.exe'}
    $root = 'C:\Lab Test'
    $a = [pscustomobject]@{Name='ChatGPT.exe';ProcessId=1;ExecutablePath=$app.Exe;CommandLine='"C:\Example\ChatGPT.exe"'}
    $b = [pscustomobject]@{Name='ChatGPT.exe';ProcessId=2;ExecutablePath=$app.Exe;CommandLine='"C:\Example\ChatGPT.exe" --user-data-dir="C:\Lab Test\user-data"'}
    It 'matches the exact directory regardless of process order' {
        $pair = Resolve-ProfilePair @($b,$a) $app $root
        $pair.Lab | Should Be 2
        $pair.Native | Should Be 1
    }
    It 'refuses a missing lab' { { Resolve-ProfilePair @($a) $app $root } | Should Throw }
    It 'refuses a missing original' { { Resolve-ProfilePair @($b) $app $root } | Should Throw }
    It 'refuses ambiguous lab processes' { { Resolve-ProfilePair @($a,$b,$b) $app $root } | Should Throw }
    It 'rejects a different path' { { Resolve-ProfilePair @($a,$b) $app 'C:\Lab' } | Should Throw }
    It 'requires the receipt to match PID and time' {
        $folder = Join-Path $TestDrive 'fixture'
        [void][IO.Directory]::CreateDirectory($folder)
        New-LaunchMarker "$folder\started" '123'
        $lab = [pscustomobject]@{Id=123;StartTime=(Get-Item "$folder\started").LastWriteTime}
        Assert-LabReceipt $folder $lab
        $lab.Id=124
        { Assert-LabReceipt $folder $lab } | Should Throw
        $lab.Id=123
        $lab.StartTime=$lab.StartTime.AddSeconds(10)
        { Assert-LabReceipt $folder $lab } | Should Throw
    }
    It 'requires a completed reopen and ignores activation receipts' {
        $folder = Join-Path $TestDrive 'receipt'
        [void][IO.Directory]::CreateDirectory($folder)
        $base = Join-Path $folder ([guid]::NewGuid().ToString('N'))
        New-LaunchMarker "$base.started" '456'
        $lab = [pscustomobject]@{Id=456;StartTime=(Get-Item "$base.started").LastWriteTime}
        { Assert-LabReceipt $folder $lab } | Should Throw
        New-LaunchMarker "$base.complete" 'ok'
        New-LaunchMarker "$base.activation" '789'
        Assert-LabReceipt $folder $lab
    }
}
