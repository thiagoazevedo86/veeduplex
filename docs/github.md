# Preparação do GitHub · 14/12/2026

**Repositório privado** em [thiagoazevedo86/veeduplex](https://github.com/thiagoazevedo86/veeduplex). Conta e visibilidade confirmadas antes do envio. A branch main recebeu o commit inicial 656fb1a. Nenhuma release pública ou solicitação à SignPath.

## Revisão antes de tornar público

- Licença [MIT](../LICENSE) para o código e material original de Veelix e colaboradores. O ChatGPT é instalado separadamente. O pacote não inclui o programa da OpenAI, bibliotecas do Windows nem ferramentas WiX. O ícone é gerado em scripts/Build-Icon.ps1. Revisar a titularidade antes de distribuir.
- O diretório legacy contém somente o protótipo histórico e é usado nos testes de regressão. Não executar contra perfis pessoais.
- A lista do índice Git exclui ferramentas, builds, distribuições, imagens de rascunho, dados de laboratório, perfis e certificados. A busca textual não encontrou e-mails pessoais, caminhos de usuários, SIDs individuais, tokens nos formatos pesquisados ou chaves privadas. A busca por padrões não garante ausência de dados sensíveis. Revisar o diff e as seis telas de exemplo antes de tornar o projeto público.
- A regra CODEOWNERS indica o mantenedor. A regra sozinha não ativa proteções. Antes de publicar, habilitar relatórios privados de vulnerabilidade e proteção da main, exigir revisão e testes, conferir MFA e permissões de Actions. Essas configurações administrativas estão fora do teste do workflow.

## Verificação

O arquivo .github/workflows/windows.yml usa windows-2025, permissões de leitura, ações fixadas por SHA, checkout sem credencial persistida e limite de 20 minutos. Dependabot acompanha alterações das ações mensalmente. O trabalho baixa o ZIP do WiX de origem fixa. O script verifica o SHA-256 antes de extrair em pasta nova. O CI não instala programas, não faz login e não depende de segredos pessoais.

Reproduzir localmente em Windows PowerShell 5.1 x64, com o arquivo .tools/wix.zip descrito em [distribuição](distribution.md).

~~~powershell
.\scripts\Verify.ps1
.\scripts\Test-Native.ps1 -Live
Invoke-Pester .\tests -EnableExit
~~~

Somente o primeiro comando integra o workflow. O segundo é uma inspeção local opcional com o aplicativo oficial aberto. O último usa Pester 3.4.0 para o histórico e recursos compartilhados. O relatório [da rodada anterior](qa-distribution.md) identifica outros binários.

O esquema do workflow foi validado com SchemaStore, YAML e Ajv. O actionlint não foi executado. A verificação local em diretório limpo reproduz os arquivos do índice Git com uma cópia do WiX fixado. Não cobre a máquina hospedada, o download pelo runner, as permissões reais ou o envio de artefatos do GitHub. Verificar particularmente a disponibilidade de Appx, WPF e versões das DLLs do GAC no runner.

## Critérios para publicação e assinatura

1. Testar o novo C# em Windows 11 limpo sem elevação, incluindo instalação interativa, reparo, remoção em Configurações, atualização e reinício. Testar criação de perfis do zero, reabertura a frio e concorrência em contas autorizadas. Não apagar os perfis deste computador para simular instalação nova.
2. Repetir o workflow em ambiente privado para cada candidato à distribuição. Validar o artefato baixado, verificar o comportamento do SmartScreen e registrar resultados. A execução manual na main retém dois pacotes e o manifesto por cinco dias. Não há tarefa de release.
3. Revisar a prévia sem assinatura e obter autorização para publicação. A [SignPath Foundation](https://signpath.org/terms) pede projeto mantido, já lançado no formato pretendido, código aberto, MFA, responsabilidades, política e build verificável. Confirmar critérios atualizados antes de [solicitar avaliação](https://signpath.org/apply). Nenhum pedido enviado.
4. Após eventual aprovação, integrar assinatura com aprovação humana em processo separado do CI de pull requests. Assinar o executável, depois o MSI e por fim o instalador. Regerar ZIP e hashes e repetir testes. Não afirmar aprovação nem prometer ausência de alertas.

Referências de manutenção incluem a [licença MIT da OSI](https://opensource.org/license/mit), [segurança do GitHub Actions](https://docs.github.com/en/actions/reference/security/secure-use) e [Restart Manager no MSI](https://learn.microsoft.com/en-us/windows/win32/msi/msirestartmanagercontrol).

## Validação no GitHub Actions

A [execução automática inicial](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49318780828) no Windows Server 2025 passou. Foram 25 testes C# isolados, verificação do MSI embutido, somas, licença, links e seis prévias do painel e do editor. Os avisos ICE91 correspondem ao destino por usuário. O envio de pacotes foi ignorado como previsto no evento push.

Para testar a distribuição privada, selecione Windows verification em Actions, execute manualmente na main e confira o artefato VeeDuplex-unsigned-QA. Os hashes são próprios daquela execução. Verifique o ZIP externo com o digest do GitHub e os dois pacotes com o manifesto interno. Assinatura, instalação interativa e login real permanecem fora da automação hospedada.

## Resultado local da preparação

- Cópia limpa criada pelo índice Git. Compilação x64, 25 verificações C# isoladas e duas leituras ao vivo aprovadas. Ambos os perfis adicionais visíveis, três processos originais responsivos. Os 52 testes Pester do histórico e dos recursos compartilhados passaram antes da alteração final de uma propriedade do MSI.
- Revisadas as seis capturas do guia com dados de exemplo. O ZIP agora tem 12 entradas, incluindo LICENSE. A automação comparou os hashes, o MSI embutido, os links locais e as seis renderizações. WiX emitiu os avisos ICE91 esperados para diretórios do usuário.
- A remoção silenciosa do primeiro build desta rodada levou cerca de seis minutos e retornou zero. O log registrou início de sessão do Restart Manager. A causa exata permanece indeterminada. O segundo MSI define MSIRESTARTMANAGERCONTROL=Disable no pacote, como já fazia o instalador na instalação. Essa propriedade vale somente para este pacote. O Windows Installer utiliza a verificação de arquivos em uso. A propriedade foi conferida no banco MSI.
- No segundo build, dois ciclos completos de instalação, reinstalação e remoção silenciosa sem elevação retornaram zero. Remoções em 2,83 e 2,16 segundos. A licença e o EXE instalados coincidiram com a origem. Confirmada a remoção da pasta, atalho principal e chave do produto. As três instâncias do ChatGPT permaneceram responsivas. O painel aberto anteriormente no computador não foi substituído.
- O Defender local informou ausência de ameaças para instalador, MSI, executável e ZIP da segunda compilação. Os arquivos estão sem assinatura. O manifesto da pasta dist corresponde à cópia limpa testada. Cada nova compilação pode gerar hashes diferentes. A comparação do código com o índice Git usou a normalização de finais de linha do Git.

~~~text
45C5668D888FD37476842F645B9D37236849DAB7A6EFA605916A3DEF690DB3F4  VeeDuplex-Setup.exe
FE5C5A1BAE7E5E3EC0DF10EAA757860955FA1436228295E034FFE4086C6F4B16  VeeDuplex-Portable.zip
7C21F8A2B84E05C8F244B94200F4321F861F79857EEC3021CDACC5A53714B39D  VeeDuplex.exe
~~~
