$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
    [void][IO.Directory]::CreateDirectory("$PWD\build\payload")
    [void][IO.Directory]::CreateDirectory("$PWD\dist")
    if (!(Test-Path build\payload\VeeDuplex.exe) -or (Get-FileHash .\VeeDuplex.build.exe).Hash -ne (Get-FileHash .\build\payload\VeeDuplex.exe).Hash) {
        Copy-Item -LiteralPath VeeDuplex.build.exe -Destination build\payload\VeeDuplex.exe -Force
    }
    & .\installer\New-Msi.ps1
    & "$fx\csc.exe" /nologo /platform:x64 /target:winexe /optimize+ /win32manifest:src\app.manifest /win32icon:assets\VeeDuplex.ico /resource:build\VeeDuplex.msi,VeeDuplex.msi /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:dist\VeeDuplex-Setup.exe installer\Setup.cs src\AssemblyInfo.cs
    if($LASTEXITCODE){throw 'Setup build failed'}
} finally {Pop-Location}
