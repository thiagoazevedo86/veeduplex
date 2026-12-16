param([switch]$Live)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$gac="$env:windir\Microsoft.NET\assembly\GAC_MSIL"
$sma="$gac\System.Management.Automation\v4.0_3.0.0.0__31bf3856ad364e35\System.Management.Automation.dll"
$appx="$gac\Microsoft.Windows.Appx.PackageManager.Commands\v4.0_10.0.0.0__31bf3856ad364e35\Microsoft.Windows.Appx.PackageManager.Commands.dll"
    [void][IO.Directory]::CreateDirectory("$PWD\build")
    & "$fx\csc.exe" /nologo /platform:x64 /out:build\Tests.exe "/r:$sma" "/r:$appx" /r:System.Xml.Linq.dll /r:System.Management.dll /r:System.Runtime.Serialization.dll src\Package.cs src\ProfileStore.cs src\DesktopState.cs src\Engine.cs src\Recovery.cs src\Updates.cs tests\NativeTests.cs
    if($LASTEXITCODE){throw 'Test build failed'}
    if($Live){& .\build\Tests.exe --live}else{& .\build\Tests.exe}
    if($LASTEXITCODE){throw 'Native tests failed'}
} finally {Pop-Location}
