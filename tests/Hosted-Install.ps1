# Disposable GitHub-hosted Windows VM only. Never run against personal profiles.
param([switch]$Guest,[switch]$Upgrade,[switch]$Previous,[switch]$ConfirmFixture,[switch]$PackageOnly)
$ErrorActionPreference='Stop'

function Invoke-TestProgram([string]$Path,[string]$Arguments,[int]$Expected=0) {
    $p=Start-Process -FilePath $Path -ArgumentList $Arguments -PassThru -WindowStyle Hidden
    if (!$p.WaitForExit(120000)) {throw "Timeout: $Path"}
    if ($p.ExitCode -eq 1625) {throw 'Windows Installer 1625: installation forbidden by system policy'}
    if ($p.ExitCode -ne $Expected) {if ($Guest) {Record "FAIL code $($p.ExitCode) $Expected"}
        throw "$Path returned $($p.ExitCode), expected $Expected"}
}

$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
$admin=([Security.Principal.WindowsPrincipal]::new($identity)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (!$Guest) {
    . "$PSScriptRoot\InstallerRunner.ps1"
    Assert-InstallerRunner
    if (!$admin) {throw 'Expected hosted runner administrator'}
    $branchTest=(Test-InstallerBranch) -and $env:QA_INTERACTIVE -ne 'true'
    $os=Get-CimInstance Win32_OperatingSystem
    Write-Host "OS: $($os.Caption) $($os.Version)"
    $policy='HKLM:\SOFTWARE\Policies\Microsoft\Windows\Installer'
    $existing=Get-ItemPropertyValue -LiteralPath $policy -Name DisableMSI -ErrorAction SilentlyContinue
    if ($null -eq $existing) {Write-Host 'DisableMSI: OS default'}
    else {Write-Host "DisableMSI: explicit value $existing"}
    $name='VeeQA'+[guid]::NewGuid().ToString('N').Substring(0,10)
    $root=Join-Path $env:PUBLIC $name
    $zip="$env:RUNNER_TEMP\qa.zip"
    if ($env:QA_PREVIOUS -eq 'true') {$zip="$env:RUNNER_TEMP\previous.zip"}
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive=[IO.Compression.ZipFile]::OpenRead($zip)
    try {
        $names='SHA256SUMS.txt','VeeDuplex-Setup.exe','VeeDuplex-Portable.zip'
        if ($archive.Entries.Count -ne 3 -or (Compare-Object $archive.Entries.FullName $names)) {throw 'Unexpected archive contents'}
    } finally {$archive.Dispose()}
    Expand-Archive $zip $root
    $sums=Get-Content "$root\SHA256SUMS.txt"
    if ($sums.Count -ne 2) {throw 'Invalid manifest'}
    foreach($file in $names[1..2]) {
        $hash=(Get-FileHash "$root\$file").Hash
        if ($sums -notcontains "$hash  $file") {throw "Hash mismatch: $file"}
        Write-Host "$hash  $file"
    }
    if ($env:QA_UPGRADE -eq 'true') {
        if(!$branchTest -and $env:QA_PREVIOUS -ne 'true'){
            Copy-Item "$PSScriptRoot\..\build\ButtonFixture.exe","$PSScriptRoot\Button-Upgrade.ps1" $root
        }
        Copy-Item "$PSScriptRoot\..\dist\VeeDuplex-Setup.exe" "$root\NextSetup.exe"
        Copy-Item "$PSScriptRoot\..\build\UpgradeProbe.exe","$PSScriptRoot\Verify-Upgrade.ps1" $root
        (Get-FileHash "$PSScriptRoot\..\build\payload\VeeDuplex.exe").Hash | Set-Content "$root\expected.txt" -Encoding ASCII
    }
    Copy-Item -LiteralPath $PSCommandPath -Destination "$root\Test.ps1"
    $secret=ConvertTo-SecureString ('Aa!7'+[guid]::NewGuid().ToString('N')) -AsPlainText -Force
    $configure=$env:QA_ALLOW_USER_MSI -eq 'true'
    $policyChanged=$false
    $keyCreated=$false
    if ($configure -and ($env:GITHUB_REPOSITORY -ne 'thiagoazevedo86/veeduplex' -or
        $os.ProductType -ne 3 -or $os.Caption -notlike '*Windows Server 2025*')) {
        throw 'Only the disposable windows-2025 runner in this repository is eligible'
    }
    $user=New-LocalUser -Name $name -Password $secret -Description 'Ephemeral VeeDuplex CI'
    try {
        $group=Get-LocalGroup -SID 'S-1-5-32-545'
        if (!(Get-LocalGroupMember -Group $group | Where-Object SID -eq $user.SID)) {
            Add-LocalGroupMember -Group $group -Member $user
        }
        $cred=[pscredential]::new("$env:COMPUTERNAME\$name",$secret)
        Start-Service seclogon
        $argsLine='-NoLogo -NoProfile -NonInteractive -File "'+$root+'\Test.ps1" -Guest'
        if ($env:QA_UPGRADE -eq 'true') {$argsLine+=' -Upgrade'}
        if ($branchTest -and $env:QA_UPGRADE -eq 'true') {$argsLine+=' -PackageOnly'}
        if ($env:QA_PREVIOUS -eq 'true') {$argsLine+=' -Previous'}
        if ($env:QA_CONFIRM_FIXTURE -eq 'true' -and $env:QA_UPGRADE -eq 'true' -and $env:QA_PREVIOUS -ne 'true') {$argsLine+=' -ConfirmFixture'}
        if ($configure) {
            if (!(Test-Path -LiteralPath $policy)) {
                New-Item -Path $policy -ErrorAction Stop | Out-Null
                $keyCreated=$true
            }
            if ((Get-Item -LiteralPath $policy).GetValueNames() -contains 'DisableMSI') {
                throw 'Explicit installer policy detected. No override allowed.'
            }
            New-ItemProperty -LiteralPath $policy -Name DisableMSI -PropertyType DWord -Value 0 -ErrorAction Stop | Out-Null
            $policyChanged=$true
            if ((Get-ItemPropertyValue -LiteralPath $policy -Name DisableMSI) -ne 0) {throw 'Policy readback failed'}
            Write-Host 'Temporary per-user MSI test mode active on disposable VM'
        }
        $p=Start-Process -FilePath "$PSHOME\powershell.exe" -Credential $cred -LoadUserProfile -WorkingDirectory $root -ArgumentList $argsLine -PassThru -WindowStyle Hidden
        # Keep a handle open until the child has finished and its exit code is read.
        $child=[Diagnostics.Process]::GetProcessById($p.Id)
        try {
            [void]$child.Handle
            if (!$child.WaitForExit(480000)) {throw 'Guest timed out'}
            $guestExit=$child.ExitCode
        } finally {
            $child.Dispose()
            $p.Dispose()
        }
        Write-Host "Guest: process exit code $guestExit"
        $report="C:\Users\$name\VeeReport.txt"
        if (!(Test-Path $report)) {throw "No guest report, exit $guestExit"}
        $lines=Get-Content $report
        $lines | Where-Object {$_ -cmatch '^((PASS|QA) [a-zA-Z0-9 .,()_+/=-]{1,200}|FAIL code [0-9 ]+)\z'} | ForEach-Object {Write-Host "Guest: $_"}
        if ($guestExit -ne 0) {throw "Guest verification failed with code $guestExit"}
        if ($lines[-1] -ne 'PASS complete') {throw 'Incomplete guest report'}
        if ($env:QA_UPGRADE -eq 'true' -and !($lines -match '^PASS upgrade uninstall ')) {throw 'Missing upgrade proof'}
        if (Test-Path 'HKCU:\Software\Veelix\VeeDuplex') {throw 'Administrator profile changed'}
    } finally {
        try {
            if ($policyChanged) {
                if ((Get-ItemPropertyValue -LiteralPath $policy -Name DisableMSI) -ne 0) {throw 'Policy modified externally'}
                Remove-ItemProperty -LiteralPath $policy -Name DisableMSI
                if ((Get-Item -LiteralPath $policy).GetValueNames() -contains 'DisableMSI') {throw 'Policy cleanup failed'}
            }
            if ($keyCreated) {
                $k=Get-Item -LiteralPath $policy
                if ($k.ValueCount -eq 0 -and $k.SubKeyCount -eq 0) {Remove-Item -LiteralPath $policy}
            }
            if ($policyChanged) {Write-Host 'PASS original installer policy restored'}
        } finally {
            Remove-LocalUser -SID $user.SID
            $secret.Dispose()
            Write-Host 'Temporary account removed'
        }
    }
    return
}

$homeDir=[Environment]::GetFolderPath('UserProfile')
if ($admin -or $identity.Name -notmatch '\\VeeQA[a-f0-9]{10}$' -or
    $identity.Name.Split('\')[-1] -ne (Split-Path $PSScriptRoot -Leaf) -or
    $homeDir -ne "C:\Users\$(Split-Path $PSScriptRoot -Leaf)") {throw 'Unexpected profile'}
$report=Join-Path $homeDir 'VeeReport.txt'
function Record([string]$Message) {Add-Content -LiteralPath $report -Value $Message}
try {
    Record 'PASS standard user token and dedicated profile'
    $local=[Environment]::GetFolderPath('LocalApplicationData')
    $start=[Environment]::GetFolderPath('Programs')
    foreach($folder in $local,$start) {
        if (!$folder.StartsWith("$homeDir\",[StringComparison]::OrdinalIgnoreCase)) {throw 'Unexpected location'}
    }
    $env:TEMP=$env:TMP=Join-Path $local 'Temp'
    [void][IO.Directory]::CreateDirectory($env:TEMP)
    $base=Join-Path $local 'VeeDuplex Desktop'
    $exe=Join-Path $base 'VeeDuplex.exe'
    $link=Join-Path $start 'VeeDuplex Desktop.lnk'
    $key='HKCU:\Software\Veelix\VeeDuplex'
    $current='{6F204AA6-B723-4617-9EEC-3A3A753C94A9}'
    $product=if($Previous){'{EC7BE807-9237-4709-B7D5-FF32897AF78B}'}else{$current}
    $baseline=if($Previous){'0.2.4'}else{'0.2.5'}
    $portable=Join-Path $homeDir ('QA port'+[char]225+'til')
    Expand-Archive "$PSScriptRoot\VeeDuplex-Portable.zip" $portable
    $expected=(Get-FileHash "$portable\VeeDuplex\VeeDuplex.exe").Hash
    $license=(Get-FileHash "$portable\VeeDuplex\LICENSE").Hash
    $installer=New-Object -ComObject WindowsInstaller.Installer
    $shell=New-Object -ComObject WScript.Shell
    function Assert-Context([int]$Expected) {
        $perUser=@($installer.ProductsEx($product,'',2)).Count
        $machine=@($installer.ProductsEx($product,'',4)).Count
        Record "Windows Installer registrations: user=$perUser machine=$machine"
        if ($perUser -ne $Expected -or $machine -ne 0) {throw "Expected $Expected user registrations and no machine registration"}
    }
    function Assert-Clean {
        foreach($target in $base,$link,$key) {
            if (Test-Path -LiteralPath $target) {throw "Unexpected path: $target"}
        }
        Assert-Context 0
    }
    Assert-Clean
    Invoke-TestProgram "$portable\VeeDuplex\VeeDuplex.exe" "--preview ""$homeDir\portable.png"" en"
    if ((Get-Item "$homeDir\portable.png").Length -lt 1024) {throw 'Empty portable preview'}
    Assert-Clean
    Record "PASS portable preview without installation, EXE $expected"
    $sentinels=@('VeeDuplex\profiles\lab-01','VeeDuplex\profiles\lab-02','VeeDuplex\profiles\lab-03','VeeDuplex.UI')
    if (!$Upgrade) {
        foreach($folder in $sentinels) {
            [void][IO.Directory]::CreateDirectory("$local\$folder")
            [IO.File]::WriteAllText("$local\$folder\qa.txt",'sample')
        }
    }
    foreach($phase in 'install','reinstall') {
        Invoke-TestProgram "$PSScriptRoot\VeeDuplex-Setup.exe" '--quiet'
        if ((Get-FileHash $exe).Hash -ne $expected -or (Get-FileHash "$base\LICENSE.txt").Hash -ne $license) {throw 'Payload mismatch'}
        if (!(Test-Path $link) -or $shell.CreateShortcut($link).TargetPath -ne $exe) {throw 'Start shortcut mismatch'}
        if ((Get-ItemProperty $key).Version -ne $baseline) {throw 'Unexpected HKCU version'}
        Assert-Context 1
        Record "PASS $phase exit 0, per-user MSI, HKCU, shortcut, EXE and license"
    }
    Invoke-TestProgram $exe "--preview ""$homeDir\installed.png"" en"
    if ((Get-FileHash "$homeDir\portable.png").Hash -ne (Get-FileHash "$homeDir\installed.png").Hash) {throw 'Preview mismatch'}
    Record 'PASS installed preview matches portable'
    if ($Upgrade) {
        . "$PSScriptRoot\Verify-Upgrade.ps1"
        Record 'PASS complete'
        exit 0
    }
    Invoke-TestProgram "$env:SystemRoot\System32\msiexec.exe" "/x $product /qn /norestart"
    Assert-Clean
    foreach($folder in $sentinels) {
        if ([IO.File]::ReadAllText("$local\$folder\qa.txt") -ne 'sample') {throw 'Sample data changed'}
    }
    Record 'PASS uninstall exit 0, no product residue, all four sample files preserved'
    Record 'PASS complete'
    exit 0
} catch {
    Record "FAIL code $($_.InvocationInfo.ScriptLineNumber) $LASTEXITCODE"
    Record "FAIL line $($_.InvocationInfo.ScriptLineNumber): $($_.Exception.Message)"
    exit 1
}
