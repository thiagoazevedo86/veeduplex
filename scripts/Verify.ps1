$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    & .\scripts\Build.ps1 -PreviewOnly
    & .\scripts\Test-Native.ps1
    & .\scripts\Build-Installer.ps1
    & .\scripts\Package.ps1
    & .\tests\Security.ps1
    & .\scripts\Prepare-Release.ps1 | Out-Null
    $probe=Join-Path 'build' ('tamper-'+[guid]::NewGuid().ToString('N'))
    $null=New-Item -ItemType Directory -Path $probe
    Copy-Item -Path dist\SHA256SUMS.txt,dist\VeeDuplex-Setup.exe -Destination $probe
    Set-Content -LiteralPath "$probe\VeeDuplex-Portable.zip" -Value 'corrupted fixture' -Encoding ASCII
    try {
        & .\scripts\Prepare-Release.ps1 -Directory $probe
        throw 'Tampered ZIP was accepted'
    } catch {
        if($_.Exception.Message -ne 'Checksum mismatch for VeeDuplex-Portable.zip'){throw}
    }
    $setup=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$PWD\dist\VeeDuplex-Setup.exe"))
    $msi=$setup.GetManifestResourceStream('VeeDuplex.msi')
    if(!$msi){throw 'No embedded MSI'}
    try {
        if((Get-FileHash -InputStream $msi).Hash -ne (Get-FileHash build\VeeDuplex.msi).Hash){throw 'Embedded MSI mismatch'}
    } finally {$msi.Dispose()}
    $sums=Get-Content dist\SHA256SUMS.txt
    if($sums.Count -ne 2){throw 'Invalid checksum count'}
    foreach($name in 'VeeDuplex-Setup.exe','VeeDuplex-Portable.zip'){
        if($sums -notcontains ((Get-FileHash "dist\$name").Hash+'  '+$name)){throw "Invalid checksum for $name"}
    }
    $dir=Join-Path $PWD ('build\QA port'+[char]225+'til '+[guid]::NewGuid().ToString('N'))
    Expand-Archive dist\VeeDuplex-Portable.zip $dir
    $root=Join-Path $dir 'VeeDuplex'
    if((Get-FileHash "$root\LICENSE").Hash -ne (Get-FileHash LICENSE).Hash){throw 'License mismatch'}
    if((Get-FileHash "$root\VeeDuplex.exe").Hash -ne (Get-FileHash VeeDuplex.build.exe).Hash){throw 'Portable mismatch'}
    foreach($guide in Get-ChildItem "$root\README*.md"){
        foreach($link in [regex]::Matches([IO.File]::ReadAllText($guide.FullName),'\]\(([^)]+)\)')){
            $target=$link.Groups[1].Value
            if($target -notmatch '^https://' -and !(Test-Path -LiteralPath (Join-Path $root $target))){throw "Broken link $target"}
        }
    }
    Add-Type -AssemblyName System.Drawing
    foreach($mode in '--preview','--preview-edit','--preview-about'){
        $hashes=@()
        foreach($lang in 'pt','en','es'){
            $png="$dir\$lang$mode.png"
            $p=Start-Process "$root\VeeDuplex.exe" -ArgumentList "$mode ""$png"" $lang" -WindowStyle Hidden -PassThru
            if(!$p.WaitForExit(30000) -or $p.ExitCode -ne 0){throw "Preview failed $lang"}
            $image=[Drawing.Image]::FromFile($png)
            try {if($image.Width -ne 484 -or $image.Height -lt 300){throw 'Unexpected dimensions'}} finally {$image.Dispose()}
            $hashes+=(Get-FileHash $png).Hash
        }
        if(($hashes | Sort-Object -Unique).Count -ne 3){throw "Duplicate translations $mode"}
    }
    Write-Host 'Verified MSI payload, checksums, portable license, links and nine previews.'
} finally {Pop-Location}
