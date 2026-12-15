> Histórico do protótipo. Para a versão 0.2.0 consulte [distribuição](distribution.md) e [resultados](qa-distribution.md). Os scripts de execução antigos estão em legacy/scripts e não acompanham o aplicativo.

# Diagnóstico e operação manual

Para o uso diário, siga o [guia rápido](../README.pt-BR.md). Os comandos abaixo são para diagnóstico ou testes de desenvolvimento.

## Verificar sem abrir o aplicativo

No PowerShell comum, sem elevação, com os módulos Appx e Pester 3.4 disponíveis no Windows PowerShell 5.1 x64, execute na pasta do projeto.

~~~powershell
# Abra o PowerShell na pasta que contém VeeDuplex.cmd
powershell.exe -NoProfile -File .\scripts\Get-Compatibility.ps1
powershell.exe -NoProfile -Command 'Invoke-Pester .\tests -EnableExit'
~~~

Com o laboratório já criado, consulte a situação ao vivo.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Test-Isolation.ps1
~~~

Candidate indica a versão experimental reconhecida. MainProcesses conta processos com janela principal, não abas. WindowsWithOwnServer exige um servidor do pacote por árvore na topologia observada. Um zero ou erro após atualização exige investigação. Confira as identidades manualmente.

## Primeira abertura em ambiente limpo

**Somente para máquinas sem perfil anterior.** A criação inicial é de uso único. Para o perfil existente, use a seção de reabertura. Não apague marcadores, não use Worker.ps1 diretamente. Use apenas em computador autorizado, com uma única janela nativa já conectada, versão revisada e autorização para armazenamento local em arquivo. A opção abaixo aceita criar config.toml com cli_auth_credentials_store = "file" exclusivamente no novo CODEX_HOME. Após login, credenciais podem ficar no disco em auth.json. Não compartilhe a pasta.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Start-IsolatedProfile.ps1 -AcceptLocalFileStore
~~~

Se houver bloqueio, erro ou tempo excedido, verifique as janelas e pare. Não eleve privilégios, altere a política, repita a ativação ou autentique uma janela incerta. A inicialização pode terminar depois do prazo. Siga o [roteiro](docs/validation.md) antes de usar dados reais.

## Restaurar a janela Business após fechar pelo X

Na pasta do projeto, com a original aberta, execute este comando quando o perfil lab-01 ainda estiver em segundo plano.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Restore-IsolatedProfile.ps1
~~~

Acrescente -CheckOnly para apenas verificar. Se a janela já estiver visível, o comando termina sem ativação. Se o processo tiver terminado, use a reabertura abaixo após verificar a situação. Evite repetir tentativas em caso de erro. O launcher identifica o perfil local pelo registro de abertura, sem consultar a conta. O nome Business refere-se à conta usada neste teste. Confira a identidade no aplicativo.

## Reabertura do perfil existente

Deixe apenas a janela original aberta. Faça a verificação sem iniciar processos do aplicativo.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Reopen-IsolatedProfile.ps1 -CheckOnly
~~~

Somente se o resultado indicar que o perfil está pronto e você deseja reabrir o laboratório, execute o comando seguinte.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Reopen-IsolatedProfile.ps1
~~~

O X pode ocultar a janela mantendo o perfil em uso. Reopen-IsolatedProfile recusa duplicação. Para uma janela oculta, use Restore-IsolatedProfile. Nenhum dos dois encerra processos. Não use ícones ambíguos da bandeja ou encerramento forçado como rotina. Se houver bloqueio, falha ou tempo excedido, preserve os marcadores e revise o diagnóstico antes de qualquer outra tentativa. Confira a conta na janela reaberta. O script não consulta credenciais nem confirma identidade.

## Reversão

Encerre tarefas do laboratório e feche somente a janela nova pelo próprio aplicativo após identificar o perfil. Verifique novamente com Test-Isolation. Se o processo persistir em segundo plano, preserve os dados e não force o encerramento. Não use logout como limpeza automática, pois pode revogar sessões. Remover os scripts não afeta a instalação. A pasta local permanece em %LOCALAPPDATA%\VeeDuplex\profiles\lab-01 e pode conter segredos. Exclusão exige decisão separada, confirmação do caminho e processos encerrados. Não há alteração global a desfazer. Não copie arquivos do laboratório para o repositório.


## Painel atual

Para sair do VeeDuplex, use o menu do ícone próximo ao relógio. O atalho do menu Iniciar, quando criado, aponta para o executável dessa pasta. A remoção do painel não apaga as pastas lab-01 e lab-02 nem o arquivo de apelidos em %LOCALAPPDATA%\VeeDuplex.UI. Não compartilhe esses diretórios. O diagnóstico abaixo analisa a janela original junto com o Perfil 3. A execução sem o parâmetro analisa o Perfil 2.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Test-Isolation.ps1 -VdSlot 3
~~~

## Remover ou mover atalhos de perfil

Pesquise pelo nome do atalho no menu Iniciar, escolha Abrir local do arquivo e remova apenas o atalho desejado. Isso não apaga o perfil. Se mover o programa, remova os atalhos antigos e crie novos pelo lápis no painel. As cores, ícones e nomes locais ficam em %LOCALAPPDATA%\VeeDuplex.UI. Os atalhos individuais ficam na pasta VeeDuplex - Perfis do menu Iniciar do usuário.

## Preferência de idioma

O painel lê o idioma de exibição do Windows na primeira abertura. Variações regionais de pt, en e es compartilham o mesmo conjunto de mensagens por idioma. Outros idiomas usam inglês. A escolha do usuário é salva em %LOCALAPPDATA%\VeeDuplex.UI\language.txt. Ela afeta apenas o painel do VeeDuplex. Os apelidos já salvos não são traduzidos.
