param([switch]$Report)
$ErrorActionPreference='Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:QA_INTERACTIVE -ne 'true') {throw 'CI interactive job only'}
function Note([string]$message){
    Write-Host $message
    Add-Content -LiteralPath $env:GITHUB_STEP_SUMMARY -Value "- $message" -Encoding UTF8
}
if($Report){
    $logs=@(Get-WinEvent -ListLog '*SmartScreen*' -ErrorAction SilentlyContinue | Where-Object IsEnabled)
    $count=0
    foreach($log in $logs){
        $events=@(Get-WinEvent -FilterHashtable @{LogName=$log.LogName;StartTime=(Get-Date).AddMinutes(-20)} -ErrorAction SilentlyContinue |
            Where-Object {$_.ToXml() -match 'VeeDuplex-Setup\.exe'})
        $count+=$events.Count
        foreach($event in $events){Note "SmartScreen event ID $($event.Id)"}
    }
    Note "SmartScreen enabled event channels $($logs.Count), matching events $count. Absence of prompts or events is not a reputation verdict."
    return
}
. "$PSScriptRoot\InstallerRunner.ps1"
Assert-InstallerRunner
if(!(Test-InstallerBranch) -or (Get-CimInstance Win32_OperatingSystem).ProductType -ne 3){throw 'Disposable server only'}
$policy=(Get-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\System' -ErrorAction SilentlyContinue).EnableSmartScreen
Note "SmartScreen explicit policy $(if($null -eq $policy){'not configured'}else{$policy})"
$shellSetting=(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer' -ErrorAction SilentlyContinue).SmartScreenEnabled
Note "Explorer SmartScreen configuration $(if(!$shellSetting){'not configured'}else{$shellSetting})"
if(!(Get-Command Get-MpComputerStatus -ErrorAction SilentlyContinue)){Note 'Defender unavailable on this image';throw 'No Defender'}
$s=Get-MpComputerStatus
Note "Defender mode $($s.AMRunningMode), AV $($s.AntivirusEnabled), real time $($s.RealTimeProtectionEnabled), definitions $($s.AntivirusSignatureVersion)"
if(!$s.RealTimeProtectionEnabled){
    Set-MpPreference -DisableRealtimeMonitoring $false
    for($i=0;$i -lt 15;$i++){
        Start-Sleep -Seconds 2
        $s=Get-MpComputerStatus
        if($s.RealTimeProtectionEnabled){break}
    }
}
Note "Defender real time before scans $($s.RealTimeProtectionEnabled)"
if(!$s.AntivirusEnabled -or !$s.RealTimeProtectionEnabled -or $s.AMRunningMode -ne 'Normal'){throw 'Active Defender required'}
$scanner=Join-Path $env:ProgramFiles 'Windows Defender\MpCmdRun.exe'
$ready=$false
for($n=1;$n -le 3;$n++){
    try{
        & $scanner -SignatureUpdate -MMPC
        $exit=$LASTEXITCODE
        $s=Get-MpComputerStatus
        Note "Update attempt $n exit $exit, definitions $($s.AntivirusSignatureVersion), age $($s.AntivirusSignatureAge), real time $($s.RealTimeProtectionEnabled)"
        if($s.RealTimeProtectionEnabled -and $s.AntivirusEnabled -and !$s.DefenderSignaturesOutOfDate -and $s.AntivirusSignatureAge -le 1 -and $exit -eq 0){
            $ready=$true
            break
        }
    }catch{Note "Defender service unavailable during refresh attempt $n"}
    Start-Sleep -Seconds 12
}
if(!$ready){throw 'Unable to verify current signatures and active Defender'}
Expand-Archive "$env:RUNNER_TEMP\previous.zip" "$env:RUNNER_TEMP\baseline-scan"
foreach($file in @("$env:RUNNER_TEMP\baseline-scan\VeeDuplex-Setup.exe","$env:RUNNER_TEMP\baseline-scan\VeeDuplex-Portable.zip","dist\VeeDuplex-Setup.exe","dist\VeeDuplex-Portable.zip","build\ButtonFixture.exe")){
    $p=(Resolve-Path $file).Path
    $hash=(Get-FileHash $p).Hash
    & $scanner -Scan -ScanType 3 -File $p
    if($LASTEXITCODE -ne 0 -or !(Test-Path $p) -or (Get-FileHash $p).Hash -ne $hash){throw 'Defender scan failed or file changed'}
    if(Get-MpThreatDetection | Where-Object {($_.Resources -join ' ').Contains($p)}){throw 'Defender detection recorded'}
    Note "Defender scan completed $([IO.Path]::GetFileName($p)) SHA256 $hash"
}
