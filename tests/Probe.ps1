# Compare ordinary setup cancellation with Windows attachment cancellation.
param([switch]$Guest,[switch]$Attachment)
$ErrorActionPreference='Stop'
$id=[Security.Principal.WindowsIdentity]::GetCurrent()
$admin=([Security.Principal.WindowsPrincipal]::new($id)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if(!$Guest -and !$Attachment){
    if(!$admin -or $env:GITHUB_ACTIONS -ne 'true' -or $env:HOST_KIND -ne 'github-hosted' -or
       $env:GITHUB_REPOSITORY -ne 'thiagoazevedo86/veeduplex' -or $env:GITHUB_ACTOR -ne 'thiagoazevedo86' -or
       $env:GITHUB_EVENT_NAME -ne 'pull_request' -or $env:SOURCE_BRANCH -ne 'codex/diagnose-attachment-cancel'){throw 'Disposable diagnostic runner only'}
    $name='VeeQA'+[guid]::NewGuid().ToString('N').Substring(0,10)
    $root=New-Item -ItemType Directory "$env:PUBLIC\$name"
    Copy-Item dist\VeeDuplex-Setup.exe,VeeDuplex.build.exe,$PSCommandPath $root
    $secret=ConvertTo-SecureString ('Aa!7'+[guid]::NewGuid().ToString('N')) -AsPlainText -Force
    $user=New-LocalUser -Name $name -Password $secret
    try{
        $group=Get-LocalGroup -SID 'S-1-5-32-545'
        if(!(Get-LocalGroupMember -Group $group|Where-Object SID -eq $user.SID)){Add-LocalGroupMember -Group $group -Member $user}
        Start-Service seclogon
        $cred=[pscredential]::new("$env:COMPUTERNAME\$name",$secret)
        $argsLine='-NoProfile -NonInteractive -File "'+$root.FullName+'\Probe.ps1" -Guest'
        $proc=Start-Process "$PSHOME\powershell.exe" -ArgumentList $argsLine -Credential $cred -WorkingDirectory $root.FullName -LoadUserProfile -PassThru -WindowStyle Hidden
        $waiter=[Diagnostics.Process]::GetProcessById($proc.Id)
        [void]$waiter.Handle
        if(!$waiter.WaitForExit(120000)){throw 'Diagnostic timeout'}
        Get-Content "C:\Users\$name\probe.log" | Where-Object {$_ -match '^QA [A-Za-z0-9 =.,-]{1,180}$'}
        if($waiter.ExitCode -ne 0){throw 'Diagnostic failed'}
    }finally{Remove-LocalUser -Name $name;Write-Host 'Temporary user removed'}
    exit 0
}
if($admin -or $id.Name -notmatch '\\VeeQA[a-f0-9]{10}$' -or $PSScriptRoot -ne "$env:PUBLIC\$env:USERNAME"){throw 'Standard guest only'}
function Note($line){Add-Content "$HOME\probe.log" "QA $line"}
try{
    $file="$PSScriptRoot\VeeDuplex-Setup.exe"
    if((Get-Item $file).VersionInfo.FileVersion -ne '0.2.5.0'){throw 'Incorrect setup'}
    if($Attachment){
        Add-Type -AssemblyName PresentationFramework
        $asm=[Reflection.Assembly]::LoadFrom("$PSScriptRoot\VeeDuplex.build.exe")
        $t=$asm.GetType('Updates')
        $offerType=$asm.GetType('Updates+Offer')
        $offer=[Activator]::CreateInstance($offerType,$true)
        $info=@{Hash=(Get-FileHash $file).Hash.ToLowerInvariant();Size=[int](Get-Item $file).Length;Version=[version]'0.2.5';Url='https://github.com/thiagoazevedo86/veeduplex/releases/download/v0.2.5-preview/VeeDuplex-Setup.exe'}
        foreach($key in $info.Keys){$offerType.GetField($key,'NonPublic,Instance').SetValue($offer,$info[$key])}
        $owner=New-Object Windows.Window
        $owner.Title='QA owner'
        $owner.Show()
        $hwnd=[Windows.Interop.WindowInteropHelper]::new($owner).Handle
        try{
            $t.GetMethod('StartSetup',[Reflection.BindingFlags]'NonPublic,Static').Invoke($null,[object[]]@([string]$file,$offer,[IntPtr]$hwnd))
            throw 'Unexpected success'
        }catch{
            $ex=$_.Exception.GetBaseException()
            Note "Attachment returned $($ex.GetType().Name)"
            if($ex -isnot [IO.IOException]){throw}
            exit 0
        }
    }
    Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
    $initial=(Get-FileHash $file).Hash
    Note "Session $([Diagnostics.Process]::GetCurrentProcess().SessionId) interactive $([Environment]::UserInteractive)"
    foreach($mode in 'setup','attachment'){
        if($mode -eq 'setup'){$p=Start-Process $file -PassThru}
        else{$p=Start-Process "$PSHOME\powershell.exe" -ArgumentList ('-NoProfile -STA -File "'+$PSCommandPath+'" -Attachment') -PassThru -WindowStyle Hidden}
        $until=[datetime]::UtcNow.AddSeconds(30)
        do{
            Start-Sleep -Milliseconds 500
            $windows=[Windows.Automation.PropertyCondition]::new([Windows.Automation.AutomationElement]::ControlTypeProperty,[Windows.Automation.ControlType]::Window)
            $dialogs=@(foreach($win in [Windows.Automation.AutomationElement]::RootElement.FindAll([Windows.Automation.TreeScope]::Children,$windows)){
                if($win.Current.ProcessId -ne $p.Id){continue}
                if($win.Current.ClassName -eq '#32770'){$win}
                foreach($child in $win.FindAll([Windows.Automation.TreeScope]::Descendants,$windows)){
                    if($child.Current.ProcessId -eq $p.Id -and $child.Current.ClassName -eq '#32770'){$child}
                }
            })
        }until($dialogs.Count -or $p.HasExited -or [datetime]::UtcNow -gt $until)
        if($dialogs.Count -ne 1){throw 'Ambiguous dialog'}
        Start-Sleep -Seconds 15
        $dlg=$dialogs[0]
        $items=$dlg.FindAll([Windows.Automation.TreeScope]::Descendants,[Windows.Automation.Condition]::TrueCondition)
        $body=($items|ForEach-Object {$_.Current.Name}) -join ' '
        if($mode -eq 'setup'){
            if($dlg.Current.Name -notlike 'VeeDuplex 0.2.5 * Beta' -or !$body.Contains('Install VeeDuplex for your Windows account only?')){throw 'Not setup'}
        }elseif($dlg.Current.Name.Trim() -notmatch '^(File Download|Open File) - Security Warning$' -or !$body.Contains('VeeDuplex-Setup.exe')){throw 'Unrecognized attachment'}
        foreach($node in $items){
            if($node.Current.ControlType.Id -eq 50000 -or $node.Current.Name -match '^(Cancel|OK|Run)){
                $label=$node.Current.Name -replace '[^A-Za-z]',''
                if($label -notin 'Cancel','Run','OK','Close'){ $label='Other' }
                $provider=$null
                $invokable=$node.TryGetCurrentPattern([Windows.Automation.InvokePattern]::Pattern,[ref]$provider)
                Note "$mode $label Invoke $invokable"
                Note "$mode button $label type $($node.Current.ControlType.Id) id $($node.Current.AutomationId -replace '[^0-9]','') enabled $($node.Current.IsEnabled)"
            }
        }
        $cancel=@($items|Where-Object {$_.Current.Name.Trim().Replace('&','') -ceq 'Cancel' -and (($_.Current.ControlType.Id -eq 50000 -and $mode -eq 'attachment') -or ($_.Current.AutomationId -eq '2' -and $_.Current.ClassName -eq 'Button'))})
        if($cancel.Count -ne 1 -or !$cancel[0].Current.IsEnabled){throw 'No cancel'}
        Note "$mode cancel enabled True offscreen $($cancel[0].Current.IsOffscreen) focus $($cancel[0].Current.HasKeyboardFocus)"
        $supported=($cancel[0].GetSupportedPatterns()|ForEach-Object {$_.ProgrammaticName.Split('.')[0]}) -join ','
        Note "$mode patterns $supported"
        if($supported -match 'InvokePattern'){
            $cancel[0].GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
        }elseif($mode -eq 'setup'){
            Note 'setup no Invoke available - use normal window close'
            if(!$p.CloseMainWindow()){throw 'Cannot close setup'}
        }else{
            Note 'attachment no Invoke available - request close via WindowPattern'
            $dlg.GetCurrentPattern([Windows.Automation.WindowPattern]::Pattern).Close()
        }
        if(!$p.WaitForExit(12000)){Note "$mode still open";throw 'Cancel ineffective'}
        Note "$mode exit $($p.ExitCode)"
        if(($mode -eq 'setup' -and $p.ExitCode -ne 1602) -or ($mode -eq 'attachment' -and $p.ExitCode -ne 0)){throw 'Unexpected exit'}
    }
    if((Test-Path 'HKCU:\Software\Veelix\VeeDuplex') -or (Get-Process VeeDuplex-Setup -ErrorAction SilentlyContinue)){throw 'Unexpected installation'}
    if((Get-FileHash $file).Hash -ne $initial){throw 'Unexpected change'}
    Note 'PASS setup hash unchanged'
    Note 'PASS no registration or lingering installer'
}catch{Note "failure line $($_.InvocationInfo.ScriptLineNumber) $($_.Exception.GetBaseException().GetType().Name)";exit 1}
){
                $label=$node.Current.Name -replace '[^A-Za-z]',''
                if($label -notin 'Cancel','Run','OK','Close'){ $label='Other' }
                Note "$mode button $label type $($node.Current.ControlType.Id) id $($node.Current.AutomationId -replace '[^0-9]','') enabled $($node.Current.IsEnabled)"
            }
        }
        $cancel=@($items|Where-Object {$_.Current.Name.Trim().Replace('&','') -ceq 'Cancel' -and (($_.Current.ControlType.Id -eq 50000 -and $mode -eq 'attachment') -or ($_.Current.AutomationId -eq '2' -and $_.Current.ClassName -eq 'Button'))})
        if($cancel.Count -ne 1 -or !$cancel[0].Current.IsEnabled){throw 'No cancel'}
        Note "$mode cancel enabled True offscreen $($cancel[0].Current.IsOffscreen) focus $($cancel[0].Current.HasKeyboardFocus)"
        $supported=($cancel[0].GetSupportedPatterns()|ForEach-Object {$_.ProgrammaticName.Split('.')[0]}) -join ','
        Note "$mode patterns $supported"
        if($supported -match 'InvokePattern'){
            $cancel[0].GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
        }elseif($mode -eq 'setup'){
            Note 'setup no Invoke available - use normal window close'
            if(!$p.CloseMainWindow()){throw 'Cannot close setup'}
        }else{
            Note 'attachment no Invoke available - request close via WindowPattern'
            $dlg.GetCurrentPattern([Windows.Automation.WindowPattern]::Pattern).Close()
        }
        if(!$p.WaitForExit(12000)){Note "$mode still open";throw 'Cancel ineffective'}
        Note "$mode exit $($p.ExitCode)"
        if(($mode -eq 'setup' -and $p.ExitCode -ne 1602) -or ($mode -eq 'attachment' -and $p.ExitCode -ne 0)){throw 'Unexpected exit'}
    }
    if((Test-Path 'HKCU:\Software\Veelix\VeeDuplex') -or (Get-Process VeeDuplex-Setup -ErrorAction SilentlyContinue)){throw 'Unexpected installation'}
    Note 'PASS no registration or lingering installer'
}catch{Note "failure line $($_.InvocationInfo.ScriptLineNumber) $($_.Exception.GetBaseException().GetType().Name)";exit 1}
