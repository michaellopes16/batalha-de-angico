# Batalha de Angico

Projeto Unity do jogo Batalha de Angico. A versÃ£o publicada comeÃ§a na abertura unificada e reÃºne Caminhos da Caatinga, A Batalha de Angico e Ecos do SertÃ£o, com jornada completa ou escolha individual de destino.

## Abrir o projeto

- Unity 6000.0.3f1, com o mÃ³dulo WebGL Build Support.
- Instale Git LFS antes de clonar e execute `git lfs pull` depois do clone.
- Abra a pasta do repositÃ³rio pelo Unity Hub. Preserve os arquivos `.meta`.
- Cena inicial: `Assets/Angico/Scenes/Comum/Angico_Abertura.unity`.

## Atualizar o jogo no navegador

1. Salve as alteraÃ§Ãµes das cenas e saia do Play.
2. No Unity, escolha **Tools â†’ Angico â†’ PublicaÃ§Ã£o â†’ Gerar versÃ£o WebGL**.
3. Confira `BuildReports/WebGL.txt`: o resultado deve ser `Succeeded` e `Errors: 0`.
4. Teste a pasta `Web` por um servidor HTTP local.
5. FaÃ§a commit das alteraÃ§Ãµes do projeto **e da pasta Web**, e envie para `main`.
6. Com a integraÃ§Ã£o Git configurada, a Vercel publica automaticamente o novo build.

Para preparar o commit e enviar pelo seu terminal, execute `Tools/Publicar-Web.ps1` apÃ³s gerar o build. No primeiro envio, o Git pode solicitar seu login no GitHub. NÃ£o envie senhas nem tokens pelo chat.

A Vercel hospeda os arquivos compilados; ela nÃ£o compila as cenas e scripts do Unity. Enviar somente o cÃ³digo-fonte nÃ£o atualiza o jogo executÃ¡vel.

## ConfiguraÃ§Ã£o da Vercel

- RepositÃ³rio privado deste projeto.
- Root Directory: `Web`.
- Framework Preset: Other.
- Build Command e Install Command: vazios.
- Output Directory: `.`.
- Production Branch: `main`.
- `Web/vercel.json` contÃ©m os cabeÃ§alhos de cache.
- O build usa Gzip com Decompression Fallback; os arquivos `.unityweb` nÃ£o devem receber `Content-Encoding: gzip`, pois o loader faz a descompressÃ£o.
- Dados maiores que 80 MiB sÃ£o separados em partes de atÃ© 16 MiB pelo exportador. O carregador reÃºne as partes antes de iniciar o jogo, preservando os dados originais.

## Editar plataformas

Use **Tools â†’ Caatinga â†’ Editor de plataformas** para adicionar plataformas com imagem e colisÃ£o integradas. Edite fora do Play, ajuste a largura pelo Inspector e salve a cena.

## ConteÃºdo e licenÃ§as

Este repositÃ³rio inclui assets prÃ³prios e pacotes de terceiros com suas respectivas licenÃ§as. Mantenha o cÃ³digo-fonte e os assets em repositÃ³rio privado; a publicaÃ§Ã£o destina-se ao jogo compilado.
