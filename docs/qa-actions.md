# Instalação em ambiente descartável

No GitHub Actions privado, abra **Private installation test** e use **Run workflow** na branch main. Informe o ID de uma execução manual bem-sucedida de **Windows verification** na main. Use o ID numérico da URL, não o número da rodada. O pacote deve estar dentro dos cinco dias de retenção.

A opção **allow_user_msi** vem desmarcada e conserva a política do servidor. O [teste com as configurações padrão](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49368789814) retornou 1625 ao instalar no Windows Server 2025. O Windows Installer recusou a instalação por política do sistema. A prévia portátil passou.

Quando autorizado, marcar a opção permite configurar temporariamente DisableMSI=0 na máquina descartável do GitHub. O ajuste só ocorre se a máquina for um servidor hospedado pelo GitHub neste repositório e não houver valor explícito. O teste verifica se o valor foi removido ao terminar. Não modifica AlwaysInstallElevated. A conta temporária é removida e a máquina é descartada ao fim do trabalho. Não execute este script em uma estação de trabalho.

## Prévia 0.2.1 · migração do gerador em 14/12/2026

O instalador visual continua sendo VeeDuplex-Setup.exe. O script installer/New-Msi.ps1 usa [MakeCab](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/makecab) e as APIs [OpenDatabase](https://learn.microsoft.com/en-us/windows/win32/msi/installer-opendatabase) e [Import](https://learn.microsoft.com/en-us/windows/win32/msi/database-import) do Windows Installer. O projeto mantém as tabelas e a sequência de ações do MSI. O suporte às ferramentas acompanha o Windows. A manutenção do script cabe ao projeto. Sem baixar ou executar WiX. Novo ProductCode para 0.2.1, mesmos UpgradeCode, componentes e caminhos. A referência 0.2.1 sintética de testes anteriores usava outro ProductCode e nunca foi distribuída.

Na [primeira execução](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49386678955) a consulta ao registro no teste falhou. A correção verifica se a coluna Root contém exatamente duas entradas HKCU. A [verificação automática](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49386872836) e a [compilação manual](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49386998333) do commit a84afdf passaram nos 56 testes nativos, seis prévias, conteúdo portátil, hashes e inspeção do MSI compilado. O teste consulta também os indicadores x64 e de privilégio limitado, ausência de ALLUSERS e CustomAction, contagem de arquivos e família de atualização. Esses controles específicos não substituem uma validação completa por ICE do SDK.

### Repetir os cenários

Gere uma compilação manual de Windows verification na main e use seu ID sem alterar a branch entre as execuções. As três rodadas abaixo usaram allow_user_msi autorizado exclusivamente no servidor descartável. Em cada uma, o instalador rodou em conta comum, a política foi restaurada e a conta temporária foi removida.

| Opções adicionais | Resultado observado |
| --- | --- |
| Nenhuma | [Instalação limpa](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49387196831), reinstalação, equivalência da prévia portátil e instalada, remoção sem resíduo gerenciado e três amostras preservadas. |
| test_upgrade e previous | [Migração real do pacote WiX 0.2.0 para 0.2.1](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49387169339). A origem excepcional é o artefato privado 16804178525 da execução 49384234637, fixado por ID e SHA-256. Expira em 19/12/2026 às 20h25 UTC. Depois da expiração esta opção falha até revisão explícita da referência. O destino vem do commit atual. |
| Somente test_upgrade | [Atualização de 0.2.1 para 0.2.2 sintética](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49387182134). O runner altera versão e ProductCode somente na cópia temporária. Não depende do artefato legado. |

Nas duas atualizações, apenas a versão de destino permaneceu registrada por usuário. A reinstalação e a tentativa de regressão recusada com código genérico 1603 preservaram os hashes e ACLs dos dois perfis sintéticos, idioma espanhol, nomes, cores, ícones e três atalhos personalizados. O atalho principal foi validado e retirado na remoção. Perfis e atalhos opcionais permaneceram. O ensaio não usou contas do ChatGPT nem verificou SmartScreen ou a interação com a janela do instalador.

Artefato privado 16806372709, sem assinatura. SHA-256 da compilação manual de a84afdf

~~~text
4C88B5D28A75A18665F22DC2E12E1F2241A5F69C0506894AD46DF6C0B02092B3  VeeDuplex-Setup.exe
BDBB4779CFEBEBE60D5D3946A36F84C56A0B8EB7F060AA0AE7EA2C04107F1F55  VeeDuplex-Portable.zip
~~~

## Histórico de testes da versão 0.2.0

- Mesmo commit da compilação manual e da instalação, hash do artefato e manifestos asInvoker. A recusa elevada foi testada na versão anterior. O fluxo atual executa o instalador somente com o usuário temporário sem elevação.
- Funcionamento do modo de prévia portátil antes da instalação, com token de usuário comum.
- Instalação e reinstalação silenciosas com registro somente por usuário, atalho, licença e executável iguais aos do portátil.
- Comparação da prévia renderizada pelas duas cópias.
- Desinstalação e verificação de resíduos do produto, com preservação de arquivos de exemplo em duas pastas de perfis e uma de preferências.

A [primeira rodada com a opção ativa](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49371836905) concluiu essas etapas e restaurou a configuração. O verificador do processo filho marcou falha na checagem final. A revisão seguinte mantém o identificador do processo aberto e exige tanto código de saída zero como o marcador de relatório completo.

O teste cobre Windows Server 2025. Instalação interativa, SmartScreen no Windows 11, login, reinicialização e atualização entre versões exigem testes separados. A conta temporária não usa o ChatGPT.

## Resultado confirmado em 14/12/2026

A [execução de instalação aprovada](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49372190758) usou o teste do commit 1a655a6 e os binários originais do commit 9d74618, [execução 3](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49319693427), artefato 16768228907. O digest SHA-256 do ZIP externo foi 25ee27f5d9b74b0d650804df981dba8542d3dc3507873ccc4f53ef4e55262811.

No Windows Server 2025 Datacenter, a política inicial era a padrão. Com a opção temporária ativa, a conta comum instalou, reinstalou e removeu o programa em modo silencioso com código zero. O registro MSI passou de zero para uma entrada por usuário e voltou a zero após a remoção. Nenhuma instalação por máquina foi registrada. O atalho, a chave do usuário, a licença, o executável e as duas prévias foram conferidos. Os três arquivos de teste permaneceram intactos. A restauração da política e a remoção da conta foram confirmadas no log.

A [verificação de compilação](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49372178898) passou nos 25 testes C# isolados e nas verificações dos pacotes e das seis prévias.

## Atualização entre versões · 14/12/2026

Na [execução de atualização](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49373713192) usamos o instalador 0.2.0 da execução 3 e uma compilação 0.2.1 descartável. O script troca apenas as versões, o título e o ProductCode na cópia do servidor, preservando o UpgradeCode e os componentes. Não há envio dessa versão ou mudança do número oficial. O gerenciador estava fechado durante as trocas.

Procedimento histórico. A versão atual exige uma compilação manual do mesmo commit e segue as instruções no início deste documento.

Resultados do servidor descartável Windows Server 2025 com usuário padrão:

- O teste chamou os métodos do executável 0.2.0 instalado para criar dois perfis extras sintéticos e três atalhos de perfil. A configuração inclui nomes personalizados, três cores, ícones e idioma espanhol.
- Foram comparadas 29 entradas, incluindo pastas, hashes dos arquivos e permissões. A 0.2.1 leu os nomes, cores e idioma e validou os dois perfis sem alterar os dados. Apenas a versão nova permaneceu registrada por usuário.
- O atalho principal foi verificado por destino e pasta de trabalho. Os três atalhos de perfil permaneceram idênticos e com os argumentos --profile 1, 2 e 3 e os ícones corretos.
- A reinstalação da 0.2.1 manteve os resultados. A tentativa de instalar 0.2.0 por cima retornou 1603, um erro genérico. Confirmamos que a versão 0.2.1 e os dados ficaram intactos. O código isolado não identifica o motivo da recusa.
- A remoção final retirou o atalho principal e o registro MSI. As pastas de usuário e os atalhos personalizados ficaram preservados. Esses atalhos precisam do aplicativo reinstalado no mesmo caminho para voltar a funcionar. O servidor restaurou a política e removeu a conta temporária.

Limites: os arquivos de estado são amostras sem credenciais. Não houve login, abertura do ChatGPT, clique nos atalhos ou migração de formato de banco de dados. Repetir com a próxima versão real antes de distribuir.


## 0.2.2 Preview · 2026-12-16

[Windows build](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49781888138) at 49e14ca passed 68 native checks, nine renders, MSI and ZIP checks. The first two PR attempts caught a duplicate translation and a cropped About preview. Both were corrected. The live manual release query returned 0.2.1 before publication and 0.2.2 afterwards.

Hosted Windows Server 2025 passed [clean installation](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49782037674), [0.2.1 migration](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49782042893) and [simulated next upgrade](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49782048955). The standard-user probes verified profile hashes and ACLs, colors, shortcuts, declined repairs, backups and downgrade rejection. Recovery used simulated records. No real ChatGPT credentials, new Store build sign-ins or clean Windows 11 SmartScreen checks were involved.

All three public downloads matched the CI artifact. Local site QA checked both packages in three languages at five widths. All 30 originals matched and all 30 altered copies failed.


## 0.2.3 Beta · 2026-12-16

A live 0.2.2 window had matching launch receipts but its pending file prevented other profiles from opening. Completing the verified record restored access and the owner confirmed the correct Business login. The original interruption was not traced. To avoid disrupting real sessions, the new fault injection used synthetic data for both extra slots. Tests covered delayed confirmation, changed process and server identity, mismatched package, duplicate receipts, rollback and failure markers. Read-only status checks detected all three open windows on the original Windows 11 host.

The [build](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49785403230) passed 106 native checks and nine renders. The [clean install](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49785516573), [migration from 0.2.2](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49785520311) and [simulated 0.2.4](https://github.com/thiagoazevedo86/veeduplex/actions/runs/49785523931) ran on disposable Windows Server guests. No live login or clean Windows 11 SmartScreen test was performed.

GitHub uses the preview tag suffix so existing 0.2.2 clients can discover the beta. The installed 0.2.2 checker returned 0.2.3. Public downloads matched the tested artifacts. Chrome exceeded the initial five-second page-load timeout. With a longer timeout Chrome passed, as did Edge. Each browser checked three languages, five widths and both original and modified files.

## 0.2.4 Beta working branch

The fourth slot uses lab-03. Older label files retain their original six lines, followed by the new name and color when saved. A three-slot live receipt can only be reconciled without a fourth process or residue. Synthetic tests include a fourth delayed launch and rejection of a fifth profile. Read-only Windows checks returned Visible,Visible,Create for the extra slots, with the original open. No fourth login was attempted.

The local Chrome demo was tested at 320, 390, 768, 1024 and 1440 CSS pixels in Portuguese, English and Spanish. Opening and renaming the fourth simulated profile, navigating to support and hiding the pending payment link passed. Keep the public downloads at 0.2.3 until real fourth-window creation, restore, persistence and hosted MSI upgrade tests pass. The website should be deployed with the support anchor before the app is released.

Local verification passed 146 synthetic checks, legacy label migration, installer payload, portable checksums and nine localized previews. One raw status read returned Blocked between successful checks. Four subsequent read-only runs passed all 148 checks. The cause was not determined. Retain the existing bounded status retries and never retry a launch automatically.

## GitHub Sponsors integration

Verified the public maintainer page signed out. The funding file, three READMEs, About action and website target thiagoazevedo86. Windows verification checks these destinations before building. Local checks passed 146 synthetic tests, migration, unsigned package integrity and nine previews. The Chrome demo passed in all three languages at 320, 390, 768, 1024 and 1440 pixels, including the visible link and localized voluntary support message. No financial transaction was performed. The previous hidden-link check above describes the earlier staging state.

## 0.2.4 Beta release validation

The [manual Windows build](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50053583767) used commit 1175206140df747c705a0e09931d8246a61b06b2. The [clean install](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50053819302), [upgrade from 0.2.3](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50054294006) and [simulated upgrade to 0.2.5](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50054299100) passed on disposable Windows guests.

On Windows 11, 148 checks passed before creation. The portable artifact's Engine.Call was tested directly with the existing compatibility preference, leaving the installed panel in place. Three windows were running. Slot 4 returned Ready and the operator confirmed a fresh sign-in screen with the earlier accounts preserved. Selecting that slot again resolved to its existing window. After X, the first status was Blocked and no action was issued. A fresh observation returned Restore. One Open returned Ready. All four process IDs and start times were unchanged and all windows responded. No fourth login, four-way workload, reboot or clean SmartScreen test was performed.

The website verifier accepted both original packages and rejected one-byte mutations of each in all three languages. The localized support action was checked at eight viewport widths from 320 to 1440 px. No payment was made.

## Guided updates (unreleased)

From About, checking contacts the public releases API only. A published newer version with a matching asset changes the primary button. Installed copies offer setup, portable copies open the exact release ZIP in the browser. Existing releases including 0.2.4 still require a manual update.

Only a separate click on Install update downloads setup. The client checks the repository, tag, asset name, uploaded state, size (up to 16 MiB), redirect host, GitHub SHA-256 and setup version metadata. The checksum comes from the same GitHub account as the binary. It cannot establish independent publisher identity or protect against a compromised release account. The Windows attachment manager handles the file. Do not bypass Windows warnings. Only the manager exits after setup starts. Confirm in setup and reopen VeeDuplex Desktop from Start. A successful handoff may leave the installer in a VeeDuplex-update-* folder under the user temp directory.

Local validation used the public v0.2.4-preview release with a simulated 0.2.3 caller. The setup download matched the published artifact, Windows attachment Save marked it with Internet ZoneId 3, and the test removed its staged copy without executing it. Synthetic tests cover malformed metadata, mismatched tags, redirects, modified bytes, downgrade and portable routing. The update preview shows a simulated next version and makes no network request.

Before shipping, exercise the full interactive Windows attachment launch, cancellation, blocked execution and MSI handoff on an isolated standard-user Windows desktop. Check profiles, shortcuts, panel exit and manual reopening. Never use a production profile for a rollback test.

### 0.2.5 Beta • attended Windows 11 upgrade (2026-12-17)

The [candidate build](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50060395949) passed [clean setup](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50060546432) and [upgrade from 0.2.4](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50060542272). The [hosted interactive test](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50067012092) could not confirm the Run action. A [separate cancellation diagnostic](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50072749596) found no Invoke support for the controls in that guest. Closing the dialogs cancelled setup and left no registration.

On Windows 11, the published 0.2.4 panel was closed manually. A separate test panel compiled with the candidate About and update code simulated a 0.2.4 caller. It checked the installed baseline hash and used a loopback feed with the candidate installer. The release URL in the attachment metadata was simulated. The actual 0.2.4 distribution has no Install update button. No test feed or diagnostic panel ships with the product.

The user clicked Install update and handled the ordinary unsigned file prompt. The staged executable matched SHA-256 9D18BADD6667C71CD3D5218096C6A8E511B7E8C05C3210BFD5BC597E135D470B. The test panel exited and setup returned 0. Verified per-user MSI registration, installed EXE against portable payload, Start shortcut, configuration and shortcut hashes, profile directory identities and permissions, and unchanged process IDs and start times. The first preflight status was transiently blocked. Three retries and post-upgrade checks agreed. The reopened panel showed the original, one background and two visible extra profiles.

This covers a local attended handoff. It does not establish behavior on every Windows security configuration, SmartScreen reputation, four independent authenticated accounts, or the full future release-to-release flow. Keep Windows protections enabled.
