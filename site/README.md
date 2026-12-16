# Site do VeeDuplex

[veeduplex.veelix.com.br](https://veeduplex.veelix.com.br/) · Projeto Vercel `veeduplex` · Equipe `thiago-azevedos-projects`.

## Desenvolvimento

Sirva somente a pasta `site/public` em um servidor HTTP local. Por exemplo, na raiz do repositório com Python disponível, execute `python -m http.server 8080 --bind 127.0.0.1 --directory site/public`. Abra http://127.0.0.1:8080/. Não há etapa de compilação.

As traduções ficam em `app.js`. Teste também `?lang=en` e `?lang=es`. A demonstração usa dados fictícios e mantém os nomes apenas na memória da página. Ela não abre o aplicativo nem acessa contas. Mantenha capturas livres de dados pessoais e confira os arquivos antes de liberar downloads.

## Downloads

A versão Beta v0.2.3-preview foi publicada sem assinatura. Para suspender os links, altere publicPreview em release.js para false, revise os textos da seção de perguntas e publique a pasta pública novamente.

Para uma nova versão, atualizar juntos o destino, o tamanho e o SHA-256 de cada binário em release.js com os valores conferidos no artefato do Actions. Repetir os testes com os arquivos originais e cópias de mesmo tamanho com um byte alterado. Atualizar os avisos nos três idiomas, na release e nos READMEs quando o estado do cadastro ou da assinatura mudar.

## Publicação manual

A Vercel recebe apenas o diretório público. O repositório permanece privado. Uma alteração no GitHub não atualiza automaticamente o site.

1. Com a CLI da Vercel autenticada, entre em `site/public`.
2. Execute `vercel link --project veeduplex --scope thiago-azevedos-projects` no primeiro uso e confira o projeto.
3. Execute `vercel deploy` para prévia. Verifique a navegação, os idiomas, a edição e restauração de perfis, as capturas e as perguntas frequentes.
4. Após aprovação, execute `vercel deploy --prod` nessa mesma pasta e confira o domínio HTTPS. Em caso de regressão, restaure o deployment anterior em Deployments na Vercel.

## Validação de 15/12/2026

Chrome em produção, HTTPS 200. Sem transbordamento horizontal nas larguras 320, 390, 860, 1024 e 1440 px em português, inglês e espanhol. Interações testadas em 320, 390 e 1440 px nos três idiomas. Nenhum erro de console ou resposta HTTP 4xx/5xx observado. O teste abrange a página e sua simulação. Não valida a instalação do aplicativo.

## Project support

The About button and the three repository guides point to the localized #support section.
Until payouts are approved, only the public repository is linked. Support is voluntary and unlocks no features.

Before enabling payments, verify the beneficiary and tax setup, confirm the public Sponsors page for thiagoazevedo86 while signed out, then enable sponsorsEnabled in public/app.js. Add a .github/FUNDING.yml file containing `github: [thiagoazevedo86]` only after approval. Test both states in all languages and review Store policy before submitting an MSIX. Never commit payout credentials or tax documents.
