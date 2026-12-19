# Only the dedicated hosted guest can run this test. Approve the verified
# setup dialogs and optionally the ordinary file-open confirmation.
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
# Explicit opt-in for a single CI-only fixture. No policy changes, no elevation,
# no interaction with SmartScreen or other programs. Reject unfamiliar prompts.
function Confirm-GuestFixture([switch]$Second) {
    if(!$ConfirmFixture -or $step -ne 0 -or $panel.HasExited){return $false}
    $dialogs=@(Get-GuestDialogs | Where-Object {
        $_.Current.ProcessId -eq $panel.Id -and $_.Current.ClassName -eq '#32770'
    })
    if($dialogs.Count -ne 1){return $false}
    $dlg=$dialogs[0]
    $title=$dlg.Current.Name.Trim()
    $items=$dlg.FindAll([Windows.Automation.TreeScope]::Descendants,[Windows.Automation.Condition]::TrueCondition)
    $copy=($items|ForEach-Object {$_.Current.Name}) -join ' '
    $run=@($items|Where-Object {$_.Current.ControlType -eq [Windows.Automation.ControlType]::Button -and $_.Current.Name -ceq 'Run'})
    $cancel=@($items|Where-Object {$_.Current.Name -ceq 'Cancel'})
    $standard=$title -match '^(Open File|File Download|Opening File)\s*[-\u2013]\s*Security Warning$|^Security Warning$'
    $question=$copy -match 'Are you sure you want to run this software\?|Do you want to run this file\?|Do you want to run this software\?|Do you want to open this file\?'
    $named=$copy.Contains('VeeDuplex-Setup.exe')
    Record "QA confirmation standard $standard question $question filename $named Run $($run.Count) Cancel $($cancel.Count)"
    if($title -match '^[A-Za-z -]{1,55}$'){Record "QA dialog title $title"}
    if(!$standard -or !$question -or !$named -or $run.Count -ne 1 -or $cancel.Count -ne 1 -or
        $copy -match 'SmartScreen|blocked|antivirus|malware|administrator|Run anyway|unblock'){return $false}
    $files=@(Get-ChildItem -Path "$env:TEMP\VeeDuplex-update-*\VeeDuplex-Setup.exe" -File)
    if($files.Count -ne 1){throw 'Ambiguous setup path'}
    $file=$files[0]
    if($file.Directory.Name -notmatch '^VeeDuplex-update-[a-f0-9]{32}$' -or
        $file.Directory.Parent.FullName -ne $env:TEMP -or
        ($file.Directory.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        ($file.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        $file.VersionInfo.FileVersion -ne '0.2.6.0' -or
        (Get-FileHash -LiteralPath $file.FullName).Hash -ne $hash){throw 'Unexpected setup'}
    $zone=Get-Content -LiteralPath $file.FullName -Stream Zone.Identifier
    if($zone -notcontains 'ZoneId=3' -or $zone -notcontains "HostUrl=$($asset.browser_download_url)"){throw 'Unexpected source'}
    $publisher=$copy -match 'publisher could not be verified'
    $dialogId=$dlg.Current.NativeWindowHandle
    Record "QA prompt handle $dialogId publisher $publisher enabled $($run[0].Current.IsEnabled)"
    if(!$run[0].Current.IsEnabled){return $false}
    if($Second){
        if(!$script:firstWindow -or $dialogId -eq $script:firstWindow -or !$dialogId -or !$publisher -or
           $copy -notmatch 'Are you sure you want to run this software\?' -or $file.FullName -cne $script:firstPath){return $false}
        Record 'QA distinct publisher confirmation'
    }else{
        $script:firstWindow=$dialogId
        $script:firstPath=$file.FullName
    }
    $action=$null
    if(!$run[0].TryGetCurrentPattern([Windows.Automation.InvokePattern]::Pattern,[ref]$action)){
        Record 'QA Run has no Invoke provider'
        return $false
    }
    $action.Invoke()
    Record 'QA requested Run for hash verified 0.2.6 fixture'
    return $true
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
$sampled=$false;$observed=$false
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
        if($ConfirmFixture -and $setupProcesses.Count -eq 0){[void](Confirm-GuestFixture)}
    }
    if($sampled -and !$observed -and $timer.Elapsed.TotalSeconds -gt 28){
        $observed=$true
        if($ConfirmFixture -and $setupProcesses.Count -eq 0 -and $script:firstWindow){[void](Confirm-GuestFixture -Second)}
        Record "QA post confirmation panel exited $($panel.HasExited)"
        Write-GuestDialogStatus
        foreach($d in Get-GuestDialogs){
            if($d.Current.ProcessId -ne $panel.Id -or $d.Current.ClassName -ne '#32770'){continue}
            $caption=$d.Current.Name.Trim() -replace '[^a-zA-Z0-9 -]',''
            if($caption.Length -lt 80){Record "QA remaining dialog $caption"}
            $nodes=$d.FindAll([Windows.Automation.TreeScope]::Descendants,[Windows.Automation.Condition]::TrueCondition)
            $words=($nodes|ForEach-Object {$_.Current.Name}) -join ' '
            foreach($word in 'Run','Cancel','Publisher','cannot','blocked','SmartScreen','malware','in use','unknown','error','could not','access','VeeDuplex-Setup.exe','sharing','virus','denied','administrator'){
                if($words.Contains($word)){Record "QA remaining contains $word"}
            }
        }
    }
    if($setupProcesses.Count -ne 1){continue}
    $setupProc=$setupProcesses[0]
    if((Get-FileHash -LiteralPath $setupProc.Path).Hash -ne $hash){throw 'Different installer'}
    if($setupProc.MainWindowTitle -notlike 'VeeDuplex 0.2.6 * Beta'){continue}
    $window=[Windows.Automation.AutomationElement]::FromHandle($setupProc.MainWindowHandle)
    $texts=$window.FindAll([Windows.Automation.TreeScope]::Descendants,[Windows.Automation.Condition]::TrueCondition)
    $message=($texts | ForEach-Object {$_.Current.Name}) -join ' '
    $destination=@($texts | Where-Object {$_.Current.ControlType -eq [Windows.Automation.ControlType]::Edit -and $_.Current.Name -eq 'Destination'})
    if($step -eq 0){
        if(!$message.Contains('Update VeeDuplex') -or $destination.Count -ne 1){continue}
        $value=$destination[0].GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).Current.Value
        if($value -ne $base){throw 'Unexpected update destination'}
    }
    if($step -eq 1 -and !$message.Contains('Open VeeDuplex Desktop from Start.')){continue}
    if(!$panel.WaitForExit(10000) -or $panel.ExitCode -ne 0){throw 'Panel did not exit cleanly'}
    $expectedButton=if($step -eq 0){'Update'}else{'Finish'}
    $ok=@($texts|Where-Object {$_.Current.ControlType -eq [Windows.Automation.ControlType]::Button -and $_.Current.Name -eq $expectedButton})
    if($ok.Count -ne 1){throw 'Unexpected setup dialog'}
    $action=$null
    if(!$ok[0].TryGetCurrentPattern([Windows.Automation.InvokePattern]::Pattern,[ref]$action)){
        Record 'QA setup OK has no Invoke provider'
        throw 'Setup confirmation unavailable'
    }
    $action.Invoke()
    $step++
    Record "QA requested setup confirmation $step"
}
if($step -ne 2 -or !$setupProc.WaitForExit(15000) -or $setupProc.ExitCode -ne 0){throw 'Interactive setup not confirmed'}
Record 'PASS button upgrade completed'
