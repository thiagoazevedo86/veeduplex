$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
$os = Get-CimInstance Win32_OperatingSystem
$app = Get-Desktop
[pscustomobject]@{
    Windows=$os.Caption
    Build=$os.Version
    Shell=$PSVersionTable.PSVersion.ToString()
    Policy=Get-ExecutionPolicy
    Package=if ($app) {$app.Family} else {'Absent'}
    Version=if ($app) {$app.Version} else {$null}
    Architecture=if ($app) {$app.Architecture} else {$null}
    AppId=if ($app) {$app.AppId} else {$null}
    Executable=if ($app) {$app.Relative} else {$null}
    Candidate=[bool]($app -and $app.Candidate)
    PackageCommand=[bool](Get-Command Invoke-CommandInDesktopPackage -ErrorAction SilentlyContinue)
    DesktopWindows=if ($app) {@(Get-DesktopWindows $app.Exe).Count} else {$null}
    Identity='Unverified'
}
