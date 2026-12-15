# Unsigned MSIX. No registration, installation, certificate generation or submission.
[CmdletBinding(DefaultParameterSetName='Reserved')]
param(
    [Parameter(Mandatory,ParameterSetName='Test')][switch]$TestIdentity,
    [Parameter(Mandatory,ParameterSetName='Reserved')][ValidatePattern('^[A-Za-z0-9.-]{3,50}$')][string]$IdentityName,
    [Parameter(Mandatory,ParameterSetName='Reserved')][ValidatePattern('^CN=.+')][string]$Publisher,
    [Parameter(Mandatory,ParameterSetName='Reserved')][ValidateNotNullOrEmpty()][string]$PublisherDisplayName
)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Push-Location (Split-Path $PSScriptRoot)
try {
    $sdk=Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\bin'
    $tool=Get-ChildItem -Path "$sdk\10.*\x64\makeappx.exe" -File |
        Where-Object {[version]$_.Directory.Parent.Name -ge [version]'10.0.22000.0'} |
        Sort-Object {[version]$_.Directory.Parent.Name} -Descending | Select-Object -First 1
    if(!$tool){throw 'Install Windows 11 SDK with MakeAppx'}
    $tools=$tool.DirectoryName
    $work=Join-Path $PWD ('build\msix-'+[guid]::NewGuid().ToString('N'))
    $stage="$work\payload"
    $null=New-Item -ItemType Directory -Path "$stage\Assets" -Force
    & .\scripts\Build.ps1 -StorePreview
    Copy-Item build\VeeDuplex.Store.exe "$stage\VeeDuplex.exe"
    Copy-Item LICENSE "$stage\LICENSE.txt"
    [xml]$xml=Get-Content store\AppxManifest.xml -Encoding UTF8 -Raw
    $identity=$xml.Package.Identity
    if(!$TestIdentity){
        if($IdentityName -eq $identity.Name -or $Publisher -eq $identity.Publisher -or !$PublisherDisplayName.Trim()){throw 'Use the exact reserved Store identity'}
        $identity.Name=$IdentityName
        $identity.Publisher=$Publisher
        $xml.Package.Properties.PublisherDisplayName=$PublisherDisplayName
    }
    $version=[version]$identity.Version
    if($version.Revision -ne 0 -or $version.Major -eq 0){throw 'Store version must start at 1 and end in .0'}
    if($version.Build -lt 0){throw "Invalid Store package version"}
    $xml.Save("$stage\AppxManifest.xml")
    $source=[Drawing.Image]::FromFile("$PWD\assets\VeeDuplex.png")
    try {
        foreach($size in 44,50,150){
            $name=if($size -eq 50){'StoreLogo'}else{"Square${size}x${size}Logo"}
            $bitmap=New-Object Drawing.Bitmap($source,$size,$size)
            try{$bitmap.Save("$stage\Assets\$name.png",[Drawing.Imaging.ImageFormat]::Png)}
            finally{$bitmap.Dispose()}
        }
    } finally {$source.Dispose()}
    $file=if($TestIdentity){'TEST-ONLY.msix'}else{'VeeDuplex.msix'}
    $package="$work\$file"
    & $tool.FullName pack /d $stage /p $package /o
    if($LASTEXITCODE){throw 'MSIX validation failed'}
    & $tool.FullName unpack /p $package /d "$work\unpacked" /o
    if($LASTEXITCODE){throw 'Cannot verify package'}
    $files=@('AppxManifest.xml','LICENSE.txt','VeeDuplex.exe','Assets\StoreLogo.png','Assets\Square44x44Logo.png','Assets\Square150x150Logo.png')
    if(@(Get-ChildItem $stage -Recurse -File).Count -ne $files.Count){throw 'Unexpected payload'}
    foreach($f in $files){
        if((Get-FileHash "$stage\$f").Hash -ne (Get-FileHash "$work\unpacked\$f").Hash){throw "Payload mismatch: $f"}
    }
    if($TestIdentity){
        foreach($mode in '--preview','--preview-edit'){
            foreach($lang in 'en','pt','es'){
                $shot="$work\$lang$mode.png"
                $p=Start-Process "$work\unpacked\VeeDuplex.exe" -WindowStyle Hidden -PassThru -ArgumentList "$mode ""$shot"" $lang"
                if(!$p.WaitForExit(30000) -or $p.ExitCode -ne 0 -or !(Test-Path -LiteralPath $shot)){throw "Preview failed: $lang $mode"}
            }
        }
    }
    Write-Host "Verified unsigned $file $version ($($tool.Directory.Parent.Name))"
    Get-FileHash $package | Format-List
} finally {Pop-Location}
