# Called by the non-admin guest of Hosted-Install.ps1 only.
if (!$Guest -or $admin -or !$identity.Name.Split('\')[-1].StartsWith('VeeQA')) {throw 'Guest only'}
$newProduct=if($Previous){$current}else{'{AD0B6A66-E3C9-47A4-B881-E0DC1604D33A}'}
$candidate=if($Previous){'0.2.6'}else{'0.2.7'}
$next=Get-Content "$PSScriptRoot\expected.txt" -Raw
$next=$next.Trim()
if ($next -eq $expected -or $next -notmatch '^[A-F0-9]{64}$') {throw 'Need distinct builds'}

function Invoke-ProfileProbe([string]$Mode) {
    $probe=Join-Path $base 'UpgradeProbe.exe'
    [IO.File]::Copy("$PSScriptRoot\UpgradeProbe.exe",$probe,$false)
    try {
        Invoke-TestProgram $probe $Mode
    } catch {
        if(Test-Path "$homeDir\ProbeError.txt"){Record (Get-Content "$homeDir\ProbeError.txt" -Raw)}
        throw
    } finally {Remove-Item -LiteralPath $probe}
}

function Get-ProfileSnapshot {
    foreach($folder in "$local\VeeDuplex\profiles","$local\VeeDuplex.UI","$start\VeeDuplex - Perfis") {
        if (!(Test-Path -LiteralPath $folder -PathType Container)){throw "Missing $folder"}
        $items=@(Get-Item -LiteralPath $folder) + @(Get-ChildItem -LiteralPath $folder -Recurse -Force)
        foreach($item in $items) {
            $acl=(Get-Acl -LiteralPath $item.FullName).Sddl
            $hash=if ($item.PSIsContainer) {'directory'} else {(Get-FileHash -LiteralPath $item.FullName).Hash}
            "$($item.FullName)|$acl|$hash"
        }
    }
}

function Assert-Links {
    $main=$shell.CreateShortcut($link)
    if (!(Test-Path $link) -or $main.TargetPath -ne $exe -or $main.WorkingDirectory.TrimEnd('\') -ne $base -or $main.Arguments) {throw 'Panel shortcut mismatch'}
    $names='Casa','Equipe QA','Estudos','Quarto'
    $colors=2,4,1,3
    foreach($slot in 1..4){
        $file="$start\VeeDuplex - Perfis\VeeDuplex $slot - $($names[$slot-1]).lnk"
        $icon="$local\VeeDuplex.UI\profile-$slot-$($colors[$slot-1]).ico"
        if (!(Test-Path -LiteralPath $file) -or !(Test-Path -LiteralPath $icon)){throw "Missing shortcut or icon $slot"}
        $lnk=$shell.CreateShortcut($file)
        if ($lnk.TargetPath -ne $exe -or $lnk.Arguments -ne "--profile $slot" -or
            $lnk.WorkingDirectory.TrimEnd('\') -ne $base -or ($lnk.IconLocation -replace ',\s*0$', '') -ne $icon) {
            throw "Shortcut mismatch $slot, target=$($lnk.TargetPath), args=$($lnk.Arguments), icon=$($lnk.IconLocation)"
        }
    }
}

function Assert-Upgrade([string]$Stage) {
    Assert-Context 0
    if (@($installer.ProductsEx($newProduct,'',2)).Count -ne 1 -or @($installer.ProductsEx($newProduct,'',4)).Count -ne 0) {
        throw 'Unexpected registration for new MSI'
    }
    if ((Get-ItemProperty $key).Version -ne $candidate -or (Get-Item $exe).VersionInfo.FileVersion -ne "$candidate.0" -or
        (Get-FileHash $exe).Hash -ne $next -or (Get-FileHash "$base\LICENSE.txt").Hash -ne $license) {throw 'Upgrade payload mismatch'}
    if (Compare-Object $before @(Get-ProfileSnapshot)){throw "Profile, settings or shortcut changed after $Stage"}
    Assert-Links
    Invoke-ProfileProbe 'check'
    if (Compare-Object $before @(Get-ProfileSnapshot)){throw "Unexpected writes on profile load after $Stage"}
    Record "PASS $Stage - only $candidate per user, data hashes and ACLs unchanged, three profiles validated, four labels/colors, locale es, panel and four shortcuts with icons"
}

if ((Get-Item $exe).VersionInfo.FileVersion -ne "$baseline.0") {throw 'Unexpected baseline'}
Invoke-ProfileProbe 'seed'
Assert-Links
$before=@(Get-ProfileSnapshot)
Record "PASS $baseline created three synthetic profiles, settings and four links; snapshot entries: $($before.Count)"
if($Previous -or $PackageOnly){
    if($PackageOnly){Record 'QA package upgrade only, interactive button not tested'}
    Invoke-TestProgram "$PSScriptRoot\NextSetup.exe" '--quiet'
}else{
    . "$PSScriptRoot\Button-Upgrade.ps1"
}
Assert-Upgrade 'upgrade'
Invoke-TestProgram "$PSScriptRoot\NextSetup.exe" '--quiet'
Assert-Upgrade 'reinstall'
Invoke-TestProgram "$PSScriptRoot\VeeDuplex-Setup.exe" '--quiet' 1603
Assert-Upgrade 'downgrade rejected with 1603'
Invoke-ProfileProbe 'repair'
Record 'PASS custom link ignored, decline, repair, backup and repeat'
Invoke-TestProgram "$env:SystemRoot\System32\msiexec.exe" "/x $newProduct /qn /norestart"
Assert-Clean
if (@($installer.ProductsEx($newProduct,'',2)).Count -ne 0 -or (Compare-Object $before @(Get-ProfileSnapshot))) {
    throw 'New product residue or loss of user-created data'
}
Record 'PASS upgrade uninstall removed managed shortcut and preserved personal files and profile links'
