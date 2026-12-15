# Compatibilidade e auditoria interna de segurança · 14/12/2026

**Atualização posterior à auditoria** · A prévia 0.2.1 removeu a dependência de WiX 3. Consulte os [resultados da migração](qa-actions.md). As observações abaixo descrevem a revisão anterior.

Revisão da base 4cefc1b e do [código corrigido fd03a7c](https://github.com/thiagoazevedo86/veeduplex/commit/fd03a7cb2d76683a7b5b18a24fe85a1fa1e43d1e). Prévia privada. Recomendação de manter a distribuição suspensa. Os testes aqui registrados usam máquinas descartáveis do GitHub, sem alteração da estação do proprietário.

## Depois de uma atualização da Store

1. Abra normalmente a instalação original. Se ainda houver processos da versão anterior, salve o trabalho e aguarde uma ocasião segura para a transição. O gerenciador não encerra processos.
2. Use Atualizar no painel. A referência testada anteriormente é OpenAI.Codex 26.1209.5187.0. As verificações se aplicam inclusive a essa referência. Versões mais antigas, arquiteturas diferentes, registros ambíguos e estruturas incompatíveis são recusados.
3. Para uma versão posterior, criar, reabrir ou restaurar um perfil extra requer consentimento. A resposta padrão é Não. A escolha positiva vale apenas para a versão aceita e enquanto o processo do painel existir. Ocultar na bandeja mantém o processo. Sair pelo menu da bandeja descarta a escolha. Trazer uma janela já visível para a frente não inicia outro processo.
4. Use primeiro contas sem dados sensíveis em laboratório. Confira a identidade exibida em cada janela. Se a conta ou o histórico estiver errado, interrompa o teste antes de enviar dados. Não exclua arquivos de perfil nem marcadores de operação pendente. Um bloqueio após o início pode exigir diagnóstico manual.

## O que foi revisado e corrigido

| Área | Controle e evidência | Risco restante |
| --- | --- | --- |
| Pacote | Seleção do registro principal x64 da família configurada, origem Store, versão canônica, identidade no XML, entrada App, caminho do executável, presença de resources/codex.exe, assinatura WinVerifyTrust e nome do editor do desktop. XML limitado a 4 MiB, sem DTD ou resolvedor externo. | A confiança no auxiliar deriva do pacote e caminho. O nome do editor não fixa um certificado. A política usa cache local, sem prova de revogação online atual. |
| Abertura | Pedido exclusivo com identificador aleatório, modo, processos, servidores e nome completo do pacote. Validade de 30 s, tolerância de 1 s para relógio adiantado. O worker exige a identidade do pacote e confere o registro antes de iniciar. O controlador confere de novo antes de concluir. | Uma troca durante a operação pode deixar um pedido pendente. Checagens e execução não são atômicas. Não há reversão automática. |
| Dados | Perfis extras com ACL específica para titular, SYSTEM e administradores. Verificação de diretórios, configuração, PID e horário. O gerenciador não precisa ler tokens ou cookies para selecionar o perfil. | Alto impacto se o mesmo usuário for comprometido. Credenciais em arquivo, dados de perfil e preferências são persistentes. ACL não isola programas rodando sob o mesmo usuário. A validação de configuração é textual, não interpreta todo o TOML. |
| Interface | Confirmação em PT, EN e ES. Painel interativo recusa elevação. Verificações de ancestrais nas preferências e nos atalhos. Foco exige processo e proprietário da janela correspondentes. | Eventos nomeados locais não autenticam o remetente. Nomes e ícones dos atalhos podem revelar contexto pessoal. A prévia de renderização para CI grava um PNG novo em caminho informado e não abre perfis. |
| Instalador | Diretório temporário aleatório em LocalAppData, checagens de redirecionamento inclusive no atalho. MSI por usuário e sem ação personalizada no fonte. Teste de manifesto asInvoker nos dois EXEs. | Conferir caminhos não elimina corridas com outro processo do mesmo usuário. Os binários ainda não têm assinatura de distribuição. A remoção preserva perfis e atalhos opcionais. |
| CI | O teste exige artefato de compilação manual do mesmo commit da main privada, digest do GitHub e somas internas. Removida a execução elevada do instalador baixado. Saída do usuário temporário filtrada. Actions fixadas por SHA, checkout sem credencial persistida, permissões de leitura. | Código de build e prévias executam no contexto padrão do runner. Quem altera a main pode mudar o pipeline. A verificação de padrões é parcial. |

## Repositório e privacidade

- Consulta da API na revisão fd03a7c confirmou main sem proteção, permissões padrão de leitura do Actions e sem aprovação automática de PRs pelo token. Não houve mudança de permissões. Antes da distribuição, proteger main, exigir CI e revisão conforme o plano disponível, verificar MFA e separar a aprovação de assinatura da compilação.
- Inventário de 67 arquivos de texto e oito imagens. Busca por padrões no histórico alcançável da main até fd03a7c em 11 commits, com 103 blobs distintos, oito binários excluídos. Sem sinal nos trechos adicionados examinados de chaves privadas PEM, formatos comuns de token, JWT, URLs com credenciais, e-mails ou caminhos individuais pesquisados. Verificados cabeçalho do ICO e estrutura dos sete PNG atuais, sem blocos textuais ou EXIF. A busca pode omitir patches truncados, segredos em outros formatos e dados nos pixels.
- Revisão dos caminhos de rede, processos, arquivos e registro do produto. Não foi identificado envio de credenciais ou telemetria própria. O ChatGPT e o Windows têm comportamento independente. O protótipo PowerShell histórico está fora dos pacotes e não foi certificado para uso.
- WiX 3.14.1 é baixado para a compilação e verificado por SHA-256 antes da extração. [WiX 3 perdeu suporte comunitário](https://www.firegiant.com/blog/2025/2/6/wix-v3-and-wix-v4-are-no-longer-in-community-support/). O [aviso de segurança do Burn](https://github.com/wixtoolset/issues/security/advisories/GHSA-rf39-3f98-xr7r) lista 3.14.1 como corrigida e o projeto usa um invólucro C# próprio. Isso não cobre outros avisos. Recomenda-se migrar para uma ferramenta mantida e repetir o ciclo MSI antes de distribuir.

## Limites e critérios de liberação

A [identidade de pacote](https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/package-identity-overview) e o [resultado de confiança do Windows](https://learn.microsoft.com/en-us/windows/win32/api/wintrust/nf-wintrust-winverifytrust) não atestam isolamento de sessões. A Microsoft descreve a [ativação no contexto do pacote](https://learn.microsoft.com/en-us/powershell/module/appx/invoke-commandindesktoppackage?view=windowsserver2025-ps) para diagnóstico. O contrato observado de argumentos, CODEX_HOME, arquivos de estado e topologia do app-server pode mudar. Ver também [Windows e Codex](https://developers.openai.com/codex/app/windows) e [segurança de Actions](https://docs.github.com/en/actions/reference/security/secure-use).

- Revalidar em Windows 11 descartável com o aplicativo oficial antes de promover uma nova referência. Exercitar recusa, aceite, nova solicitação após sair do painel, contas distintas, tarefas simultâneas, restauração, persistência e manutenção do processo e servidor originais. A versão sintética não comprova esses cenários.
- Repetir com versão e ProductCode próprios do próximo pacote, mantendo UpgradeCode. Verificar assinatura e timestamp de cada camada quando houver provedor, refazer hashes e testar download marcado como internet, SmartScreen e antivírus. Não desativar proteções.
- Revisão interna de código e configuração, com testes de regressão. Não inclui pentest independente, inspeção de serviços externos, auditoria do sistema operacional ou garantia de ausência de vulnerabilidades.

## Evidências da revisão fd03a7c

- [Verificação automática](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49383917689) e [compilação manual](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49384234637) aprovadas. 56 testes nativos em cada rodada. Incluem versão posterior sintética, seleção ambígua, arquitetura errada, versão inválida, DTD, caminho divergente, executável sem assinatura, consentimento lógico, troca de pacote e validade do pedido. Também passaram as verificações de manifestos, permissões, 73 traduções em três idiomas, ZIP, conteúdo MSI, hashes, links e seis prévias. O diálogo de consentimento não foi exercitado interativamente.
- [Instalação privada](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49384549148) aprovada em Windows Server 2025 descartável, com artefato 16804178525 do mesmo commit. A política temporária de MSI foi restaurada. Aprovação da prévia portátil, instalação e reinstalação sem elevação, comparação da prévia instalada, atualização 0.2.0 → 0.2.1 sintética, reinstalação, recusa de regressão com código genérico 1603 e remoção. A validação após a recusa confirmou a versão nova, hashes e ACLs dos dois perfis sintéticos, nomes, cores, espanhol e três atalhos com ícones. A remoção preservou os dados e os atalhos personalizados. Nenhum login ou processo real do ChatGPT foi usado.
- A 0.2.1 é uma variação temporária do mesmo código com versão e ProductCode alterados. O ensaio mede o comportamento do MSI. Para repetir após qualquer mudança na main, gerar outro artefato manual no mesmo commit do teste de instalação. Consulte [procedimento](qa-actions.md).

SHA-256 da compilação manual privada, sem assinatura e sem publicação

~~~text
565E40A5DD4535D239E35377972F2A0AC89A04ABA47175A667AB597198632B76  VeeDuplex-Setup.exe
4E49E96FF6D39833983C73C8C6DDBA679E68DACEC9601B53DB235C78DE148FE3  VeeDuplex-Portable.zip
~~~
