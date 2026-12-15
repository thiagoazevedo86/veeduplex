. "$PSScriptRoot\..\legacy\scripts\Core.ps1"
Describe 'Safe reopen' {
    $app = [pscustomobject]@{Exe='C:\Example\ChatGPT.exe'}
    $nativeRow = [pscustomobject]@{Name='ChatGPT.exe';ExecutablePath=$app.Exe;ProcessId=10;CommandLine='"C:\Example\ChatGPT.exe"'}
    $labRow = [pscustomobject]@{Name='ChatGPT.exe';ExecutablePath=$app.Exe;ProcessId=11;CommandLine='ChatGPT.exe --user-data-dir="C:\Lab\user-data"'}
    It 'accepts the unique native main process' {
        Assert-SingleNative @($nativeRow) $app 'C:\Lab' 10
    }
    It 'blocks hidden lab processes' {
        { Assert-SingleNative @($nativeRow,$labRow) $app 'C:\Lab' 10 } | Should Throw
    }
    It 'blocks a residual lab backend' {
        $server = [pscustomobject]@{Name='codex.exe';ExecutablePath='C:\Example\codex.exe';ProcessId=12;CommandLine='codex app-server C:\LAB\codex-home'}
        { Assert-SingleNative @($nativeRow,$server) $app 'C:\Lab' 10 } | Should Throw
    }
    It 'refuses a different native process' {
        { Assert-SingleNative @($nativeRow) $app 'C:\Lab' 99 } | Should Throw
    }
    It 'distinguishes reused PIDs' {
        $p = [pscustomobject]@{Id=1; StartTime=[datetime]::UtcNow}
        $k = Get-NativeKey $p
        $p.StartTime = $p.StartTime.AddSeconds(1)
        (Get-NativeKey $p) | Should Not Be $k
    }
    It 'does not overwrite an existing ticket' {
        $file = Join-Path $TestDrive 'reopen.pending'
        New-LaunchMarker $file 'first'
        { New-LaunchMarker $file 'second' } | Should Throw
        [IO.File]::ReadAllText($file) | Should Be 'first'
    }
    It 'validates an existing profile and rejects changed storage' {
        $fake = [IO.Path]::Combine($TestDrive,'VeeDuplex','profiles','lab-01')
        Mock Get-LabRoot { $fake }
        if (!$fake.StartsWith($TestDrive) -or (Get-LabRoot) -ne $fake) { throw 'Test root mismatch' }
        $folder = New-Lab
        { Assert-ExistingLab $folder } | Should Throw
        foreach ($name in 'attempt','claimed','started','codex-home\state_5.sqlite','user-data\Local State') {
            New-LaunchMarker "$folder\$name" '1'
        }
        Assert-ExistingLab $folder
        [IO.File]::WriteAllText("$folder\codex-home\config.toml",'cli_auth_credentials_store = "auto"')
        { Assert-ExistingLab $folder } | Should Throw
    }
}
