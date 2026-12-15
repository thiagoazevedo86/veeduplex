> Histórico do protótipo. Para a versão 0.2.0 consulte [distribuição](distribution.md) e [resultados](qa-distribution.md). Os scripts de execução antigos estão em legacy/scripts e não acompanham o aplicativo.

# Pesquisa, decisão e riscos · 14/12/2026

## Fontes oficiais

- O [guia Windows](https://developers.openai.com/codex/app/windows) apresenta conversas paralelas e worktrees. A [migração](https://help.openai.com/pt-br/articles/20001276-moving-to-the-new-chatgpt-desktop-app) explica o nome ChatGPT no pacote Codex. A [alternância](https://help.openai.com/en/articles/20001068-using-multiple-chatgpt-accounts-on-web-and-mobile) descreve web e mobile com uma conta ativa por vez. Na consulta ao [changelog](https://learn.chatgpt.com/docs/changelog) e à documentação não encontrei contrato para dois perfis gráficos simultâneos no Windows.
- [CLI oficial](https://github.com/openai/codex). Na instalação, codex --version retornou 0.177.4. codex app --help aceita caminho, configuração legada, recursos e URL do instalador. Não expõe seletor explícito para isolar dados da GUI. Não executei a abertura padrão, que poderia redirecionar o projeto para a janela atual.
- [Configuração](https://developers.openai.com/codex/config-reference/) documenta file, keyring, auto e ephemeral para a CLI. A opção file reduz a dependência do cofre compartilhado, com risco de exposição em disco. Não há garantia de que todos os componentes gráficos, SSO, cookies ou tokens sigam a configuração. Não forçar políticas. Não dependemos de CODEX_ELECTRON_USER_DATA_PATH.
- A [Microsoft](https://learn.microsoft.com/en-us/powershell/module/appx/invoke-commandindesktoppackage?view=windowsserver2025-ps) descreve uma ferramenta de depuração que fornece identidade e contexto virtualizado do pacote. A identidade MSIX permanece comum. O cmdlet não oferece isolamento entre contas. A URL curta falhou na consulta, a versão canônica respondeu.

## Relatos e solicitações

- [#63846](https://github.com/openai/codex/issues/63846) em Backlog e [#4432](https://github.com/openai/codex/issues/4432) aberta na consulta. Pedidos e discussões não garantem entrega ou compatibilidade da GUI.
- [Fórum sobre múltiplas instâncias](https://community.openai.com/t/feature-request-allow-multiple-instances/1379340) registra a limitação e alternativas. [Experimento Windows](https://community.openai.com/t/running-multiple-isolated-codex-desktop-profiles-on-windows-store-msix/1400772) relata falha de execução direta, contexto MSIX com PreventBreakaway e dois diretórios. [Launcher comunitário](https://github.com/phoem/Codex-Profile-Launcher) descreve configuração local file. Consultada a documentação pública do projeto, sem incorporar código ou dependências. Licença de terceiros não auditada.
- Alternativas parciais se o método falhar são manter o app oficial, usar perfis de navegador ou sessões CLI autorizadas. Nenhuma valida a exigência de duas janelas locais. Priorizar suporte oficial se aparecer.

## Arquitetura e limites

Core seleciona uma única entrada do manifesto entre três, valida família, Store, status, assinatura Authenticode da OpenAI e restringe a execução ao build testado. O diagnóstico redetecta o pacote. Uma alteração de assinatura, caminho, AppId ou versão requer revisão. A versão do Windows foi observada, sem certificação de outros builds.

O launcher usa Windows PowerShell 5.1 x64 sem elevação. O worker executa no pacote via -File, sem cmd.exe, comandos fornecidos pelo usuário ou mudança de ExecutionPolicy. ProcessStartInfo define CODEX_HOME somente para o descendente e passa --user-data-dir como um argumento com aspas. Remove variáveis de integração herdadas do agente para evitar associar a nova janela ao canal da tarefa atual. Não é uma lista completa de segredos do ambiente. Nunca usar em shell com credenciais exportadas. O diretório de trabalho é o laboratório.

ID fixo, caminhos derivados de LocalApplicationData, verificação de ancestrais, bloqueio de reparse points, ACL privada para usuário, SYSTEM e administradores. Arquivos exclusivos attempt e claimed impedem repetição e disputa de ativação. Falha parcial preserva evidência e pode bloquear o laboratório. Não há recuperação automática, suporte a perfil existente em uso ou proteção contra processo hostil do mesmo usuário trocando caminhos durante a execução. Scripts devem ficar em local confiável. Não se trata de sandbox.

O protocolo codex está registrado no manifesto do pacote. Um callback externo pode alcançar a sessão errada. Também podem ser comuns o navegador, registro, serviços, cache de pacote, políticas corporativas, recursos de nuvem, limites e revogação. Parar diante de autenticação herdada, callback incerto, troca cruzada, falta de autorização, atualizações ou escrita cruzada. Não alterar WindowsApps, mecanismos de segurança, variáveis globais, contas ou binários. O diagnóstico normal não emite títulos, argumentos brutos ou segredos. Erros do PowerShell podem conter caminhos locais e exigem revisão antes de compartilhar.

## Reabertura explícita

Reopen-IsolatedProfile.ps1 exige o perfil lab-01 existente, marcadores de inicialização, ACL e diretórios revisados, arquivos de estado não vazios e declaração file no início do config.toml. A checagem é conservadora e não implementa um parser TOML ou auditoria de políticas. O script não recria o perfil, não edita a configuração nem copia credenciais. Um único processo principal nativo visível e responsivo deve existir. A verificação de processos procura argumentos do laboratório inclusive em segundo plano. Processos sem argumentos identificáveis podem escapar dessa associação. Não se trata de proteção contra um processo malicioso do mesmo usuário.

O launcher reserva reopen.pending com criação exclusiva. O worker confere o identificador aleatório, validade de 30 segundos, PID e início do processo original, pacote e perfil. Cada pedido ganha marcadores novos de execução e resultado. A confirmação exige o novo PID, argumento esperado, janelas responsivas, dois servidores e a presença da instância original. Somente então o pedido passa para .complete. Os pequenos recibos ficam no laboratório. Falha pode manter o bloqueio pendente, exigindo análise manual sem limpeza automática. O script não implementa encerramento forçado, foco de janela oculta nem reinício do Windows.

## Restauração de processo oculto

O [evento second-instance do Electron](https://www.electronjs.org/docs/latest/api/app#event-second-instance) descreve como uma aplicação que usa a trava de instância única pode receber outra ativação no mesmo diretório de dados. O tratamento do evento depende do aplicativo. O comportamento observado no pacote de teste é compatível com esse mecanismo. Não inspecionamos a implementação interna.

Restore-IsolatedProfile e o worker conferem o par de processos, executável, sessão, argumentos do laboratório e recibo de criação com PID e horário. A chave do pedido inclui os dois processos, seus servidores e a janela nativa. A mesma reserva exclusiva de Reopen impede solicitações concorrentes. Uma única nova ativação MSIX usa o diretório e o CODEX_HOME existentes. A solicitação só é marcada como restaurada se o processo transitório sair, a janela do laboratório voltar responsiva e a chave permanecer igual. Uma falha mantém a reserva para investigação. Não há fallback de encerramento, manipulação de mutex ou automação da interface. Uma atualização ou saída espontânea entre verificação e ativação pode mudar o resultado. Revisar o estado antes de tentar novamente.

## Painel WPF e perfis adicionais

O executável Windows local usa WPF e NotifyIcon do Windows Forms. Um mutex do próprio VeeDuplex evita painéis duplicados. Um evento na sessão local solicita a reexibição do painel. O programa não altera locks do ChatGPT. Um processo oculto do Windows PowerShell 5.1 chama Desktop.ps1 com ações fixas e perfis 2 e 3. Os nomes editáveis ficam em %LOCALAPPDATA%\VeeDuplex.UI\names.txt e nunca são interpolados nos argumentos ou caminhos. O ícone original é gerado por Build-Icon.ps1.

Os IDs internos lab-01 e lab-02 mantêm o primeiro laboratório compatível. O terceiro perfil reaproveita somente as pastas ancestrais após verificar permissões. Get-SiblingId exclui da contagem por par apenas o processo da outra pasta com executável e argumento exatos, mesma sessão e recibo correspondente ao horário de início e PID. O launcher não identifica a conta do serviço. As versões anteriores do roteiro descrevem a primeira dupla testada.

## Atalhos individuais e foco de janela

O editor lê os nomes da versão anterior e grava nomes e índices de cor em arquivo local por substituição atômica. Os atalhos recebem apenas --profile e o número de 1 a 3. Os nomes são limitados a 24 caracteres e não são passados como comandos. O perfil original requer que o ChatGPT já esteja aberto. O atalho não cria um perfil vazio.

Antes de solicitar foco ao Windows, o painel reconfere PID, início, nome do processo e dono do identificador da janela. O Windows pode recusar a solicitação. Cores e apelidos locais não comprovam identidade ou plano.
