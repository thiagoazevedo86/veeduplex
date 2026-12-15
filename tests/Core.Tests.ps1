. "$PSScriptRoot\..\legacy\scripts\Core.ps1"
Describe 'Discovery' {
    $good = [pscustomobject]@{Id='App';EntryPoint='Windows.FullTrustApplication';Executable='app/ChatGPT.exe'}
    $other = [pscustomobject]@{Id='Runner';EntryPoint='Windows.FullTrustApplication';Executable='app/other.exe'}
    It 'selects the desktop entry' { (Get-DesktopEntry @($other,$good)).Id | Should Be App }
    It 'rejects unknown executables' { { Get-DesktopEntry @($other) } | Should Throw }
    It 'rejects duplicate entries' { { Get-DesktopEntry @($good,$good) } | Should Throw }
    It 'reports absent package' {
        Mock Get-AppxPackage { @() }
        [bool](Get-Desktop) | Should Be $false
    }
    It 'rejects an unrelated publisher family' {
        Mock Get-AppxPackage { [pscustomobject]@{ PackageFamilyName='Other' } }
        { Get-Desktop } | Should Throw
    }
    It 'pins build, AppId and CPU' {
        Test-Build '26.1209.5187.0' App X64 | Should Be $true
        Test-Build '26.1209.5188.0' App X64 | Should Be $false
        Test-Build '26.1209.5187.0' App Arm64 | Should Be $false
        Test-Build '26.1209.5187.0' Runner X64 | Should Be $false
    }
}
Describe 'Disposable profile' {
    $base = Join-Path $TestDrive ('a & (b) ' + [char]231)
    [void][IO.Directory]::CreateDirectory($base)
    $sandbox = [IO.Path]::Combine($base,'VeeDuplex','profiles','lab-01')
    Mock Get-LabRoot { $sandbox }
    It 'creates restricted folders with literal paths' {
        if (!$sandbox.StartsWith($TestDrive) -or (Get-LabRoot) -ne $sandbox) { throw 'Test root mismatch' }
        $created = New-Lab
        $created | Should Be $sandbox
        Assert-FreshLab $sandbox
    }
    It 'refuses collisions' { { New-Lab } | Should Throw }
    It 'rejects populated data' {
        [IO.File]::WriteAllText("$sandbox\user-data\example",'dummy')
        { Assert-FreshLab $sandbox } | Should Throw
    }
    It 'rejects missing directories' { { Assert-Directory "$sandbox\missing" } | Should Throw }
    It 'blocks launch without consent' {
        { & "$PSScriptRoot\..\legacy\scripts\Start-IsolatedProfile.ps1" } | Should Throw
    }
}
Describe 'Redirected folders' {
    It 'rejects a junction in an ancestor' {
        $target = Join-Path $TestDrive 'target'
        $link = Join-Path $TestDrive 'alias'
        [void][IO.Directory]::CreateDirectory("$target\child")
        $junction = New-Item -ItemType Junction -Path $link -Target $target -ErrorAction Stop
        try {
            [IO.Directory]::Exists("$link\child") | Should Be $true
            { Assert-Directory "$link\child" } | Should Throw
        } finally {
            if ($junction.FullName -eq $link -and ($junction.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
                [IO.Directory]::Delete($link,$false)
            }
        }
    }
}
