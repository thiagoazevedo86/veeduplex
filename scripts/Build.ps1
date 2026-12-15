param([switch]$PreviewOnly,[switch]$StorePreview)
$ErrorActionPreference='Stop'
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$gac="$env:windir\Microsoft.NET\assembly\GAC_MSIL"
$sma="$gac\System.Management.Automation\v4.0_3.0.0.0__31bf3856ad364e35\System.Management.Automation.dll"
$appx="$gac\Microsoft.Windows.Appx.PackageManager.Commands\v4.0_10.0.0.0__31bf3856ad364e35\Microsoft.Windows.Appx.PackageManager.Commands.dll"
Push-Location (Split-Path $PSScriptRoot)
try {
    if (!(Test-Path -LiteralPath assets\VeeDuplex.ico)) { & "$PSScriptRoot\Build-Icon.ps1" }
    if($StorePreview){$null=New-Item -ItemType Directory -Force -Path build}
    $target=if($StorePreview){"/out:build\VeeDuplex.Store.exe"}else{"/out:VeeDuplex.build.exe"}
    $defines=if($StorePreview){"/define:STORE_PACKAGE"}else{"/define:DESKTOP_PACKAGE"}
    & "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ $target $defines /win32manifest:src\app.manifest /win32icon:assets\VeeDuplex.ico /resource:assets\VeeDuplex.ico,VeeDuplex.ico "/r:$sma" "/r:$appx" /r:System.Xml.Linq.dll /r:System.Management.dll "/reference:$fx\WPF\PresentationFramework.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\WindowsBase.dll" "/reference:$fx\System.Xaml.dll" /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:Microsoft.CSharp.dll src\*.cs
    if ($LASTEXITCODE) { throw 'Build failed. Close only VeeDuplex before building.' }
    if ($PreviewOnly -or $StorePreview) { return }
    if (Get-Process VeeDuplex -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq (Join-Path $PWD 'VeeDuplex.exe')}) {
        throw 'Close VeeDuplex from its tray menu before replacing the executable.'
    }
    Copy-Item -LiteralPath .\VeeDuplex.build.exe -Destination .\VeeDuplex.exe -Force
} finally { Pop-Location }
