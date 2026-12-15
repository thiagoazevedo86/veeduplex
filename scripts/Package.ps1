$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Push-Location (Split-Path $PSScriptRoot)
try {
    $exe='build\payload\VeeDuplex.exe'
    $setup='dist\VeeDuplex-Setup.exe'
    if((Get-FileHash $exe).Hash -ne (Get-FileHash VeeDuplex.build.exe).Hash){throw 'Run Build-Installer first'}
    if((Get-Item $setup).LastWriteTimeUtc -lt (Get-Item $exe).LastWriteTimeUtc){throw 'Stale installer'}
    $items=[ordered]@{'VeeDuplex.exe'=$exe;'LICENSE'='LICENSE'}
    foreach($name in 'SECURITY.md','PRIVACY.md','README.md','README.pt-BR.md','README.es.md','docs/distribution.md','docs/painel.png','docs/painel-en.png','docs/painel-es.png','docs/personalizar.png','docs/personalizar-en.png','docs/personalizar-es.png'){
        $items[$name]=$name
    }
    $tmp=Join-Path $PWD ("build\portable-"+[guid]::NewGuid().ToString('N')+".zip")
    $archive=[IO.Compression.ZipFile]::Open($tmp,'Create')
    try {
        foreach($name in $items.Keys){
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,(Resolve-Path -LiteralPath $items[$name]).Path,"VeeDuplex/$name")
        }
    } finally {$archive.Dispose()}
    $archive=[IO.Compression.ZipFile]::OpenRead($tmp)
    try {
        if($archive.Entries.Count -ne $items.Count){throw 'Unexpected contents'}
        foreach($name in $items.Keys){
            $stream=$archive.GetEntry("VeeDuplex/$name").Open()
            try {
                if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash $items[$name]).Hash){throw "Mismatch $name"}
            } finally {$stream.Dispose()}
        }
    } finally {$archive.Dispose()}
    $zip='dist\VeeDuplex-Portable.zip'
    Move-Item -LiteralPath $tmp -Destination $zip -Force
    Get-FileHash $setup,$zip | ForEach-Object {$_.Hash+'  '+[IO.Path]::GetFileName($_.Path)} | Set-Content dist\SHA256SUMS.txt -Encoding ASCII
    Get-Content dist\SHA256SUMS.txt
} finally {Pop-Location}
