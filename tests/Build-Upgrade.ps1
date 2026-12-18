# Create an unpublished upgrade fixture in the disposable checkout only.
$ErrorActionPreference='Stop'
. "$PSScriptRoot\InstallerRunner.ps1"
Assert-InstallerRunner
Push-Location (Split-Path $PSScriptRoot)
try {
    if($env:QA_PREVIOUS -eq 'true'){throw 'Historical test disabled'}
    # Use the exact local QA artifact for the candidate, even on manual runs.
    $candidate="$env:RUNNER_TEMP\candidate"
    Expand-Archive "$env:RUNNER_TEMP\qa.zip" $candidate
    & .\scripts\Prepare-Release.ps1 -Directory $candidate | Out-Null
    [void][IO.Directory]::CreateDirectory("$PWD\dist")
    [void][IO.Directory]::CreateDirectory("$PWD\build\payload")
    Copy-Item "$candidate\*" dist -Force
    Expand-Archive dist\VeeDuplex-Portable.zip build\candidate-payload
    Copy-Item build\candidate-payload\VeeDuplex\VeeDuplex.exe build\payload -Force
    $pins=@{
        'SHA256SUMS.txt'='7054a8f75ed012bbd7db2abe6d6e0b4ac4805b9b978b2aeb972d876513d3f03c'
        'VeeDuplex-Setup.exe'='9d18badd6667c71cd3d5218096c6a8e511b7e8c05c3210bfd5bc597e135d470b'
        'VeeDuplex-Portable.zip'='b1a88e8593b08d310b6d1234c81a38435b8fe8c7f890b56a013724d1622540c2'
    }
    $old=New-Item -ItemType Directory "$env:RUNNER_TEMP\release025"
    foreach($name in $pins.Keys){
        $path=Join-Path $old.FullName $name
        Invoke-WebRequest "https://github.com/thiagoazevedo86/veeduplex/releases/download/v0.2.5-preview/$name" -OutFile $path -UseBasicParsing
        if((Get-FileHash $path).Hash -ne $pins[$name]){throw "Unexpected 0.2.5 asset $name"}
    }
    Compress-Archive -Path "$old\*" -DestinationPath "$env:RUNNER_TEMP\previous.zip"
    Write-Host 'PASS pinned 0.2.5 release -> verified 0.2.6 candidate'
        if (!(Test-InstallerBranch) -or $env:QA_INTERACTIVE -eq 'true') {
            # Instrument a disposable copy only. The real Windows attachment API and
            # unmodified setup still run. Redirect only the two HTTP calls to loopback.
            $fixture=New-Item -ItemType Directory 'build\button-fixture'
            foreach($dir in 'src','assets','scripts'){Copy-Item $dir $fixture.FullName -Recurse}
            Copy-Item tests\ButtonFixture.cs "$fixture\src\ButtonFixture.cs"
            # Only the loopback button test emulates the previous app version.
            $meta="$fixture\src\AssemblyInfo.cs"
            [IO.File]::WriteAllText($meta,[IO.File]::ReadAllText($meta).Replace('0.2.6','0.2.5'),[Text.Encoding]::UTF8)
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
    & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /r:Microsoft.CSharp.dll /out:build\UpgradeProbe.exe tests\UpgradeProbe.cs
    if($LASTEXITCODE){throw 'Probe compile failed'}
    Write-Host "Expected upgrade EXE: $((Get-FileHash build\payload\VeeDuplex.exe).Hash)"
} finally {Pop-Location}
