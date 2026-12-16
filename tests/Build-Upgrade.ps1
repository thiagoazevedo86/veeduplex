# Create an unpublished upgrade fixture in the disposable checkout only.
$ErrorActionPreference='Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:QA_RUNNER -ne 'github-hosted' -or
    $env:GITHUB_EVENT_NAME -ne 'workflow_dispatch' -or $env:GITHUB_REPOSITORY -ne 'thiagoazevedo86/veeduplex') {
    throw 'Hosted QA only'
}
Push-Location (Split-Path $PSScriptRoot)
try {
    if($env:QA_PREVIOUS -eq 'true'){
        Expand-Archive "$env:RUNNER_TEMP\qa.zip" dist
        Expand-Archive dist\VeeDuplex-Portable.zip build\previous
        [void][IO.Directory]::CreateDirectory("$PWD\build\payload")
        Copy-Item build\previous\VeeDuplex\VeeDuplex.exe build\payload
    } else {
        $oldCode='C6B9EBE4-28B6-4C22-9685-3545299D7034'
        $newCode='24A3EB05-BB2B-4559-93D9-2F5C30962588'
        foreach($path in 'installer\New-Msi.ps1','installer\Setup.cs','src\AssemblyInfo.cs','src\app.manifest'){
            $file=(Resolve-Path $path).Path
            $text=[IO.File]::ReadAllText($file)
            if(!$text.Contains('0.2.2')){throw "Revisit fixture version in $path"}
            if($path.EndsWith('.ps1') -and !$text.Contains($oldCode)){throw 'Unexpected product code'}
            [IO.File]::WriteAllText($file,$text.Replace('0.2.2','0.2.3').Replace($oldCode,$newCode),[Text.Encoding]::UTF8)
        }
        & .\scripts\Build.ps1 -PreviewOnly
        & .\scripts\Build-Installer.ps1
    }
    & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /r:Microsoft.CSharp.dll /out:build\UpgradeProbe.exe tests\UpgradeProbe.cs
    if($LASTEXITCODE){throw 'Probe compile failed'}
    Write-Host "Expected upgrade EXE: $((Get-FileHash build\payload\VeeDuplex.exe).Hash)"
} finally {Pop-Location}
