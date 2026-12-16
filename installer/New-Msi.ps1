# Windows PowerShell 5.1 x64. Build only, no installation or registration.
$ErrorActionPreference='Stop'
$version='0.2.3'
$product='{7BAD7C56-2297-4295-9137-04BDB46458F0}'
$upgrade='{5D56D3B6-08F6-4F71-9BD6-C5C2D54C3A8A}'
$root=Split-Path $PSScriptRoot
$work=Join-Path $root ('build\msi-'+[guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($work)
Push-Location $work
try {
    Copy-Item "$root\build\payload\VeeDuplex.exe","$root\LICENSE" .
    $app=Get-Item VeeDuplex.exe
    if($app.VersionInfo.FileVersion -ne "$version.0"){throw 'Payload version mismatch'}
    @'
.Set Cabinet=on
.Set Compress=on
.Set CompressionType=MSZIP
.Set CabinetNameTemplate=payload.cab
.Set DiskDirectoryTemplate=.
.Set MaxDiskSize=0
VeeDuplex.exe VeeApp
LICENSE VeeLicense
'@ | Set-Content payload.ddf -Encoding ASCII
    & "$env:windir\System32\makecab.exe" /F payload.ddf
    if($LASTEXITCODE -or !(Test-Path payload.cab)){throw 'CAB build failed'}

    $engine=New-Object -ComObject WindowsInstaller.Installer
    $db=$engine.OpenDatabase("$work\VeeDuplex.msi",3)
    # Windows Installer archive format. The third row identifies the table and keys.
    function Add-Table([string]$Name,[string]$Columns,[string]$Types,[string[]]$Rows,[string]$Keys=''){
        if(!$Keys){$Keys=$Columns.Split(';')[0]}
        foreach($row in $Rows){
            if($row.Split(';').Length -ne $Columns.Split(';').Length){throw "Bad column count in $Name"}
        }
        $lines=@($Columns,$Types,"$Name;$Keys")+$Rows
        [IO.File]::WriteAllLines("$work\$Name.idt",[string[]](($lines -replace ';',[char]9) -replace 'PRODUCTS~NEWER','PRODUCTS;NEWER'),[Text.Encoding]::ASCII)
        try {$db.Import($work,"$Name.idt")} catch {throw "Import $Name failed: $_"}
    }
    function Add-Stream([string]$Sql,[string]$Name,[string]$File){
        $view=$db.OpenView($Sql)
        $record=$engine.CreateRecord(2)
        $record.StringData(1)=$Name
        $record.SetStream(2,$File)
        $view.Execute($record)
        $view.Close()
    }
    Add-Table Property 'Property;Value' 's72;l0' @(
        "ProductCode;$product","UpgradeCode;$upgrade","ProductVersion;$version",
        'ProductName;VeeDuplex','ProductLanguage;1033','Manufacturer;Veelix',
        'ARPNOMODIFY;1','ARPPRODUCTICON;VeeIcon','MSIRESTARTMANAGERCONTROL;Disable',
        'SecureCustomProperties;OLDERPRODUCTS~NEWERPRODUCTS'
    )
    Add-Table Directory 'Directory;Directory_Parent;DefaultDir' 's72;S72;l255' @(
        'TARGETDIR;;SourceDir','LocalAppDataFolder;TARGETDIR;.','ProgramMenuFolder;TARGETDIR;.',
        'INSTALLDIR;LocalAppDataFolder;VEEDUP~1|VeeDuplex Desktop'
    )
    Add-Table Feature 'Feature;Feature_Parent;Title;Description;Display;Level;Directory_;Attributes' 's38;S38;L64;L255;I2;i2;S72;i2' @(
        'Main;;VeeDuplex;;1;1;;0'
    )
    # 256 = x64, 4 = HKCU key path. Keep the original component identities.
    Add-Table Component 'Component;ComponentId;Directory_;Attributes;Condition;KeyPath' 's72;S38;s72;i2;S255;S72' @(
        'Panel;{5274B407-65E5-44E2-94CA-B371ED12922C};INSTALLDIR;260;;Ver',
        'Shortcut;{BB2DACFC-0E39-4E70-A93E-6D8795513640};ProgramMenuFolder;260;;Menu'
    )
    Add-Table FeatureComponents 'Feature_;Component_' 's38;s72' @('Main;Panel','Main;Shortcut') 'Feature_;Component_'
    Add-Table Registry 'Registry;Root;Key;Name;Value;Component_' 's72;i2;l255;L255;L0;s72' @(
        'Ver;1;Software\Veelix\VeeDuplex;Version;[ProductVersion];Panel',
        'Menu;1;Software\Veelix\VeeDuplex;StartMenu;1;Shortcut'
    )
    Add-Table File 'File;Component_;FileName;FileSize;Version;Language;Attributes;Sequence' 's72;s72;l255;i4;S72;S20;I2;i2' @(
        "VeeApp;Panel;VEEDUP~1.EXE|VeeDuplex.exe;$($app.Length);$version.0;0;512;1",
        "VeeLicense;Panel;LICENSE.txt;$((Get-Item LICENSE).Length);;;512;2"
    )
    Add-Table Media 'DiskId;LastSequence;DiskPrompt;Cabinet;VolumeLabel;Source' 'i2;i4;L64;S255;S32;S72' @('1;2;;#payload.cab;;')
    Add-Table RemoveFile 'FileKey;Component_;FileName;DirProperty;InstallMode' 's72;s72;L255;s72;i2' @('EmptyApp;Panel;;INSTALLDIR;2')
    Add-Table Icon 'Name;Data' 's72;v0' @()
    Add-Table Shortcut 'Shortcut;Directory_;Name;Component_;Target;Arguments;Description;Hotkey;Icon_;IconIndex;ShowCmd;WkDir' 's72;s72;l128;s72;s72;S255;L255;I2;S72;I2;I2;S72' @(
        'StartLink;ProgramMenuFolder;VEEDUP~1|VeeDuplex Desktop;Shortcut;[INSTALLDIR]VeeDuplex.exe;;;;VeeIcon;0;1;INSTALLDIR'
    )
    Add-Table Upgrade 'UpgradeCode;VersionMin;VersionMax;Language;Attributes;Remove;ActionProperty' 's38;S20;S20;S255;i4;S255;s72' @(
        "$upgrade;;$version;;1;;OLDERPRODUCTS","$upgrade;$version;;;2;;NEWERPRODUCTS"
    ) 'UpgradeCode;VersionMin;VersionMax;Language;Attributes'
    Add-Table LaunchCondition 'Condition;Description' 's255;l255' @(
        'Installed OR (VersionNT64 AND NOT ALLUSERS);Install for the current user on x64 Windows.',
        'Installed OR NOT NEWERPRODUCTS;A newer version of VeeDuplex is installed.'
    )
    Add-Table InstallExecuteSequence 'Action;Condition;Sequence' 's72;S255;I2' @(
        'FindRelatedProducts;;25','LaunchConditions;;100','CostInitialize;;800','FileCost;;900',
        'CostFinalize;;1000','MigrateFeatureStates;;1200','InstallValidate;;1400','InstallInitialize;;1500',
        'RemoveExistingProducts;OLDERPRODUCTS;1501','ProcessComponents;;1600','UnpublishFeatures;;1800',
        'RemoveRegistryValues;;2600','RemoveShortcuts;;3200','RemoveFiles;;3500','InstallFiles;;4000',
        'CreateShortcuts;;4500','WriteRegistryValues;;5000','RegisterUser;;6000','RegisterProduct;;6100',
        'PublishFeatures;;6300','PublishProduct;;6400','InstallFinalize;;6600'
    )
    Add-Stream 'INSERT INTO `_Streams` (`Name`, `Data`) VALUES (?, ?)' 'payload.cab' "$work\payload.cab"
    Add-Stream 'INSERT INTO `Icon` (`Name`, `Data`) VALUES (?, ?)' 'VeeIcon' "$root\assets\VeeDuplex.ico"
    $info=$db.SummaryInformation(12)
    $info.Property(1)=1252
    $info.Property(2)='Installation Database'
    $info.Property(3)='VeeDuplex'
    $info.Property(4)='Veelix'
    $info.Property(7)='x64;1033'
    $info.Property(9)=[guid]::NewGuid().ToString('B').ToUpperInvariant()
    $info.Property(14)=500
    $info.Property(15)=10
    $info.Property(18)='VeeDuplex MSI builder'
    $info.Property(19)=2
    $info.Persist()
    $db.Commit()
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($info)
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($db)
    Copy-Item "$work\VeeDuplex.msi" "$root\build\VeeDuplex.msi" -Force
} finally {Pop-Location}
