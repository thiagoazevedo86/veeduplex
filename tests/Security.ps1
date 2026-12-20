$ErrorActionPreference='Stop'
foreach($file in 'VeeDuplex.build.exe','dist\VeeDuplex-Setup.exe'){
    $data=[Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes((Resolve-Path $file).Path))
    if($data -notmatch '<requestedExecutionLevel\s+level="asInvoker"\s+uiAccess="false"\s*/>'){throw "Manifest mismatch $file"}
}
function Test-InstallerDatabase {
    $engine=New-Object -ComObject WindowsInstaller.Installer
    $db=$engine.OpenDatabase((Resolve-Path build\VeeDuplex.msi).Path,0)
    $info=$db.SummaryInformation(0)
    if($info.Property(15) -ne 10 -or $info.Property(7) -ne 'x64;1033'){throw 'Wrong MSI flags'}
    function Read-Column([string]$Sql){
        $view=$db.OpenView($Sql)
        [void]$view.Execute()
        while($item=$view.Fetch()){$item.StringData(1)}
        [void]$view.Close()
    }
    if((Read-Column 'SELECT `Name` FROM `_Tables`') -contains 'CustomAction'){throw 'Custom actions forbidden'}
    if((Read-Column 'SELECT `Property` FROM `Property`') -contains 'ALLUSERS'){throw 'Unexpected ALLUSERS'}
    $code=Read-Column "SELECT `Value` FROM `Property` WHERE `Property`='ProductCode'"
    if($code -ne '{E9DF74B8-0A66-4E12-9A63-4EE8B7917EA7}'){throw 'Unexpected product code for 0.2.7'}
    $roots=@(Read-Column 'SELECT `Root` FROM `Registry`')
    if(($roots -join ',') -ne '1,1'){throw "Unexpected registry hives [$roots]"}
    if(@(Read-Column 'SELECT `File` FROM `File`').Count -ne 2){throw 'Unexpected file count'}
    if((Read-Column 'SELECT `Value` FROM `Property` WHERE `Property` = ''UpgradeCode''') -ne '{5D56D3B6-08F6-4F71-9BD6-C5C2D54C3A8A}'){throw 'Upgrade identity mismatch'}
}
Test-InstallerDatabase
foreach($file in Get-ChildItem .github\workflows\*.yml){
    $workflow=Get-Content $file.FullName -Raw
    if($workflow -match '(?m)^\s*(pull_request_target:|[\w-]+:\s*write\s*$)' -or $workflow -notmatch 'persist-credentials: false'){throw 'Review workflow permissions'}
    foreach($line in $workflow.Split([char]10)){
        if($line -match 'uses:' -and $line -notmatch 'uses: actions/[\w-]+@[a-f0-9]{40}(\s|$)'){throw 'Unpinned action'}
    }
}
$catalog=Get-Content src\Language.cs -Raw -Encoding UTF8
$keys=@([regex]::Matches($catalog,'\{"([A-Za-z]+)", new\[\]\{"[^"]+","[^"]+","[^"]+"\}\}') | ForEach-Object {$_.Groups[1].Value})
if($keys.Count -ne 119 -or ($keys | Sort-Object -Unique).Count -ne $keys.Count){throw 'Invalid translations'}
foreach($key in 'recoverAction','pendingRow','pendingHint','unsafeRecovery','blockedHint','timeout','theme','themeError','dark','light','system','installUpdate','zipUpdate','installHint','zipHint','downloading','verifying','handoff','canceling','canceled','installFailed'){
    if($key -cnotin $keys){throw 'Missing update translation'}
}
foreach($match in [regex]::Matches(((Get-Content src\*.cs -Encoding UTF8) -join ' '),'\bT\("([a-zA-Z]+)"\)')){
    if($match.Groups[1].Value -cnotin $keys){throw 'Missing translation'}
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive=[IO.Compression.ZipFile]::OpenRead((Resolve-Path dist\VeeDuplex-Portable.zip).Path)
try {
    foreach($entry in $archive.Entries){
        $path=$entry.FullName.Replace('\','/')
        if($path -notmatch '^VeeDuplex/([a-zA-Z0-9_.-]+/)*([a-zA-Z0-9_.-]+\.(md|png)|LICENSE|VeeDuplex\.exe)?\z' -or $path.Contains('..')){throw 'Unexpected portable payload'}
    }
} finally {$archive.Dispose()}
Write-Host 'PASS asInvoker, limited MSI, workflow checks, translations and portable contents'
