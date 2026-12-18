# Test an isolated UI copy. Never start a worker or inspect a runner's own profiles.
$ErrorActionPreference='Stop'
$fixture=New-Item -ItemType Directory -Path "build\refresh-$([guid]::NewGuid().ToString('N'))"
foreach($folder in 'src','scripts','assets'){Copy-Item $folder $fixture.FullName -Recurse}
Copy-Item tests\RefreshFixture.cs "$fixture\src\RefreshFixture.cs"
$source="$fixture\src\Duplex.cs"
$body=[IO.File]::ReadAllText($source)
$call='return Engine.Call(slot,action,ConfirmBuild);'
if(!$body.Contains($call)){throw 'Review refresh fixture'}
[IO.File]::WriteAllText($source,$body.Replace($call,'return TestStatus(slot,action);'),[Text.Encoding]::UTF8)
$build=[IO.File]::ReadAllText("$fixture\scripts\Build.ps1")
if(!$build.Contains('/target:winexe')){throw 'Unexpected build options'}
[IO.File]::WriteAllText("$fixture\scripts\TestUI.ps1",$build.Replace('/target:winexe','/target:exe /main:TestUI'))
& "$fixture\scripts\TestUI.ps1" -PreviewOnly
& "$fixture\VeeDuplex.build.exe"
if($LASTEXITCODE){throw 'Automatic profile refresh failed'}
