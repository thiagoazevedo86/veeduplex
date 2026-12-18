# Render only synthetic CI screenshots from the fixed preview matrix.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
foreach($lang in 'pt','en','es'){
    $locale=@{pt='pt-BR';en='en-US';es='es-ES'}[$lang]
    foreach($mode in 'panel','edit','about','update','download','tray','create','compat','install','upgrade','progress','0','3010','1603'){
        $frames=foreach($theme in 'light','dark'){
            if($mode -in 'install','upgrade','progress','0','3010','1603'){
                $suffix=if($mode -eq 'upgrade'){'update'}else{$mode}
                $path="build/installer-$locale-$theme-$suffix.png"
            }else{
                $suffix=if($mode -eq 'panel'){''}else{"-$mode"}
                $path="build/screens/$lang-$theme--preview$suffix.png"
            }
            [Drawing.Bitmap]::new((Resolve-Path $path).Path)
        }
        $w=[Math]::Max($frames[0].Width,$frames[1].Width)
        $h=[Math]::Max($frames[0].Height,$frames[1].Height)
        $pair=[Drawing.Bitmap]::new(2*$w+12,$h)
        $g=[Drawing.Graphics]::FromImage($pair)
        $g.Clear([Drawing.Color]::FromArgb(134,138,154))
        for($i=0;$i -lt 2;$i++){
            $g.DrawImageUnscaled($frames[$i],($w+12)*$i,0)
            $frames[$i].Dispose()
        }
        $g.Dispose()
        $stream=[IO.MemoryStream]::new()
        $pair.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
        $pair.Dispose()
        $data=[Convert]::ToBase64String($stream.ToArray())
        $stream.Dispose()
        Write-Host "::group::Synthetic review $lang $mode"
        for($offset=0;$offset -lt $data.Length;$offset+=4096){
            Write-Host "PAIR $lang $mode $($data.Substring($offset,[Math]::Min(4096,$data.Length-$offset)))"
        }
        Write-Host '::endgroup::'
    }
}
