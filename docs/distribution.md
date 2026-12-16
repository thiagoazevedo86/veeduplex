# VeeDuplex 0.2.3 · Beta para Windows 11 x64

## Qual arquivo usar

Para uso diário, abra VeeDuplex-Setup.exe sem elevação. Confira o destino e confirme. Depois, procure **VeeDuplex Desktop** no menu Iniciar. A instalação usa Windows Installer no contexto do usuário e grava o aplicativo em %LOCALAPPDATA%\VeeDuplex Desktop. O instalador usa o idioma do Windows entre português, inglês e espanhol. As mensagens internas do MSI podem aparecer em inglês.

Para experimentar sem instalação, extraia VeeDuplex-Portable.zip para uma pasta local privada e abra VeeDuplex.exe. O ícone está embutido. A licença MIT acompanha o ZIP em LICENSE e a instalação em LICENSE.txt. Abra o ChatGPT original antes de usar o gerenciador. Use apenas uma cópia do gerenciador por vez. Ao mudar de local, saia pelo ícone perto do relógio e recrie os atalhos de perfil.

O executável é portátil. Os dados ficam no usuário do Windows. A versão instalada e a portátil compartilham nomes, cores e idioma em %LOCALAPPDATA%\VeeDuplex.UI e perfis em %LOCALAPPDATA%\VeeDuplex\profiles. Cada perfil extra tem user-data e codex-home próprios. Credenciais podem ficar em arquivo. Não copie essas pastas para outro PC, suporte ou GitHub. A separação entre perfis não impede acesso por outros processos do mesmo usuário.

## Remover ou diagnosticar

Saia do gerenciador pelo menu da bandeja. Em Configurações → Aplicativos → Aplicativos instalados, remova VeeDuplex. Para a versão portátil, apague somente a pasta extraída. Remova manualmente os atalhos personalizados que não quiser mais. O desinstalador preserva configurações, perfis, autenticação e o aplicativo oficial.

Se houver aviso de segurança, mantenha as proteções e interrompa a instalação. A prévia não tem assinatura digital. Compare o SHA-256 do download com SHA256SUMS.txt de uma origem confiável. Isso verifica integridade e depende da procedência do manifesto. O [SmartScreen](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation) pode emitir alertas mesmo após uma verificação antivírus sem detecções.

Em caso de bloqueio, confirme a versão do ChatGPT, abra a janela original e atualize o painel. Uma atualização da Store pode exigir revisão. Não force encerramentos, não remova arquivos de controle e não saia da conta original. Se a organização restringir o Windows Installer ou o armazenamento local de credenciais, respeite a política.

## Arquitetura

C# com WPF e .NET Framework 4.8.1 no ambiente de teste. O gerenciador verifica a origem Store, o manifesto, a versão mínima OpenAI.Codex 26.1209.5187.0 (única testada com contas reais), a assinatura e o editor do ChatGPT. Compara processos na mesma sessão, argumentos, instante de criação, servidor filho e registros locais. A criação e a restauração usam um pedido de uso único com validade de 30 segundos, verificado novamente no processo auxiliar. Falhas podem deixar um pedido pendente e bloquear novas tentativas por segurança.

A ativação chama diretamente a classe do componente [Appx](https://learn.microsoft.com/en-us/powershell/module/appx/invoke-commandindesktoppackage?view=windowsserver2025-ps) via [Cmdlet.Invoke](https://learn.microsoft.com/en-us/dotnet/api/system.management.automation.cmdlet.invoke?view=powershellsdk-1.1.0). Não há scripts, janela de terminal, serviço ou tarefa agendada no pacote. São necessárias as bibliotecas Microsoft.Windows.Appx.PackageManager.Commands e System.Management.Automation do Windows. A Microsoft documenta essa ativação para diagnóstico. Não há garantia de suporte da OpenAI ao cenário de várias instâncias.

## Compilar a partir dos fontes

No Windows PowerShell x64 comum, na raiz do projeto, com o compilador do .NET Framework e WPF. O instalador usa MakeCab e a API do Windows Installer disponíveis no Windows. Não é necessário baixar ferramentas de terceiros. Use uma árvore limpa e um ambiente de compilação confiável.

~~~powershell
.\scripts\Build.ps1 -PreviewOnly
.\scripts\Test-Native.ps1
.\scripts\Test-Native.ps1 -Live
.\scripts\Build-Installer.ps1
.\scripts\Package.ps1
Get-FileHash .\dist\VeeDuplex-Setup.exe, .\dist\VeeDuplex-Portable.zip
~~~

-Live consulta o ambiente real e exige a janela original ativa. Os testes geram amostras sintéticas em build. Os testes Pester 3.4.0 em tests cobrem o protótipo arquivado em legacy e recursos compartilhados. Não use o lançador antigo em produção.

O MSI usa [instalação por usuário](https://learn.microsoft.com/en-us/windows/win32/msi/installation-context) e privilégios limitados. Para uma nova versão, atualize a versão e o ProductCode, preserve o UpgradeCode e teste a atualização. Para assinar uma distribuição, integre a assinatura do programa antes do MSI, do MSI antes de embuti-lo e do instalador antes da geração do manifesto. Refaça os testes nos binários finais. Nunca distribua a pasta inteira do projeto ou da saída de builds antigos.


## Manutenção na 0.2.3 Beta

Se a janela abriu e o painel ainda mostra abertura pendente, aguarde a nova leitura automática ou clique em Rever. O painel só conclui um pedido Reopen da versão instalada quando duas leituras confirmam janela visível e responsiva, servidor, processo, recibos e estado das demais janelas. Se os dados divergirem, o pedido continua pendente. Não apague arquivos nem refaça o login para tentar corrigir o painel.

O botão Rever consulta as janelas. Sobre permite consultar as últimas 30 releases no GitHub, inclusive prévias, sem baixar pacotes. A preferência opcional em VeeDuplex.UI/compatible-v1.txt cobre a versão aceita e posteriores. O número do pacote Store pode diferir do exibido pelo ChatGPT. Assinatura, manifesto e processos continuam obrigatórios. Confira a conta em cada janela.

Ao iniciar a cópia instalada, o painel oferece corrigir atalhos reconhecidos para versões locais anteriores da linha 0.2, preservando cópias em %LOCALAPPDATA%\VeeDuplex.Backups. Encerre outro painel pela bandeja antes de mudar de versão. Não feche o ChatGPT.

Só um pedido Reopen anterior à inicialização do Windows com recibos coerentes, sem falha, processo ativo ou resíduo do perfil pode ser arquivado após confirmação e nova verificação. O arquivo .interrupted fica no perfil. A ação não abre nenhuma conta. Se houver dúvida, o bloqueio permanece. Nunca exclua marcadores manualmente.
