. "$PSScriptRoot\..\legacy\scripts\Core.ps1"
. "$PSScriptRoot\..\legacy\scripts\Launcher.ps1"
Describe 'Third window' {
    It 'uses lab-01 by default' {
        (Split-Path (Get-LabRoot) -Leaf) | Should Be 'lab-01'
    }
    It 'maps the third slot to a separate private folder' {
        $script:VdSlot=3
        try { (Split-Path (Get-LabRoot) -Leaf) | Should Be 'lab-02' }
        finally { $script:VdSlot=2 }
    }
    It 'rejects unknown slots at the desktop entry point' {
        { & "$PSScriptRoot\..\legacy\scripts\Desktop.ps1" -VdSlot 4 } | Should Throw
    }
    It 'keeps existing data when provisioning the sibling' {
        $first=[IO.Path]::Combine($TestDrive,'VeeDuplex','profiles','lab-01')
        $second=[IO.Path]::Combine($TestDrive,'VeeDuplex','profiles','lab-02')
        Mock Get-LabRoot { $first }
        if ((Get-LabRoot) -ne $first -or !$first.StartsWith($TestDrive)) {throw 'Test root mismatch'}
        $one=New-Lab
        New-LaunchMarker "$one\user-data\example" 'preserve'
        Mock Get-LabRoot { $second }
        if ((Get-LabRoot) -ne $second -or !$second.StartsWith($TestDrive)) {throw 'Test root mismatch'}
        $two=New-Lab
        Assert-FreshLab $two
        [IO.File]::ReadAllText("$one\user-data\example") | Should Be 'preserve'
        { New-Lab } | Should Throw
    }
    It 'rejects an unrecognized sibling root' {
        { Get-SiblingId 'C:\App.exe' "$TestDrive\lab-04" } | Should Throw
    }
    It 'does not skip an ambiguous pair of foreign processes' {
        $other=Join-Path $TestDrive 'lab-01'
        [void][IO.Directory]::CreateDirectory($other)
        Mock Get-CimInstance {
            $fake=[pscustomobject]@{ExecutablePath='C:\App.exe';CommandLine=('"C:\App.exe" --user-data-dir="'+$other+'\user-data"')}
            @($fake,$fake)
        }
        { Get-SiblingId 'C:\App.exe' "$TestDrive\lab-02" } | Should Throw
    }
}
