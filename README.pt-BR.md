[English](README.md) · [Português (Brasil)](README.pt-BR.md) · [Español](README.es.md)

# VeeDuplex

[Apoiar no GitHub Sponsors](https://github.com/sponsors/thiagoazevedo86) · Contribuições avulsas ou mensais são opcionais. Todos os recursos continuam gratuitos.

Após configurar o perfil 3, use **Adicionar perfil** novamente.

[Site e demonstração](https://veeduplex.veelix.com.br/?lang=pt) · [Privacy](PRIVACY.md) · [Code signing policy](SECURITY.md)

[MIT](LICENSE)


Se uma abertura ficar pendente por mais de dois minutos, selecione **Recuperar** no perfil afetado. Confira o aviso antes de arquivar. A recuperação mantém seus dados e não repete a abertura.

**0.2.7** · Abra até quatro janelas do ChatGPT no Windows usando uma única instalação. A primeira é a sua janela normal. As outras três têm perfis locais próprios.

Quando o Windows demora para identificar as janelas, o painel visível repete a consulta automaticamente. Para consultar antes, clique em **Atualizar lista**. A consulta não abre novas janelas.

**Beta** · Windows 11 x64 · ChatGPT da Microsoft Store · Projeto independente, sem afiliação ou endosso da OpenAI.

> [!IMPORTANT]
> **Beta 0.2.7 sem assinatura digital**
>
> A Microsoft está verificando o cadastro da Veelix como desenvolvedora. O VeeDuplex ainda não está na Microsoft Store. A solicitação de assinatura à SignPath Foundation está em análise. Se o Windows exibir um alerta, pare e mantenha as proteções ativas.

**[Baixar e verificar](https://veeduplex.veelix.com.br/?lang=pt#download)** · [GitHub Releases](https://github.com/thiagoazevedo86/veeduplex/releases)

**Sobre → Verificar atualizações → Instalar atualização** baixa e verifica o instalador novo e pede ao Windows para abri-lo. Confirme a instalação e reabra o VeeDuplex pelo menu Iniciar. A edição portátil oferece o ZIP. Se você usa a 0.2.4 ou anterior, encerre só o painel antigo pela bandeja e execute o instalador manualmente. Mantenha o ChatGPT aberto.

<details>
<summary>Como conferir o instalador</summary>

Selecione o EXE ou ZIP baixado no verificador. O arquivo permanece no seu dispositivo. Um SHA-256 igual confirma que o conteúdo corresponde à versão publicada. A comparação não identifica o editor nem garante a ausência de malware.

![Exemplo de verificação do instalador original](https://raw.githubusercontent.com/thiagoazevedo86/veeduplex/main/docs/checksum-pt.png)

</details>

![Exemplo com três perfis e as ações Mostrar, Restaurar e Abrir](docs/painel.png)

## Idioma

Escolha **Português**, **English** ou **Español** no topo do painel. A primeira abertura usa o idioma de exibição do Windows, com inglês como padrão para outros idiomas. A escolha fica salva neste computador. Os nomes dos perfis existentes e o idioma do ChatGPT permanecem iguais.

## Como começar

1. Abra o ChatGPT pelo menu Iniciar e deixe a primeira janela aberta.
2. Escolha uma opção. Execute **VeeDuplex-Setup.exe** e abra **VeeDuplex Desktop** no menu Iniciar. Ou extraia **VeeDuplex-Portable.zip** e abra **VeeDuplex.exe**. Ambas funcionam sem administrador.
3. Clique em **+ Adicionar perfil**. Leia o aviso de armazenamento local. Se concordar e tiver permissão, confirme.
4. Entre na outra conta **somente na nova janela do ChatGPT**. Confira o plano em Configurações → Conta.
5. Quer uma terceira ou quarta janela? Clique novamente em **+ Adicionar perfil**. Quando todos os espaços estão ocupados, esse botão deixa de aparecer.

## Personalizar e criar um atalho

1. Clique no **lápis** ao lado do nome e escolha um nome curto e uma das seis cores.
2. Marque **Criar atalho no menu Iniciar** e clique em **Salvar**.
3. No menu Iniciar, pesquise por VeeDuplex e escolha o perfil pela cor, número e nome. Mantenha a janela original aberta. Nos perfis adicionais, o mesmo atalho seleciona, restaura ou reabre a janela conforme necessário.

![Exemplo do editor de perfil e opção de atalho](docs/personalizar.png)

Os números permanecem fixos quando você muda um nome. O nome e a cor aparecem no gerenciador e nos atalhos. A janela oficial do ChatGPT mantém sua aparência original. O VeeDuplex não lê sua identidade. Uma janela marcada como aberta pode estar na tela de login.

## Como voltar a uma janela

Clique no ícone roxo com o V branco e turquesa perto do relógio para abrir o painel. Clique com o botão direito para escolher um perfil diretamente. Se o Windows ocultou o ícone, abra a seta da bandeja. Você também pode abrir VeeDuplex.exe novamente.

| No painel | O que fazer |
|---|---|
| Em segundo plano | Clique em **Restaurar** para recuperar a janela do mesmo processo. |
| Perfil salvo | Clique em **Abrir**. Se a sessão expirou, o ChatGPT pode solicitar login. |
| Aberta | Clique em **Mostrar**. Se o Windows conservar o foco na janela anterior, use **Alt + Tab**. |
| Estado desatualizado | Clique em **Atualizar lista** e aguarde a verificação. |

Fechar o painel pelo X apenas o oculta. Para sair do gerenciador, clique com o botão direito no ícone e escolha **Sair do VeeDuplex**. As janelas do ChatGPT continuam abertas.

- O aplicativo em C# usa bibliotecas Appx e Windows PowerShell do sistema, sem executar scripts. Para desinstalar, saia pela bandeja e use Configurações → Aplicativos instalados. Na portátil, remova a pasta extraída. Os perfis locais permanecem no computador.

## Antes de usar

- Versão testada do pacote OpenAI.Codex **26.1209.5187.0**. Versões anteriores são bloqueadas. Uma versão mais recente da Store precisa passar pelas verificações e pede confirmação antes de iniciar perfis extras. Você pode lembrar a escolha para esse pacote e versões posteriores que passem nas verificações. Desfaça em Sobre. Se tiver dúvidas, cancele. Confira a conta antes de trabalhar. Este protótipo não é assinado. Não desative proteções nem execute como administrador.
- Ao mudar de versão, saia do VeeDuplex pela bandeja e recrie os atalhos personalizados. Para colocar o painel na área de trabalho, clique com o botão direito no executável → Mostrar mais opções → Enviar para → Área de trabalho (criar atalho).
- Perfis adicionais podem armazenar credenciais em arquivo dentro de %LOCALAPPDATA%\VeeDuplex\profiles. Não compartilhe a pasta. Os perfis compartilham o usuário do Windows. Respeite as políticas da organização e use projetos diferentes para tarefas simultâneas.
- Se a janela nova apresentar uma conta inesperada ou o navegador não identificar a janela de destino, pare. Não faça logout na original. Não apague marcadores para resolver falhas.
- Confirmamos duas contas distintas com tarefas simultâneas e a abertura e restauração da quarta janela sem fazer login. Três contas autenticadas, três tarefas simultâneas, isolamento integral de gravações, reinício do Windows e dois workspaces da mesma conta ainda estão pendentes.

## Para quem baixou o código-fonte

A partir da pasta raiz no PowerShell comum, execute os comandos abaixo. O build usa o compilador do .NET Framework 4 do Windows e WPF. Feche somente o VeeDuplex antes de recompilar.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Build.ps1
powershell.exe -NoProfile -File .\scripts\Test-Native.ps1
~~~

[Instalação, remoção e compilação](docs/distribution.md)
