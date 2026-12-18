$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $support='https://github.com/sponsors/thiagoazevedo86'
    if((Get-Content .github/FUNDING.yml -Raw).Trim() -cne 'github: [thiagoazevedo86]'){throw 'Unexpected funding account'}
    foreach($file in 'README.md','README.pt-BR.md','README.es.md','src/About.cs','site/public/index.html'){
        $target=if($file.EndsWith('.cs')){'Visit("'+$support+'")'}elseif($file.EndsWith('.html')){'id="give" href="'+$support+'" target="_blank" rel="noopener noreferrer"'}else{']('+$support+')'}
        if(!(Get-Content -Raw -LiteralPath $file).Contains($target)){throw "Invalid Sponsors link in $file"}
    }
    Write-Host 'PASS GitHub Sponsors destinations'
    & .\scripts\Build.ps1 -PreviewOnly
    & .\scripts\Test-Native.ps1
    & .\tests\InstallerUi.ps1
    & .\tests\RefreshUi.ps1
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
    # Exercise both label formats in memory, without opening the user's panel or settings.
    $panel=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$root\VeeDuplex.exe")).GetType('Duplex',$true)
    $legacy=[string[]]@('Casa','Equipe','Estudos','2','4','1')
    $labels=[string[]]@('A','B','C','Profile 4')
    $colors=[int[]]@(0,1,2,4)
    $custom=[bool[]]::new(4)
    $read=$panel.GetMethod('ReadLabels',[Reflection.BindingFlags]'NonPublic,Static')
    $read.Invoke($null,@($legacy,$labels,$colors,$custom))
    if(($labels -join ',') -ne 'Casa,Equipe,Estudos,Profile 4' -or ($colors -join ',') -ne '2,4,1,4' -or $custom[3]){throw 'Legacy labels changed'}
    $saved=$panel.GetMethod('LabelLines',[Reflection.BindingFlags]'NonPublic,Static').Invoke($null,@($labels,$colors,3,'Projetos',5))
    if(($saved -join ',') -ne 'Casa,Equipe,Estudos,2,4,1,Projetos,5'){throw 'Profile 4 overwrote legacy labels'}
    $read.Invoke($null,@($saved,$labels,$colors,$custom))
    if($labels[3] -ne 'Projetos' -or $colors[3] -ne 5 -or !$custom[3]){throw 'Profile 4 labels lost'}
    Write-Host 'PASS label migration and profile 4 round trip'
    foreach($guide in Get-ChildItem "$root\README*.md"){
        foreach($link in [regex]::Matches([IO.File]::ReadAllText($guide.FullName),'\]\(([^)]+)\)')){
            $target=$link.Groups[1].Value
            if($target -notmatch '^https://' -and !(Test-Path -LiteralPath (Join-Path $root $target))){throw "Broken link $target"}
        }
    }
    Add-Type -AssemblyName System.Drawing
    $priorTheme=$env:VEEDUPLEX_PREVIEW_THEME
    $screens=New-Item -ItemType Directory -Force -Path 'build/screens'
    try{
    foreach($mode in '--preview','--preview-edit','--preview-about','--preview-update','--preview-tray','--preview-create','--preview-compat','--preview-download'){
        $hashes=@()
        foreach($theme in 'light','dark'){
        $env:VEEDUPLEX_PREVIEW_THEME=$theme
        foreach($lang in 'pt','en','es'){
            $png="$dir\$lang-$theme$mode.png"
            $p=Start-Process "$root\VeeDuplex.exe" -ArgumentList "$mode ""$png"" $lang" -WindowStyle Hidden -PassThru
            if(!$p.WaitForExit(30000) -or $p.ExitCode -ne 0){throw "Preview failed $lang"}
            $image=[Drawing.Image]::FromFile($png)
            try {if($mode -eq '--preview-tray'){if($image.Width -lt 90 -or $image.Height -lt 110){throw 'Empty tray preview'}}elseif($image.Width -ne 484 -or $image.Height -lt $(if($mode -in "--preview-create","--preview-compat"){100}else{300})){throw "Unexpected dimensions $mode $lang $theme $($image.Width)x$($image.Height)"}} finally {$image.Dispose()}
            Copy-Item -LiteralPath $png -Destination $screens.FullName -Force
            $hashes+=(Get-FileHash $png).Hash
        }
        }
        if(($hashes | Sort-Object -Unique).Count -ne 6){throw "Duplicate translations $mode"}
    }
    } finally {$env:VEEDUPLEX_PREVIEW_THEME=$priorTheme}
    Write-Host 'Verified MSI payload, checksums, portable license, links and 48 themed previews.'
} finally {Pop-Location}
