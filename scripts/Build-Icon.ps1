param([string]$OutDir=(Join-Path $PSScriptRoot '..\assets'))
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore,WindowsBase
function New-Gradient($a,$b,$angle){
    [Windows.Media.LinearGradientBrush]::new([Windows.Media.ColorConverter]::ConvertFromString($a),[Windows.Media.ColorConverter]::ConvertFromString($b),[double]$angle)
}
function Draw-Ribbon($path,$brush) {
    $dc.DrawGeometry($brush,$null,[Windows.Media.Geometry]::Parse($path))
}
function Render-Mark([int]$size){
    $visual=[Windows.Media.DrawingVisual]::new()
    $dc=$visual.RenderOpen()
    $dc.PushTransform([Windows.Media.ScaleTransform]::new($size/100.0,$size/100.0))
    $base=New-Gradient '#6954FF' '#211779' 62
    $dc.DrawRoundedRectangle($base,$null,[Windows.Rect]::new(1,1,98,98),24,24)
    $dc.DrawRoundedRectangle($null,[Windows.Media.Pen]::new((New-Gradient '#54FFFFFF' '#4E0F0758' 82),1),[Windows.Rect]::new(1.5,1.5,97,97),23.5,23.5)
    $ice=New-Gradient '#FFFFFF' '#DCDFFF' 85
    $aqua=New-Gradient '#A0FFEE' '#25DBDC' 115
    # Keep the counter between the ribbons open at notification-area sizes.
    if ($size -le 24) {
        Draw-Ribbon 'M 9.5,23 H 27 Q 31,23 33,27 L 48,59 40,78 Q 35,78 33.5,75 Z' $ice
        Draw-Ribbon 'M 33.5,75 L 55,27 Q 57,23 61,23 H 69 L 44,79 H 40 Q 35,79 33.5,75 Z' (New-Gradient '#E7E2FF' '#AAA0FF' 95)
        Draw-Ribbon 'M 52,79 L 75,27 Q 77,23 81,23 H 92 L 69,75 Q 67,79 62,79 Z' $aqua
    } else {
    Draw-Ribbon 'M 12,25 H 28 Q 32,25 34,29 L 48,60 41,76 Q 37,76 35,73 Z' $ice
    Draw-Ribbon 'M 35,73 L 55,29 Q 57,25 61,25 H 70 L 46,77 H 42 Q 37,77 35,73 Z' (New-Gradient '#D3CBFF' '#9285FF' 95)
    Draw-Ribbon 'M 51,77 L 73,29 Q 75,25 79,25 H 89 L 67,73 Q 65,77 60,77 Z' $aqua
    }
    $dc.Pop();$dc.Close()
    $bmp=[Windows.Media.Imaging.RenderTargetBitmap]::new($size,$size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bmp.Render($visual)
    $enc=[Windows.Media.Imaging.PngBitmapEncoder]::new()
    $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bmp))
    $m=[IO.MemoryStream]::new()
    try { $enc.Save($m); return ,$m.ToArray() } finally { $m.Dispose() }
}
$sizes=16,20,24,32,40,48,64,128,256
$output=[IO.MemoryStream]::new()
$writer=[IO.BinaryWriter]::new($output)
try {
    $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Length)
    $offset=6+16*$sizes.Length
    foreach($size in $sizes){
        $png=Render-Mark $size
        $writer.Write([byte]($size%256));$writer.Write([byte]($size%256))
        $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]32)
        $writer.Write([int]$png.Length);$writer.Write([int]$offset)
        $pos=$output.Position;$output.Position=$offset
        $writer.Write($png);$offset+=$png.Length;$output.Position=$pos
        if ($size -eq 256) { [IO.File]::WriteAllBytes((Join-Path $OutDir 'VeeDuplex.png'),$png) }
    }
    [IO.File]::WriteAllBytes((Join-Path $OutDir 'VeeDuplex.ico'),$output.ToArray())
} finally { $writer.Dispose() }
