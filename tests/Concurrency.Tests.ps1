. "$PSScriptRoot\..\legacy\scripts\Test-Concurrency.ps1"
Describe 'T06 synthetic evidence' {
    BeforeEach {
        $root = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $t = [datetime]::UtcNow.AddMinutes(-5)
        foreach ($side in 'A','B') {
            [void][IO.Directory]::CreateDirectory("$root\$side")
            foreach ($phase in 'inicio','fim') {
                $path = "$root\$side\$side-$phase.txt"
                [IO.File]::WriteAllText($path,"$side-$phase")
                $delay = 0
                if ($side -eq 'B') { $delay += 5 }
                if ($phase -eq 'fim') { $delay += 20 }
                [IO.File]::SetLastWriteTimeUtc($path,$t.AddSeconds($delay))
            }
        }
    }
    It 'measures overlap' { (Measure-LabOverlap $root).OverlapSeconds | Should Be 15 }
    It 'distinguishes serial execution' {
        [IO.File]::SetLastWriteTimeUtc("$root\B\B-inicio.txt",$t.AddSeconds(30))
        [IO.File]::SetLastWriteTimeUtc("$root\B\B-fim.txt",$t.AddSeconds(50))
        (Measure-LabOverlap $root).Status | Should Be NoOverlap
    }
    It 'rejects cross writes' {
        [IO.File]::WriteAllText("$root\B\A-fim.txt",'A-fim')
        { Measure-LabOverlap $root } | Should Throw
    }
    It 'rejects short intervals' {
        [IO.File]::SetLastWriteTimeUtc("$root\A\A-fim.txt",$t.AddSeconds(2))
        { Measure-LabOverlap $root } | Should Throw
    }
    It 'rejects incorrect labels' {
        [IO.File]::WriteAllText("$root\A\A-fim.txt",'B-fim')
        { Measure-LabOverlap $root } | Should Throw
    }
}
