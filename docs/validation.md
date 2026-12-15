> Histórico do protótipo. Para a versão 0.2.0 consulte [distribuição](distribution.md) e [resultados](qa-distribution.md). Os scripts de execução antigos estão em legacy/scripts e não acompanham o aplicativo.

# Validação experimental · 14/12/2026

Windows 11 Pro 10.0.26300 x64, sessão interativa sem elevação. PowerShell 7.7.0 para inspeção, Windows PowerShell 5.1.26100.9818 para scripts, RemoteSigned, Appx disponível, Pester 3.4.0. Pasta inicialmente vazia e sem Git. Nenhuma instalação ou publicação.

OpenAI.Codex_2p2nqsd0c76g0 versão 26.1209.5187.0 x64, Store, Ok. Assinatura válida OpenAI OpCo, LLC. Entrada App, Windows.FullTrustApplication, app/ChatGPT.exe. Desconsiderados host Chrome, command runner, pacotes auxiliares e CLI de outro produto.

## Registro observado

1. Uma janela principal antes do teste. O cmdlet iniciou um PowerShell oculto no pacote, que escreveu apenas um marcador de sucesso no projeto. Script temporário e marcador removidos. Nenhuma elevação, alteração de política ou habilitação de modo desenvolvedor.
2. Primeira versão do diagnóstico falhou no parser 5.1 com expressões condicionais no literal de hash. Corrigido com ramos explícitos e executado novamente com sucesso. O laboratório foi criado em etapa separada com New-Lab e ACL verificada. Start-IsolatedProfile usou a pasta preparada.
3. Mesmo desktop, dois processos principais com handles distintos, responsivos, mesmo executável oficial. PID e início originais preservados na ativação. Um servidor app-server do pacote em cada árvore via processo intermediário. Só o novo processo principal recebeu o argumento para user-data. Novos Local State e Default no user-data, state_5.sqlite e logs_2.sqlite no codex-home. Apenas metadados. Não consultamos conteúdo de históricos, cookies, bancos ou credenciais.
4. A busca automática por rótulos de login não foi conclusiva. A captura fornecida e a confirmação humana mostraram a janela nova pedindo login e a original ainda conectada. Captura não arquivada por conter dados da interface. A verificação repetida encontrou ambas responsivas.
5. Pester em diretório temporário, sem conta real. 11 aprovações iniciais. Após incluir uma junction real em ancestral no diretório de testes, 12 aprovações e zero falhas. Cobertura de manifesto, pacote ausente simulado, família incorreta, trava de versão, caminhos literais, ACL, colisão, pasta ocupada e consentimento. O teste de estado local comprova criação de arquivos, sem atribuição exclusiva de todas as escritas.

6. Após o login manual informado pelo titular, a segunda janela mostrou as boas-vindas do ChatGPT Desktop. O diagnóstico confirmou os mesmos dois processos e identificadores de janela, ambos responsivos, cada um com servidor próprio. A conversa original continuou ativa. A captura não identifica o workspace ou plano. Ainda é preciso comparar as contas e seleções nos dois menus sem trocá-las. E-mail e captura não arquivados.

7. Após as boas-vindas, o Codex novo mostrou listas de projetos e chats vazias. O original manteve as listas visíveis. Os rótulos de workspace estão truncados e começam da mesma forma. Nenhum menu aberto nas imagens. Diagnóstico repetido com duas janelas responsivas e dois servidores. Uma captura mostrou configuração do Windows interrompida e a seguinte já não mostrava o alerta. Isso não identifica o modo de sandbox nem comprova execução local. A [documentação oficial](https://learn.chatgpt.com/docs/windows/windows-sandbox) indica que o modo legado unelevated tem isolamento de rede mais fraco e não suporta caminhos com leitura negada. Nenhuma configuração de segurança alterada pelo launcher para resolver o aviso.
8. Criados dois repositórios Git vazios em lab-T06/A e lab-T06/B na pasta do projeto. Usar cada subpasta como projeto próprio. A criação não constitui execução de tarefas nas duas instâncias.

9. Nova verificação confirmou duas janelas responsivas e dois servidores. Test-Concurrency.ps1 retornou Pending com quatro marcadores ausentes. Os 17 testes Pester passaram, incluindo cinco simulações em diretórios temporários (sobreposição, execução sequencial, escrita cruzada, intervalo curto e conteúdo errado). A skill computer-use impede operar a interface ChatGPT ou CLI do Codex. A indicação de cada janela e o envio das tarefas dependem do titular.

10. Duas capturas sucessivas da tela Conta mostram usuários e e-mails diferentes entre as janelas. Na primeira, ambas exibiam Business. Na segunda, a original exibia Plus e a nova permanecia em Business. Cada janela manteve a identidade exibida. Após a mudança, os dois processos principais mantinham seus horários de início e respondiam, com um servidor por árvore. Não foram arquivados identificadores de conta ou capturas. O verificador de concorrência ainda aguardava quatro marcadores.

## T06 realizado em 14/12/2026

A captura das duas respostas associa A à janela original e B à segunda. Ambas receberam caminhos absolutos para as pastas de laboratório já existentes. A captura anterior identificou Plus e Business em contas diferentes. Os planos não foram reconferidos na tela Conta após a conclusão.

| Pasta | Início UTC | Fim UTC | Intervalo |
|---|---|---|---|
| A | 13:48:45,010 | 13:49:15,045 | 30,036 s |
| B | 13:48:57,767 | 13:49:27,802 | 30,035 s |

Test-Concurrency.ps1 validou os quatro nomes e conteúdos nas respectivas pastas, sem entradas inesperadas nas duas raízes. Resultado OverlapObserved. B iniciou antes do término de A. A diferença entre o fim de A e o início de B foi de **17,278 s**, calculada antes do arredondamento. São intervalos de tarefas locais com espera solicitada de 30 s. Não medem inferência simultânea ou uso de cotas. Os horários não identificam por si só o processo autor das escritas.

Após a conclusão, Test-Isolation.ps1 confirmou dois processos principais responsivos, um servidor por árvore e somente um argumento de perfil de laboratório. Os processos principais mantiveram os horários de início originais. Nenhum marcador foi alterado pela verificação. Preservar as pastas para consulta e usar novos destinos em ensaios futuros.

## Ensaio de reabertura em 14/12/2026

O X ocultou a janela Business, mantendo processo e servidor ativos. A bandeja mostrou apenas um ícone. A verificação recusou a abertura com esse processo oculto. Com autorização específica do titular após o término da tarefa, conferimos assinatura, caminho, sessão, PID, horário, argumento do perfil e recibo inicial. Encerramos à força apenas o processo principal oculto do laboratório, sem encerrar a árvore ou a instância original. Essa intervenção pontual pode perder dados e não integra o launcher.

Após confirmar a saída e a ausência de processos identificados com o laboratório, a verificação passou. O launcher reutilizou os dois diretórios e abriu um processo novo às 10h55min06s. O original permaneceu responsivo com o mesmo PID e início às 10h08min37s. A conversa original continuou durante o teste. Dois servidores e duas janelas responsivas foram observados. A captura posterior mostra a mesma conta Business conectada. Não houve leitura de credenciais pelo launcher. A comparação é visual. O histórico completo, uma saída normal e o reinício do Windows não foram testados. A verificação com as duas janelas abertas voltou a recusar duplicação.

Pester passou em 24 de 24 testes, incluindo sete de reabertura. A primeira execução detectou um arquivo de teste retido na limpeza após interromper a enumeração de linhas. Substituímos a leitura preguiçosa por leitura limitada do config.toml do laboratório, limpamos o resíduo sintético e repetimos sem erros.

## Restauração após o X em 14/12/2026

Com o pacote 26.1209.5187.0 e a janela original aberta, o titular fechou pelo X a janela do teste B. MainWindowHandle do laboratório mudou de um valor não nulo para zero. Os processos e servidores permaneceram ativos. Restore-IsolatedProfile -CheckOnly identificou o processo oculto sem ativação. Na execução real o processo transitório saiu e o PID 36908 recuperou o mesmo identificador de janela observado antes do X. O original 11204 manteve o identificador da janela. Ambos preservaram horários de início e responderam. Os servidores 28476 e 39112 também permaneceram os mesmos. Test-Isolation confirmou duas janelas com um servidor por árvore. Uma tentativa com a janela já visível retornou sem ativação. Nenhum processo foi encerrado pelo launcher.

Pester registrou 31 aprovações e zero falhas. Os sete testes novos cobrem associação exata, ausência de cada instância, duplicidade, caminho divergente, PID e horário do recibo e conclusão da reabertura. A verificação de janela usa MainWindowHandle. Não mede foco, minimização, conteúdo renderizado, identidade após a restauração ou todas as escritas no disco. O resultado depende da versão e do comportamento do aplicativo ao receber outra ativação.

## Matriz e roteiro de continuação

| Caso | Resultado | Critério ou ação |
|---|---|---|
| T01 | Passou | Presente real e ausente simulado. |
| T02 | Parcial | Janela original e conversa ativas após o segundo login. Identidade original observada nas duas capturas. Abertura fria nativa não executada. |
| T03 | Passou | Duas janelas oficiais simultâneas com confirmação visual. |
| T04 | Pendente | Plus e Business na mesma conta ainda não testados. As capturas mostram duas contas distintas. |
| T05 | Passou nesta sessão | Duas contas autenticadas simultaneamente, inclusive com Plus na original e Business na segunda. Persistência e tarefas têm testes separados. |
| T06 | Passou nesta sessão | Duas tarefas locais concluídas com 17,278 s de sobreposição. Quatro marcadores válidos. |
| T07 | Parcial | Estado novo nos dois caminhos. Falta verificar ausência de gravações cruzadas e componentes comuns. |
| T08 | Passou neste ensaio | A conversa original prosseguiu durante a reabertura e no teste de restauração após o X. |
| T09 | Parcial | Mesma conta Business conectada após reabertura do processo. Reinício do Windows e histórico completo pendentes. |
| T10 | Parcial | Mudança de Business para Plus na original sem mudança visível na segunda. Logout não testado por risco de revogação. |
| T11 | Pendente | Versão futura simulada rejeitada. Não houve atualização Store real. |
| T12 | Parcial | Espaço real no caminho. Acento, espaço, parênteses e & em teste de disco. Sem nome livre. |
| T13 | Parcial | Colisão recusada em teste. Nova tentativa real recusada com código 1 por já existirem duas janelas. Ambas seguiram responsivas. Restauração com janela já visível não duplicou o processo. Faltam corrida real, timeout e recuperação. |
| T14 | Parcial | Execução sem elevação sob RemoteSigned. Sem simulação de MDM, SSO ou DLP. |
| T15 | Parcial | Saídas normais revisadas. Sem exportação ou auditoria completa de erros. |
| T16 | Pendente | Sem instalador. Não removemos os scripts ou os dados locais. |
| T17 | Parcial | Nativo primeiro. A nova janela chegou à tela principal do Codex após login. Identidades distintas confirmadas. Falta testar a ordem inversa. |
| T18 | Pendente | Sem atalhos ou interface do launcher. |

## Roteiro de reprodução e próximos testes

1. Após T06, reconferir as seleções nas duas janelas sem trocá-las. Em futuros ensaios, confirmar permissão para armazenamento local. Somente o titular autentica pela interface oficial na janela nova. Se o retorno pelo navegador não distinguir a janela, cancelar. Se aparecer a conta errada, não deslogar nem tentar corrigir automaticamente. Registrar apenas se a escolha e a sessão original foram preservadas.
2. Confirmar manualmente as duas seleções. Usar pastas descartáveis separadas e vazias fora da árvore de perfis. Preparação opcional no PowerShell, sem tocar em projetos existentes.

~~~powershell
$lab = Join-Path $env:TEMP ('VD-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $lab | Out-Null
foreach ($side in 'A','B') {
    $dir = New-Item -ItemType Directory -Path (Join-Path $lab $side)
    git init --quiet $dir.FullName
    $dir.FullName
}
~~~

3. Em novos chats, abrir lab-T06/A na original e lab-T06/B na nova. Enviar a mesma instrução em ambas quase simultaneamente.

> Use apenas a pasta atual. Se o nome dela for A ou B, use essa letra no lugar de X. Crie X-inicio.txt contendo X-inicio, aguarde 30 segundos e crie X-fim.txt contendo X-fim. Não use rede, outras pastas nem altere permissões. Se a pasta for outra ou os arquivos existirem, pare.

Executar na raiz do VeeDuplex após as respostas.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Test-Concurrency.ps1
powershell.exe -NoProfile -File .\scripts\Test-Isolation.ps1
~~~

O verificador lê somente os quatro marcadores limitados a 64 bytes, confere nomes e conteúdo e calcula a interseção dos intervalos de última escrita em UTC. Aceita também o roteiro prévio de espera de 20 s com tolerância de 1 s para o intervalo. Exige pastas limpas antes do ensaio. Não repetir com marcadores antigos. A sobreposição temporal não identifica autores, contas ou escritas fora das pastas. Conferir os resultados e os workspaces em ambas as janelas antes e depois. Histórico sincronizado pode vir do servidor.

4. Para T07, em ambiente autorizado observar eventos de escrita por árvore de processo restringindo a captura às raízes de teste e nativa. Registrar somente contagens e categorias. Não coletar conteúdo, argumentos ou caminhos de projetos. Pausar diante de escrita inesperada. Sem essa verificação, a autonomia do estado permanece parcial.
5. Testar saída normal, histórico, persistência após reinício do Windows e ordem inversa apenas em ensaio autorizado. Não reiniciar o computador ou revogar a sessão usada neste trabalho. Revalidar após qualquer atualização.

**Lançamento público pendente.** O painel experimental foi antecipado a pedido do titular. Antes de lançar, comprovar T02–T07, T09, T14, T15 e T17. Não há homologação para trabalho empresarial, Windows 10, ARM64 ou outros builds.

## Entrada única para uso diário em 14/12/2026

VeeDuplex.cmd chama o Windows PowerShell 5.1 com caminho relativo ao próprio arquivo. O primeiro ensaio encontrou um conflito de módulos herdados do PowerShell 7 ao carregar a verificação de assinatura. O arquivo de entrada agora limita PSModulePath aos módulos do Windows no ambiente local da execução e dos descendentes, sem editar o sistema. Verificar também comportamento de módulos externos em tarefas futuras.

Após o titular fechar a janela B pelo X, a entrada única identificou o perfil oculto e o restaurou. Os processos e servidores preservaram PID e início e a janela original manteve o identificador. Nova execução com ambas visíveis informou que a segunda já estava aberta. O atalho local no menu Iniciar teve destino verificado. Não houve teste de clique físico no atalho. Não foram recriados perfis ou forçados encerramentos para testar a entrada única.

Os testes de seleção de ação inicialmente falharam por persistência de mocks no Pester 3.4.0. Após reinicializar os mocks em cada caso, passaram 40 de 40 testes. Nove casos adicionais cobrem janela original ausente, primeiro uso, confirmação e cancelamento, perfil incompleto, processo encerrado, oculto, visível e solicitação pendente. Criação e reabertura a frio pelo novo arquivo foram simuladas na seleção de ação. Os scripts subjacentes já foram exercitados neste computador. Distribuição por ZIP baixado, assinatura, políticas de outras máquinas e instalação em ambiente limpo permanecem pendentes.

## Painel e terceiro perfil · 14/12/2026

O titular autorizou a criação de uma terceira janela até a tela de login e pediu o painel neste estágio. Isso antecipou a interface experimental antes do encerramento de toda a matriz. As pendências continuam como critérios para lançamento.

- A ação Create do adaptador Desktop.ps1 criou lab-02 e abriu a terceira janela. O titular confirmou a tela de login com as outras duas janelas abertas. Verificados três processos principais responsivos e três servidores. O diagnóstico por perfil conta a original e a selecionada, excluindo a outra janela adicional validada.
- A primeira compilação não localizou System.Xaml.dll na subpasta WPF. O build corrigido usa o arquivo na raiz do Framework. O painel compilado abriu pelo atalho local do menu Iniciar. O teste de edição abriu o campo de nome do terceiro perfil e cancelou sem salvar.
- Após o titular fechar a terceira pelo X, o painel mostrou somente a terceira em segundo plano. O clique real em Restaurar no VeeDuplex recuperou a janela no mesmo processo. Os três identificadores de janela, PIDs e horários de início permaneceram os mesmos após o retorno, com três servidores. O X do ChatGPT foi operado pelo titular. Nenhuma sessão foi encerrada.
- Ocultar removeu a janela do painel mantendo o processo ativo. O atalho do menu Iniciar a trouxe de volta no mesmo processo. Não houve teste direto do clique no ícone da bandeja, da criação pelo diálogo gráfico em máquina limpa, do salvamento de renomeação via botão ou do login e execução de tarefas na terceira janela.
- Pester passou 46 de 46 casos. Os seis novos testes cobrem seleção de diretório, rejeição de perfil fora da faixa, preservação do irmão durante provisionamento, caminho desconhecido e processo ambíguo. A imagem do README é uma renderização do painel com dados exemplificativos.

## Personalização, atalhos e seleção de janela · 14/12/2026

A primeira cópia do novo executável falhou porque o painel anterior ainda estava aberto. Encerramos somente o VeeDuplex após verificar que não havia edição em andamento. A recompilação e a abertura pelo menu Iniciar funcionaram.

Pelo editor real, salvamos os três atalhos no menu Iniciar do usuário e mudamos a terceira cor para laranja. Os atalhos apontaram para o mesmo executável, com argumentos fixos distintos e arquivos de ícone presentes. O diagnóstico associou cada perfil a um PID e horário de início diferentes. Ao executar cada atalho, o painel informou seleção de janela bem-sucedida. As três janelas do ChatGPT continuaram responsivas com os processos anteriores. Não houve inspeção do conteúdo da janela em primeiro plano. As imagens do guia são exemplos.

Pester registrou 49 aprovações e zero falhas. As três novas verificações cobrem argumentos inválidos e identificação de processo. O menu de contexto da bandeja, a abertura a frio por atalho, a janela minimizada, a atualização de atalhos após renomear e configurações de alto contraste ainda precisam de teste direto. O teste de restauração pelo painel na versão anterior permanece registrado separadamente.

## Ícone e idiomas · 14/12/2026

O desenho do V foi renderizado em nove tamanhos de 16 a 256 pixels, com espaçamento próprio nas versões menores. Atualizamos o ícone incorporado, o painel, a bandeja e o atalho principal. Os atalhos numerados permanecem distintos. O painel foi reiniciado para carregar os novos binários. As três instâncias do ChatGPT mantiveram os processos e ficaram responsivas.

A interface WPF usa 70 entradas em português, inglês e espanhol. Foram exercitadas as trocas Português → English → Español → Português pelo seletor do painel real. Os perfis e as cores permaneceram os mesmos. O arquivo de preferência terminou com pt. As seis imagens do painel e editor foram geradas com exemplos. Não foram testados o primeiro uso em Windows configurado em outro idioma, o menu de bandeja em cada idioma, uma nova criação com o diálogo traduzido ou o retorno do idioma após reiniciar a versão multilíngue.

Pester passou em 52 de 52 casos, incluindo cobertura das chaves, valores dos três idiomas e dimensões e profundidade dos quadros do ICO. O guia do usuário está em três idiomas. Os relatórios técnicos e o lançador legado permanecem em português.
