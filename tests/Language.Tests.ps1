Describe 'Languages and icon' {
    $project=Split-Path $PSScriptRoot
    $catalog=Get-Content "$project\src\Language.cs" -Raw -Encoding UTF8
    $entries=[regex]::Matches($catalog,'\{"([A-Za-z]+)", new\[\]\{"([^"]+)","([^"]+)","([^"]+)"\}\}')
    $keys=@($entries | ForEach-Object {$_.Groups[1].Value})
    It 'provides three nonempty translations for each entry' {
        $keys.Count | Should Be 73
        @($keys | Sort-Object -Unique).Count | Should Be $keys.Count
        foreach ($entry in $entries) {
            foreach($index in 2,3,4) { [bool]$entry.Groups[$index].Value.Trim() | Should Be $true }
        }
    }
    It 'resolves all UI keys' {
        $src=(Get-Content "$project\src\*.cs" -Encoding UTF8) -join ' '
        $missing=@([regex]::Matches($src,'\bT\("([a-zA-Z]+)"\)') | Where-Object {$_.Groups[1].Value -notin $keys})
        $missing.Count | Should Be 0
    }
    It 'includes the nine expected ICO resolutions with alpha' {
        Add-Type -AssemblyName PresentationCore
        $decoder=[Windows.Media.Imaging.IconBitmapDecoder]::new([uri](Join-Path $project 'assets\VeeDuplex.ico'),'PreservePixelFormat','OnLoad')
        (($decoder.Frames | ForEach-Object {$_.PixelWidth} | Sort-Object) -join ',') | Should Be '16,20,24,32,40,48,64,128,256'
        foreach($frame in $decoder.Frames){
            $frame.PixelWidth | Should Be $frame.PixelHeight
            $frame.Format.BitsPerPixel | Should Be 32
        }
    }
}
