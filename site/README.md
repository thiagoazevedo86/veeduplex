# Site do VeeDuplex

A fonte oficial é [site/public no repositório público](https://github.com/thiagoazevedo86/veeduplex/tree/main/site/public). A [página de produção](https://veeduplex.veelix.com.br/) usa o projeto Vercel `veeduplex` da equipe `thiago-azevedos-projects`. O deploy é manual. Uma alteração no GitHub não atualiza o domínio por si só.

| Caminho | Responsabilidade |
| --- | --- |
| `public/index.html`, `app.js`, `style.css` | Página, idiomas e demonstração com dados fictícios |
| `public/launch*.mp4`, `poster*.webp` | Vídeos e capas em português, inglês e espanhol |
| `public/release.js` | Versão publicada, links, tamanhos, SHA-256, guia do Windows e verificador local |
| `public/privacidade.html`, `privacy.js`, `analytics.js` | Política, idioma e escolha de cookies |
| `public/vercel.json` | URLs e cabeçalhos de segurança |
| `media.json`, `check.mjs`, `Publish.ps1` | Integridade das mídias, testes e publicação |

## Atualizar e testar

1. Parta de uma branch nova da main pública. Preserve a pasta completa. Mantenha instaladores no GitHub Releases e as credenciais fora do diretório público.
2. Em `release.js`, ajuste `releaseVersion`, os tamanhos e SHA-256 em `releaseFiles` e o link da execução do GitHub Actions. Confira os textos nos três idiomas. O painel demonstrativo e os links usam a mesma variável de versão.
3. Ao trocar um vídeo ou capa, reproduza e revise a mídia, depois registre seu novo SHA-256 em minúsculas em `media.json`. Mantenha os arquivos binários no Git. Evite dados pessoais em capturas ou gravações.
4. Na raiz, use Node.js 22 ou superior e execute `node site/check.mjs`. O mesmo teste roda no GitHub Actions. Quando os binários estiverem publicados, execute `node site/check.mjs --downloads` para comparar o EXE e o ZIP com o manifesto e os dados do site. Esse teste baixa os arquivos em memória e não os executa.
5. Na prévia, confira `?lang=pt`, `?lang=en` e `?lang=es` em computador e celular. Reproduza os vídeos, confira as capas, a galeria, o editor, o guia, o apoio e a privacidade. Recuse os cookies e confirme que a página funciona. Teste o verificador com os dois pacotes originais e cópias modificadas.

## Publicar

Use PowerShell 7, Git e a CLI da Vercel autenticada. Rode os comandos na raiz do repositório público. Quando a CLI estiver fora do PATH, informe o caminho do executável em `-Vercel`.

- Após o commit, execute `./site/Publish.ps1` para uma prévia.
- Após revisão, merge e CI verde, atualize a main local. Com autorização para publicar, execute `./site/Publish.ps1 -Production`.
- O script confere a origem, alterações locais, arquivos obrigatórios e downloads. Em produção, também confere o commit remoto e compara os arquivos publicados. Para repetir a comparação, execute `node site/check.mjs --live`.
- Se o domínio divergir, interrompa a divulgação, verifique o deployment e valide os vídeos e a versão do download antes de promover uma cópia anterior. Uma reversão pode incluir binários antigos. Não publique a partir de arquivos de build, cópias privadas ou diretórios temporários.

## Incidente de dezembro de 2026

O site de 18/12 continha 29 arquivos no envio à Vercel. As publicações de 19/12 e 20/12 partiram de uma cópia incompleta com 16 arquivos. Os testes de download não detectaram a falta das mídias. A restauração partiu dos 29 arquivos conferidos com a Vercel e manteve o verificador e os downloads da 0.2.7 Beta. O controle de versão e o teste obrigatório agora incluem os vídeos e suas capas. A CLI direta e o painel da Vercel ainda permitem publicações fora desse fluxo.
