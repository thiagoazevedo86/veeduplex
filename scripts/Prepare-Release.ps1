# Offline only. Run from a reviewed checkout after Verify.ps1 or pass an extracted QA directory.
param([string]$Directory=(Join-Path (Split-Path $PSScriptRoot) 'dist'))
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$tag='v0.2.7-preview'
if(!([IO.File]::ReadAllText("$root\src\AssemblyInfo.cs").Contains('AssemblyInformationalVersion("0.2.7-preview")'))){throw 'Review release version'}
$names=@('VeeDuplex-Setup.exe','VeeDuplex-Portable.zip')
$lines=@(Get-Content -LiteralPath (Join-Path $Directory 'SHA256SUMS.txt') -Encoding ASCII)
if($lines.Count -ne 2){throw 'Unexpected manifest'}
foreach($name in $names){
    $path=(Resolve-Path -LiteralPath (Join-Path $Directory $name)).Path
    $hash=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    if($lines -cnotcontains "$hash  $name"){throw "Checksum mismatch for $name"}
    if($name -like '*.exe' -and [Diagnostics.FileVersionInfo]::GetVersionInfo($path).FileVersion -ne '0.2.7.0'){throw 'Setup version mismatch'}
}
$notes=Get-Content -LiteralPath "$root\docs\release-preview.md" -Raw -Encoding UTF8
if(!$notes.Contains($tag)){throw 'Unexpected release notes'}
$notes.TrimEnd()+"`n`n~~~text`n"+($lines -join "`n")+"`n~~~"
