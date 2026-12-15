function Get-OpenAction($App,$Root) {
    $windows = @(Get-DesktopWindows $App.Exe)
    if (!$windows.Count) { throw 'OpenOriginal' }
    if (!(Test-Path -LiteralPath $Root)) {
        [void](Get-NativeOnly $App $Root)
        if ((Split-Path $Root -Leaf) -eq 'lab-02') {
            Assert-ExistingLab (Join-Path (Split-Path $Root) 'lab-01')
        } elseif (Test-Path -LiteralPath (Split-Path (Split-Path $Root))) { throw 'IncompleteProfile' }
        return 'Create'
    }
    Assert-ExistingLab $Root
    if (Test-Path -LiteralPath "$Root\reopen.pending") { throw 'PendingLaunch' }
    $rows = @(Get-CimInstance Win32_Process -Filter "Name='ChatGPT.exe'" -Property CommandLine,ExecutablePath -ErrorAction Stop)
    foreach ($row in $rows) {
        if (!$row.CommandLine -or $row.ExecutablePath -ne $App.Exe) { throw 'UnknownProcess' }
        if ($row.CommandLine.IndexOf($Root,[StringComparison]::OrdinalIgnoreCase) -ge 0) {
            $state = Get-RestoreState $App $Root
            if ($state.Visible) { return 'Visible' }
            return 'Restore'
        }
    }
    [void](Get-NativeOnly $App $Root)
    return 'Reopen'
}

function Confirm-LocalProfile {
    Write-Host 'Primeiro uso | Uma segunda janela do ChatGPT' -ForegroundColor Cyan
    Write-Host 'A janela original continuará aberta. Entre com a outra conta apenas no ChatGPT.'
    Write-Host 'O novo perfil poderá guardar credenciais em arquivo neste computador.'
    Write-Host 'Ele usa o mesmo usuário do Windows. Confira se sua organização permite esse uso.'
    (Read-Host 'Criar o segundo perfil? Digite S para criar ou pressione Enter para cancelar').Trim() -ieq 'S'
}
