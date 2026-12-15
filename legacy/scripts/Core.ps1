Set-StrictMode -Version Latest
function Get-DesktopEntry($Apps) {
    $found = @($Apps | Where-Object {
        $_.EntryPoint -eq 'Windows.FullTrustApplication' -and
        $_.Executable -match '^app[\\/]ChatGPT\.exe$'
    })
    if ($found.Count -ne 1) { throw 'Unexpected desktop manifest' }
    $found[0]
}

function Test-Build($Version,$Id,$Arch) {
    $Version -eq '26.1209.5187.0' -and $Id -ceq 'App' -and $Arch -eq 'X64'
}

function Get-Desktop {
    $packages = @(Get-AppxPackage -Name OpenAI.Codex -ErrorAction Stop)
    if (!$packages.Count) { return }
    if ($packages.Count -ne 1) { throw 'Ambiguous package' }
    $p = $packages[0]
    if ($p.PackageFamilyName -ne 'OpenAI.Codex_2p2nqsd0c76g0' -or
        $p.SignatureKind -ne 'Store' -or $p.Status -ne 'Ok') { throw 'Unexpected package' }
    $a = Get-DesktopEntry ($p | Get-AppxPackageManifest).Package.Applications.Application
    $exe = [IO.Path]::GetFullPath((Join-Path $p.InstallLocation $a.Executable))
    $sig = Get-AuthenticodeSignature -LiteralPath $exe
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch '^CN="OpenAI OpCo, LLC",') {
        throw 'Publisher verification failed'
    }
    [pscustomobject]@{ Family=$p.PackageFamilyName; Version=[string]$p.Version
        AppId=$a.Id; Exe=$exe; Relative=$a.Executable; Architecture=[string]$p.Architecture
        Candidate=(Test-Build $p.Version $a.Id $p.Architecture) }
}

function Assert-Directory([string]$Path) {
    $dir = [IO.DirectoryInfo]::new($Path)
    while ($dir) {
        if (!$dir.Exists -or ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw 'Missing or redirected directory'
        }
        $dir = $dir.Parent
    }
}

function Get-LabRoot {
    $base = [Environment]::GetFolderPath('LocalApplicationData')
    Assert-Directory $base
    if ($base -notmatch '^[a-zA-Z]:\\' -or $base -match '[%"]') { throw 'Unsupported local path' }
    $id = 'lab-01'
    if ((Get-Variable VdSlot -Scope Script -ErrorAction SilentlyContinue) -and $script:VdSlot -eq 3) {
        $id = 'lab-02'
    }
    [IO.Path]::Combine($base,'VeeDuplex','profiles',$id)
}

function New-Lab {
    $root = Get-LabRoot
    $security = [Security.AccessControl.DirectorySecurity]::new()
    $security.SetAccessRuleProtection($true,$false)
    $sid = [Security.Principal.WindowsIdentity]::GetCurrent().User
    foreach ($who in @($sid.Value,'S-1-5-18','S-1-5-32-544')) {
        $security.AddAccessRule([Security.AccessControl.FileSystemAccessRule]::new(
            [Security.Principal.SecurityIdentifier]::new($who),'FullControl',
            'ContainerInherit,ObjectInherit','None','Allow'))
    }
    $parent = Split-Path $root
    foreach ($path in @((Split-Path $parent),$parent,$root,"$root\codex-home","$root\user-data")) {
        if (Test-Path -LiteralPath $path) {
            if ($path -notin @($parent,(Split-Path $parent)) -or (Split-Path $root -Leaf) -ne 'lab-02') {
                throw 'Lab already reserved. No overwrite or automatic retry.'
            }
            Assert-Directory $path
            $existing = Get-Acl -LiteralPath $path
            if ($existing.GetOwner([Security.Principal.SecurityIdentifier]) -ne $sid -or
                $existing.GetSecurityDescriptorSddlForm('Access') -ne $security.GetSecurityDescriptorSddlForm('Access')) {
                throw 'Shared parent permissions changed'
            }
            continue
        }
        [void][IO.Directory]::CreateDirectory($path,$security)
        Assert-Directory $path
        $acl = Get-Acl -LiteralPath $path
        if (!$acl.AreAccessRulesProtected -or $acl.GetOwner([Security.Principal.SecurityIdentifier]) -ne $sid -or
            $acl.GetSecurityDescriptorSddlForm('Access') -ne $security.GetSecurityDescriptorSddlForm('Access')) {
            throw 'Private ACL verification failed'
        }
    }
    $stream = [IO.File]::Open("$root\codex-home\config.toml",'CreateNew','Write','None')
    try {
        $bytes = [Text.Encoding]::ASCII.GetBytes('cli_auth_credentials_store = "file"' + [Environment]::NewLine)
        $stream.Write($bytes,0,$bytes.Length)
    } finally { $stream.Dispose() }
    $root
}

function Get-DesktopWindows($Exe) {
    $session = (Get-Process -Id $PID).SessionId
    $skip = Get-SiblingId $Exe (Get-LabRoot)
    Get-Process -Name ChatGPT -ErrorAction SilentlyContinue | Where-Object {
        $_.Id -ne $skip -and
        $_.SessionId -eq $session -and $_.MainWindowHandle -ne 0 -and $_.Path -eq $Exe
    }
}

function Assert-LabDirectories($Root) {
    $sid = [Security.Principal.WindowsIdentity]::GetCurrent().User
    $parent = Split-Path $Root
    foreach ($path in @((Split-Path $parent),$parent,$Root,"$Root\codex-home","$Root\user-data")) {
        Assert-Directory $path
        $acl = Get-Acl -LiteralPath $path
        if (!$acl.AreAccessRulesProtected -or $acl.GetOwner([Security.Principal.SecurityIdentifier]) -ne $sid) {
            throw 'Invalid owner or inheritance'
        }
        foreach ($rule in $acl.GetAccessRules($true,$true,[Security.Principal.SecurityIdentifier])) {
            if ($rule.IdentityReference.Value -notin @($sid.Value,'S-1-5-18','S-1-5-32-544')) {
                throw 'Unexpected ACL'
            }
        }
    }
}
function Assert-FreshLab($Root) {
    Assert-LabDirectories $Root
    $config = Get-Item -Force -LiteralPath "$Root\codex-home\config.toml"
    if (($config.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $config.Length -gt 64 -or
        [IO.File]::ReadAllText($config.FullName).Trim() -cne 'cli_auth_credentials_store = "file"' -or
        [IO.Directory]::GetFileSystemEntries("$Root\codex-home").Length -ne 1 -or
        [IO.Directory]::GetFileSystemEntries("$Root\user-data").Length -ne 0) {
        throw 'Requires a fresh lab'
    }
}

function Assert-ExistingLab($Root) {
    Assert-LabDirectories $Root
    foreach ($item in 'attempt','claimed','started','codex-home\config.toml','codex-home\state_5.sqlite','user-data\Local State') {
        $file = Get-Item -Force -LiteralPath "$Root\$item" -ErrorAction Stop
        if ($file.PSIsContainer -or ($file.Attributes -band [IO.FileAttributes]::ReparsePoint)) { throw 'Unsafe profile marker' }
        if ($item -notin 'attempt','claimed' -and $file.Length -eq 0) { throw 'Incomplete profile' }
    }
    if (Test-Path -LiteralPath "$Root\failed") { throw 'First launch failed' }
    $path = "$Root\codex-home\config.toml"
    if ((Get-Item -LiteralPath $path).Length -gt 1048576) { throw 'Review configuration' }
    $found = 0
    foreach ($line in [IO.File]::ReadAllLines($path)) {
        if ($line -match '^\s*\[') { break }
        if ($line -cmatch '^\s*cli_auth_credentials_store\s*=\s*"file"\s*$') { $found++ }
        elseif ($line -match 'cli_auth_credentials_store') { throw 'Unexpected store' }
    }
    if ($found -ne 1) { throw 'Review local store before reopening' }
}

function Assert-SingleNative($Rows,$App,$Root,$NativeId) {
    $main = 0
    foreach ($row in $Rows) {
        if (!$row.CommandLine -or !$row.ExecutablePath) { throw 'Cannot verify process' }
        if ($row.CommandLine.IndexOf($Root,[StringComparison]::OrdinalIgnoreCase) -ge 0) {
            throw 'Lab still running, including possible background processes'
        }
        if ($row.Name -eq 'ChatGPT.exe') {
            if ($row.ExecutablePath -ne $App.Exe) { throw 'Unexpected desktop binary' }
            if ($row.CommandLine -notmatch '\s--type=') {
                if ($row.ProcessId -ne $NativeId -or $row.CommandLine -match '--user-data-dir') {
                    throw 'Ambiguous main process'
                }
                $main++
            }
        }
    }
    if ($main -ne 1) { throw 'Native process not identified' }
}

function Get-NativeOnly($App,$Root) {
    $windows = @(Get-DesktopWindows $App.Exe)
    if ($windows.Count -ne 1 -or !$windows[0].Responding) { throw 'Keep only the original window open' }
    $rows = @(Get-CimInstance Win32_Process -Filter "Name='ChatGPT.exe' OR Name='codex.exe'" -Property ProcessId,Name,CommandLine,ExecutablePath -ErrorAction Stop)
    $skip = Get-SiblingId $App.Exe $Root
    Assert-SingleNative @($rows | Where-Object { $_.ProcessId -ne $skip }) $App $Root $windows[0].Id
    $windows[0]
}

function Assert-StandardHost {
    if ($PSVersionTable.PSVersion.Major -ne 5 -or ![Environment]::Is64BitProcess -or
        [Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole(
        [Security.Principal.WindowsBuiltInRole]::Administrator)) { throw 'Use non-elevated Windows PowerShell x64 5.1' }
}

function New-LaunchMarker($Path,[string]$Value) {
    $f = [IO.File]::Open($Path,'CreateNew','Write','None')
    try {
        $bytes = [Text.Encoding]::ASCII.GetBytes($Value)
        $f.Write($bytes,0,$bytes.Length)
    } finally { $f.Dispose() }
}

function Get-NativeKey($Process) {
    '{0}-{1}' -f $Process.Id,$Process.StartTime.ToUniversalTime().Ticks
}

function Get-SiblingId($Exe,$Root) {
    $sibling = switch (Split-Path $Root -Leaf) {
        'lab-01' { 'lab-02' }
        'lab-02' { 'lab-01' }
        default { throw 'Unknown slot' }
    }
    $other = Join-Path (Split-Path $Root) $sibling
    if (!(Test-Path -LiteralPath $other)) { return -1 }
    $exact = '"' + $Exe + '" --user-data-dir="' + $other + '\user-data"'
    $peers = @(Get-CimInstance Win32_Process -Filter "Name='ChatGPT.exe'" -Property ProcessId,CommandLine,ExecutablePath -ErrorAction Stop |
        Where-Object { $_.ExecutablePath -ieq $Exe -and $_.CommandLine -ceq $exact })
    if (!$peers.Count) { return -1 }
    if ($peers.Count -ne 1) { throw 'Ambiguous sibling' }
    . "$PSScriptRoot\RestoreCore.ps1"
    Assert-LabDirectories $other
    $peer = Get-Process -Id $peers[0].ProcessId -ErrorAction Stop
    if ($peer.SessionId -ne (Get-Process -Id $PID).SessionId -or $peer.Path -ine $Exe) { throw 'Unknown sibling' }
    Assert-LabReceipt $other $peer
    $peer.Id
}
