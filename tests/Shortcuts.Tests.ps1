Describe 'Profile shortcuts - validation' {
    It 'does not accept an injected or unknown slot' {
        { & "$PSScriptRoot\..\legacy\scripts\Desktop.ps1" -Action Open -VdSlot '2 -Action Create' } | Should Throw
    }
    It 'disallows an arbitrary command' {
        { & "$PSScriptRoot\..\legacy\scripts\Desktop.ps1" -Action 'RunAnything' } | Should Throw
    }
    It 'returns distinct process identities for visible profiles' {
        . "$PSScriptRoot\..\legacy\scripts\Core.ps1"
        $one=Get-NativeKey ([pscustomobject]@{Id=101;StartTime=[datetime]'2026-01-01'})
        $two=Get-NativeKey ([pscustomobject]@{Id=102;StartTime=[datetime]'2026-01-01'})
        $one | Should Not Be $two
        "Window-$one" | Should Match '^Window-101-[0-9]+$'
    }
}
