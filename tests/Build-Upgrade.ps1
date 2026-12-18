# Create an unpublished upgrade fixture in the disposable checkout only.
$ErrorActionPreference='Stop'
. "$PSScriptRoot\InstallerRunner.ps1"
Assert-InstallerRunner
Push-Location (Split-Path $PSScriptRoot)
try {
    if($env:QA_PREVIOUS -eq 'true'){
        Expand-Archive "$env:RUNNER_TEMP\qa.zip" dist
        Expand-Archive dist\VeeDuplex-Portable.zip build\previous
        [void][IO.Directory]::CreateDirectory("$PWD\build\payload")
        Copy-Item build\previous\VeeDuplex\VeeDuplex.exe build\payload
    } else {
        if (!(Test-InstallerBranch) -or $env:QA_INTERACTIVE -eq 'true') {
            # Instrument a disposable copy only. The real Windows attachment API and
            # unmodified setup still run. Redirect only the two HTTP calls to loopback.
            $fixture=New-Item -ItemType Directory 'build\button-fixture'
            foreach($dir in 'src','assets','scripts'){Copy-Item $dir $fixture.FullName -Recurse}
            Copy-Item tests\ButtonFixture.cs "$fixture\src\ButtonFixture.cs"
            $app="$fixture\src\Duplex.cs"
            $client="$fixture\src\Updates.cs"
            [IO.File]::WriteAllText($app,[IO.File]::ReadAllText($app).Replace('panel.Run(0,"Status");','TestButton(panel);'),[Text.Encoding]::UTF8)
            [IO.File]::WriteAllText($client,[IO.File]::ReadAllText($client).Replace('WebRequest.Create(url)','WebRequest.Create(Duplex.RouteQa(url))'),[Text.Encoding]::UTF8)
            # Record boundaries and numeric errors, never URLs, paths or credentials.
            $about="$fixture\src\About.cs"
            $trace=[IO.File]::ReadAllText($about).Replace('Updates.StartSetup(staged,','TraceQa("verified download");Updates.StartSetup(staged,')
            $trace=$trace.Replace('}catch{','}catch(Exception qaError){TraceQa("caught "+qaError.GetType().Name+" "+qaError.HResult.ToString("X"));')
            [IO.File]::WriteAllText($about,$trace,[Text.Encoding]::UTF8)
            $trace=[IO.File]::ReadAllText($client).Replace('if(service.Save()!=0)','Duplex.TraceQa("Windows Save");if(service.Save()!=0)')
            $trace=$trace.Replace('if(service.Execute(owner,"open",out handle)!=0||handle==IntPtr.Zero)','Duplex.TraceQa("Windows Execute");int hr=service.Execute(owner,"open",out handle);Duplex.TraceQa("execute result "+hr.ToString("X")+" handle "+(handle!=IntPtr.Zero));if(hr!=0||handle==IntPtr.Zero)')
            [IO.File]::WriteAllText($client,$trace,[Text.Encoding]::UTF8)
            & "$fixture\scripts\Build.ps1" -PreviewOnly
            Copy-Item "$fixture\VeeDuplex.build.exe" build\ButtonFixture.exe
        }
        $oldCode='6F204AA6-B723-4617-9EEC-3A3A753C94A9'
        $newCode='AD0B6A66-E3C9-47A4-B881-E0DC1604D33A'
        foreach($path in 'installer\New-Msi.ps1','installer\Setup.cs','src\AssemblyInfo.cs','src\app.manifest'){
            $file=(Resolve-Path $path).Path
            $text=[IO.File]::ReadAllText($file)
            if(!$text.Contains('0.2.5')){throw "Revisit fixture version in $path"}
            if($path.EndsWith('.ps1') -and !$text.Contains($oldCode)){throw 'Unexpected product code'}
            [IO.File]::WriteAllText($file,$text.Replace('0.2.5','0.2.6').Replace($oldCode,$newCode),[Text.Encoding]::UTF8)
        }
        & .\scripts\Build.ps1 -PreviewOnly
        & .\scripts\Build-Installer.ps1
    }
    & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /r:Microsoft.CSharp.dll /out:build\UpgradeProbe.exe tests\UpgradeProbe.cs
    if($LASTEXITCODE){throw 'Probe compile failed'}
    Write-Host "Expected upgrade EXE: $((Get-FileHash build\payload\VeeDuplex.exe).Hash)"
} finally {Pop-Location}
