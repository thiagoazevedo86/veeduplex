$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\Core.ps1"
. "$PSScriptRoot\RestoreCore.ps1"
. "$PSScriptRoot\Launcher.ps1"
try {
    Write-Host 'VeeDuplex | Verificando a segunda janela...' -ForegroundColor Cyan
    Assert-StandardHost
    Assert-Directory $PSScriptRoot
    $app = Get-Desktop
    if (!$app) { throw 'MissingApp' }
    if (!$app.Candidate) { throw 'UnknownBuild' }
    $root = Get-LabRoot
    $choice = Get-OpenAction $app $root
    switch ($choice) {
        'Create' {
            if (!(Confirm-LocalProfile)) { Write-Host 'Cancelado.'; return }
            Write-Host 'Criando o segundo perfil...'
            & "$PSScriptRoot\Start-IsolatedProfile.ps1" -AcceptLocalFileStore | Out-Null
        }
        'Reopen' {
            Write-Host 'Reabrindo o segundo perfil...'
            & "$PSScriptRoot\Reopen-IsolatedProfile.ps1" | Out-Null
        }
        'Restore' {
            Write-Host 'Restaurando a segunda janela...'
            & "$PSScriptRoot\Restore-IsolatedProfile.ps1" | Out-Null
        }
        'Visible' {
            Write-Host 'A segunda janela já está aberta. Use Alt + Tab para encontrá-la.'
            Start-Sleep -Seconds 3
            return
        }
        default { throw 'UnknownState' }
    }
    for ($i=0;$i -lt 10;$i++) {
        $status = & "$PSScriptRoot\Test-Isolation.ps1"
        if ($status.MainProcesses -eq 2 -and $status.Responsive -eq 2 -and
            $status.WindowsWithOwnServer -eq 2 -and $status.WithoutOverride -eq 1 -and
            $status.LabWithExpectedArgument -eq 1 -and $status.LabChromiumState -and $status.LabBackendState) {
            Write-Host 'Segunda janela aberta. Confira a conta no ChatGPT.' -ForegroundColor Green
            return
        }
        Start-Sleep -Seconds 1
    }
    throw 'UnknownState'
} catch {
    $message = switch ($_.Exception.Message) {
        'OpenOriginal' { 'Abra primeiro o ChatGPT pelo menu Iniciar. Deixe a janela original aberta e tente de novo.' }
        'MissingApp' { 'Não encontrei o ChatGPT instalado pela Microsoft Store.' }
        'UnknownBuild' { 'Esta versão do ChatGPT ainda não foi validada. Confira a compatibilidade antes de continuar.' }
        'PendingLaunch' { 'Há uma abertura em andamento ou incompleta. Aguarde e confira as janelas. Não apague o perfil.' }
        'Use non-elevated Windows PowerShell x64 5.1' { 'Abra VeeDuplex.cmd normalmente, sem executar como administrador.' }
        default { 'Não foi possível confirmar as duas janelas com segurança. Confira a janela original. Não faça login em uma janela incerta.' }
    }
    Write-Host $message -ForegroundColor Yellow
    exit 1
}
