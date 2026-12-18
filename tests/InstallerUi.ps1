$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    [void][IO.Directory]::CreateDirectory("$PWD\build")
    & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /win32icon:assets\VeeDuplex.ico /main:InstallerUiTests /out:build\InstallerUiTests.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll installer\Setup.cs tests\InstallerUiTests.cs
    if($LASTEXITCODE){throw 'Setup UI test build failed'}
    & .\build\InstallerUiTests.exe
    if($LASTEXITCODE){throw "Setup UI tests failed ($LASTEXITCODE)"}
} finally {Pop-Location}
