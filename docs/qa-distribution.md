# Testes da distribuição 0.2.0-preview · 14/12/2026

**Resultado local** — instalador e portátil funcionais neste computador. Publicação pendente. Nenhum envio ao GitHub.

Windows 11 Pro x64 10.0.26300, token sem elevação, .NET Framework Release 534296 e ChatGPT oficial da Store OpenAI.Codex 26.1209.5187.0. A conta do Windows já possuía os três perfis do experimento. Não houve leitura de senhas, tokens ou conteúdo de arquivos de autenticação para conferir o resultado.

## Testes em máquina real

| Verificação | Resultado |
|---|---|
| Restauração pelo C# | Após o usuário fechar o Perfil 3 pelo X, o executável isolado da pasta de empacotamento com argumento --profile 3 recuperou a janela no processo existente. Registro de restauração criado. O painel mostrou as três abertas. |
| Preservação | Os três processos principais do ChatGPT continuaram responsivos e mantiveram PID e início. Nenhum foi encerrado no teste de distribuição. |
| Instalação e repetição | VeeDuplex-Setup.exe --quiet retornou 0 nas duas execuções. Registro MSI USERUNMANAGED, AssignmentType 0, resumo WordCount 10, chave de configuração do produto em HKCU, arquivos em LocalAppData e atalho do usuário. O Windows Installer também apresentou uma entrada de remoção em HKLM durante o teste. O MSI não define chaves de produto em HKLM. |
| Cópia instalada | Abertura pelo novo atalho VeeDuplex Desktop. Caminho confirmado, painel com as três janelas e SHA-256 do aplicativo igual ao do portátil. |
| Remoção | msiexec /x {CFBB50A7-5184-4C91-B993-A1C37019C826} /qn /norestart retornou 0. Pasta, registro de remoção e atalho do instalador removidos. Registros dos dois perfis extras e preferências preservados. O gerenciador voltou a executar pela cópia de desenvolvimento. |
| Interface do instalador | Destino e confirmação em português conferidos. Cancelar fechou sem criar a pasta. A instalação completa foi testada no modo silencioso. |
| ZIP | Lista fechada de 11 arquivos. Um executável, três guias, um documento técnico e seis imagens. Cada entrada comparada por SHA-256 com a origem. Links locais dos guias conferidos após extração. Sem scripts ou perfis. |
| Caminho com espaço e acento | Executável extraído em pasta QA portátil. Painel e editor renderizados com dados de exemplo em pt, en, es. Seis imagens PNG decodificadas, 484 × 519 e 484 × 555. |
| Microsoft Defender | Varredura personalizada local com MpCmdRun em Setup, MSI, ZIP e EXE extraído. Todos retornaram 0 e informaram ausência de ameaças. Nenhuma exclusão adicionada. |
| Assinatura | Get-AuthenticodeSignature retornou NotSigned para ambos os EXEs e o MSI. Não havia certificado de assinatura de código disponível. |
| Manifesto | As duas somas SHA-256 foram recalculadas e coincidiram com dist/SHA256SUMS.txt. |

## Automação e correções

- C# passou em 27 verificações. Foram 25 verificações isoladas incluindo perfis sintéticos, permissões, configuração, duplicidade, marcador de falha, associação de processos, pedidos inválidos e recusa do auxiliar fora do pacote. Duas verificações adicionais consultaram o ambiente real com -Live e retornaram os perfis extras visíveis e a referência à janela original.
- Na primeira rodada o teste tentou ler o marcador vazio com uma função que exige conteúdo. Corrigimos o teste para conferir o comprimento, mantendo a proteção do aplicativo.
- Pester 3.4.0 passou em 52 de 52 casos após mover o protótipo para legacy. Essa suíte inclui o motor anterior e recursos visuais compartilhados. Não representa 52 testes do novo motor.
- Corrigidos ICE64 e ICE69 na construção do MSI com diretório próprio e alvo de atalho independente. Avisos ICE91 esperados pelo destino restrito ao usuário. A cópia do payload passou a comparar hashes antes de substituir um arquivo em uso.
- Detalhes de construção e dependências em [distribuição](distribution.md). As evidências de login, reabertura a frio e concorrência de duas contas pertencem ao [protótipo anterior](validation.md).

## Antes de publicar

1. Em ambiente Windows 11 limpo com conta padrão, repetir instalação pelo botão OK, cancelamento, remoção por Configurações, atualização entre versões, reparo, reinício e teste com o aplicativo em uso. Validar idiomas do instalador e combinações de políticas corporativas. O teste atual não comprova execução em toda instalação x64.
2. Com contas próprias de teste, repetir criação do zero, login, reabertura a frio e tarefas concorrentes no C#. Os espaços existentes foram preservados. Três sessões autenticadas simultâneas ainda não foram comprovadas.
3. Conferir atualizações da Store em laboratório antes de ampliar a versão aceita. Investigar substituição do WiX 3 e compatibilidade das bibliotecas Appx em outras versões.
4. Definir licença de distribuição, revisar o conteúdo do repositório, assinar os binários com certificado confiável e gerar novas somas. Repetir os testes e observar o SmartScreen após download real com marca de origem da internet. A varredura local não mede reputação.
5. Distribuir apenas os arquivos listados no manifesto e o próprio manifesto. Há ZIPs de protótipos anteriores em dist que não fazem parte desta versão.

## Identificação desta rodada

~~~text
E96DAE92B86BBB17224C633F3DC65EABBACC29796665CB9DE12255B1BA208D97  VeeDuplex.exe
B097AF333EE0567DF2A8A3A542B1A4E0D6D51A0AB1ECFEC670E3521C4302EE26  VeeDuplex-Setup.exe
4EDE317CCFEF9E55A1692E4D1F34D4CB2900260CF0DA3E4937C41E0113912DB9  VeeDuplex-Portable.zip
~~~
