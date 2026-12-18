# VeeDuplex Beta · Galeria de interface

Tema claro à esquerda e escuro à direita. Capturas em português dos [testes no Windows Server 2025](https://github.com/thiagoazevedo86/veeduplex/actions/runs/50205544685). Os perfis, a versão 0.2.6 e os resultados das telas do instalador são simulados. A moldura do Windows pode variar.

## Resultado da revisão

O commit c51e121 passou nos 173 testes nativos e nos 30 cenários de interface do instalador. Foram geradas 84 prévias nos dois temas em português, inglês e espanhol. O teste de instalação limpa e o de atualização de pacote passaram com um usuário temporário. Foram verificados três perfis adicionais simulados e quatro configurações de nome e cor.

O download pelo botão chegou à verificação do arquivo. A máquina do GitHub manteve a mesma janela “File Download - Security Warning” depois da confirmação. Nenhum processo de instalação foi observado nesse fluxo. A atualização interativa continua pendente. O Defender verificou os quatro arquivos de teste com proteção em tempo real ativa e definições 1.467.51.0. Não houve canais de eventos habilitados para concluir a avaliação do SmartScreen.

## Antes de liberar

- Conferir escala, foco, teclado e temas no Windows 11 com dados fictícios.
- Conferir origem, hash, versão e cópia de recuperação antes de instalar. Manter o ChatGPT e as proteções do Windows ativos. Interromper diante de bloqueio de segurança, elevação ou divergência.
- Validar cancelamento e atualização pelo botão. O percentual se aplica ao download. O Windows executa a instalação em janela própria com progresso indeterminado.
- Comparar versão, atalhos e quatro perfis. Confirmar continuidade das sessões sem ler dados de autenticação.

## Perfis

![Perfis](./panel.png)

## Personalização

![Personalização](./edit.png)

## Menu da bandeja

![Menu da bandeja](./tray.png)

## Criar perfil

![Criar perfil](./create.png)

## Compatibilidade

![Compatibilidade](./compat.png)

## Sobre

![Sobre](./about.png)

## Atualização disponível

![Atualização disponível](./update.png)

## Download

![Download](./download.png)

## Instalar

![Instalar](./install.png)

## Atualizar

![Atualizar](./upgrade.png)

## Instalação em andamento

![Instalação em andamento](./progress.png)

## Conclusão

![Conclusão](./success.png)

## Reinicialização

![Reinicialização](./restart.png)

## Falha de instalação

![Falha de instalação](./error.png)
