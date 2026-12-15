. "$PSScriptRoot\..\legacy\scripts\Core.ps1"
. "$PSScriptRoot\..\legacy\scripts\RestoreCore.ps1"
. "$PSScriptRoot\..\legacy\scripts\Launcher.ps1"
Describe 'Single launcher' {
    $app = [pscustomobject]@{Exe='C:\Lab\ChatGPT.exe'}
    $base = Join-Path $TestDrive 'VeeDuplex'
    $folder = [IO.Path]::Combine($base,'profiles','lab-01')
    BeforeEach {
    Mock Get-DesktopWindows { 1 }
    Mock Get-NativeOnly { 1 }
    Mock Assert-ExistingLab {}
    Mock Get-CimInstance { [pscustomobject]@{ExecutablePath=$app.Exe;CommandLine='ChatGPT.exe'} }
    }
    It 'requires an original window' {
        Mock Get-DesktopWindows { @() }
        { Get-OpenAction $app $folder } | Should Throw
    }
    It 'offers initial setup only on a clean path' {
        Get-OpenAction $app $folder | Should Be Create
    }
    It 'cancels on empty confirmation' {
        Mock Read-Host { '' }
        Mock Write-Host {}
        Confirm-LocalProfile | Should Be $false
    }
    It 'requires positive confirmation' {
        Mock Read-Host { 's' }
        Mock Write-Host {}
        Confirm-LocalProfile | Should Be $true
    }
    It 'refuses a partial profile' {
        [void][IO.Directory]::CreateDirectory($base)
        { Get-OpenAction $app $folder } | Should Throw
    }
    It 'reopens a stopped profile' {
        [void][IO.Directory]::CreateDirectory($folder)
        Get-OpenAction $app $folder | Should Be Reopen
    }
    It 'restores a hidden profile' {
        [void][IO.Directory]::CreateDirectory($folder)
        Mock Get-CimInstance { [pscustomobject]@{ExecutablePath=$app.Exe;CommandLine=$folder} }
        Mock Get-RestoreState { [pscustomobject]@{Visible=$false} }
        Get-OpenAction $app $folder | Should Be Restore
    }
    It 'does nothing when visible' {
        [void][IO.Directory]::CreateDirectory($folder)
        Mock Get-CimInstance { [pscustomobject]@{ExecutablePath=$app.Exe;CommandLine=$folder} }
        Mock Get-RestoreState { [pscustomobject]@{Visible=$true} }
        Get-OpenAction $app $folder | Should Be Visible
    }
    It 'respects an unfinished launch' {
        [void][IO.Directory]::CreateDirectory($folder)
        New-LaunchMarker "$folder\reopen.pending" 'pending'
        { Get-OpenAction $app $folder } | Should Throw
    }
}
