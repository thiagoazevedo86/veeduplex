# Only the dedicated hosted guest can run this test. Approve the verified
# setup's own dialogs only. Never dismiss OS, SmartScreen or policy warnings.
if(!$Guest -or $admin -or $Previous -or $identity.Name -notmatch '\\VeeQA[a-f0-9]{10}$'){throw 'Guest only'}
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
# Inspect child dialogs too. WPF-owned windows need not be desktop root children.
function Get-GuestDialogs {
    $scope=[Windows.Automation.TreeScope]
    $condition=[Windows.Automation.PropertyCondition]::new([Windows.Automation.AutomationElement]::ControlTypeProperty,[Windows.Automation.ControlType]::Window)
    foreach($rootWindow in [Windows.Automation.AutomationElement]::RootElement.FindAll($scope::Children,[Windows.Automation.Condition]::TrueCondition)){
        if($rootWindow.Current.ProcessId -eq $panel.Id -or $rootWindow.Current.Name -like '*VeeDuplex*'){
            $rootWindow
            foreach($childWindow in $rootWindow.FindAll($scope::Descendants,$condition)){$childWindow}
        }
    }
}
function Write-GuestDialogStatus {
    foreach($dlg in Get-GuestDialogs){
        $category=switch -Regex ($dlg.Current.Name){
            '^Open File - Security Warning$' {'Open File confirmation';break}
            'SmartScreen|Windows protected|Publisher|Security|Warning' {'security alert';break}
            'VeeDuplex' {'VeeDuplex';break}
            default {'other'}
        }
        Record "QA dialog $category pid $($dlg.Current.ProcessId) class $($dlg.Current.ClassName -replace '[^a-zA-Z0-9]','')"
    }
    $count=@(Get-Process -Name VeeDuplex-Setup -ErrorAction SilentlyContinue).Count
    Record "QA total setup process count $count"
}
$setup="$PSScriptRoot\NextSetup.exe"
$hash=(Get-FileHash $setup).Hash
$asset=@{name='VeeDuplex-Setup.exe';state='uploaded';digest="sha256:$($hash.ToLowerInvariant())";size=(Get-Item $setup).Length
    browser_download_url='https://github.com/thiagoazevedo86/veeduplex/releases/download/v0.2.6-preview/VeeDuplex-Setup.exe'}
$feed=@{tag_name='v0.2.6-preview';draft=$false;assets=@($asset)}
[IO.File]::WriteAllText("$PSScriptRoot\feed.json",(ConvertTo-Json -InputObject @($feed) -Depth 5))
Copy-Item "$PSScriptRoot\ButtonFixture.exe" $exe -Force
$panel=Start-Process -FilePath $exe -WorkingDirectory $base -PassThru
$timer=[Diagnostics.Stopwatch]::StartNew()
$step=0
$sampled=$false
while($timer.Elapsed.TotalSeconds -lt 70 -and $step -lt 2){
    Start-Sleep -Milliseconds 300
    $setupProcesses=@(Get-Process -Name VeeDuplex-Setup -ErrorAction SilentlyContinue | Where-Object {
        $_.Path -and $_.Path.StartsWith("$env:TEMP\VeeDuplex-update-") -and $_.MainWindowHandle -ne 0
    })
    if(!$sampled -and $timer.Elapsed.TotalSeconds -gt 18){
        $sampled=$true
        $panel.Refresh()
        Record "QA visible setup count $($setupProcesses.Count) panel exited $($panel.HasExited)"
        Write-GuestDialogStatus
    }
    if($setupProcesses.Count -ne 1){continue}
    $setupProc=$setupProcesses[0]
    if((Get-FileHash -LiteralPath $setupProc.Path).Hash -ne $hash){throw 'Different installer'}
    if($setupProc.MainWindowTitle -notlike 'VeeDuplex 0.2.6 * Beta'){continue}
    $window=[Windows.Automation.AutomationElement]::FromHandle($setupProc.MainWindowHandle)
    $texts=$window.FindAll([Windows.Automation.TreeScope]::Descendants,[Windows.Automation.Condition]::TrueCondition)
    $message=($texts | ForEach-Object {$_.Current.Name}) -join ' '
    if($step -eq 0 -and (!$message.Contains('Install VeeDuplex for your Windows account only?') -or !$message.Contains($base))){continue}
    if($step -eq 1 -and !$message.Contains('Installed. Open VeeDuplex Desktop from Start.')){continue}
    if(!$panel.WaitForExit(10000) -or $panel.ExitCode -ne 0){throw 'Panel did not exit cleanly'}
    $ok=@($texts|Where-Object {$_.Current.AutomationId -eq '1' -and $_.Current.Name -eq 'OK'})
    if($ok.Count -ne 1){throw 'Unexpected setup dialog'}
    $ok[0].GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
    $step++
    Record "PASS setup confirmation $step"
}
if($step -ne 2 -or !$setupProc.WaitForExit(15000) -or $setupProc.ExitCode -ne 0){throw 'Interactive setup not confirmed'}
Record 'PASS button upgrade completed'
