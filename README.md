# Batalha de Angico

Projeto Unity do jogo Batalha de Angico. A versão publicada começa na abertura unificada e oferece os mundos Caminhos da Caatinga e A Batalha de Angico.

## Abrir o projeto

- Unity 6000.0.3f1, com o módulo WebGL Build Support.
- Instale Git LFS antes de clonar e execute `git lfs pull` depois do clone.
- Abra a pasta do repositório pelo Unity Hub. Preserve os arquivos `.meta`.
- Cena inicial: `Assets/SertaoPixel/Scenes/Angico_Abertura.unity`.

## Atualizar o jogo no navegador

1. Salve as alterações das cenas e saia do Play.
2. No Unity, escolha **Tools → Angico → Publicação → Gerar versão WebGL**.
3. Confira `BuildReports/WebGL.txt`: o resultado deve ser `Succeeded` e `Errors: 0`.
4. Teste a pasta `Web` por um servidor HTTP local.
5. Faça commit das alterações do projeto **e da pasta Web**, e envie para `main`.
6. Com a integração Git configurada, a Vercel publica automaticamente o novo build.

Para preparar o commit e enviar pelo seu terminal, execute `Tools/Publicar-Web.ps1` após gerar o build. No primeiro envio, o Git pode solicitar seu login no GitHub. Não envie senhas nem tokens pelo chat.

A Vercel hospeda os arquivos compilados; ela não compila as cenas e scripts do Unity. Enviar somente o código-fonte não atualiza o jogo executável.

## Configuração da Vercel

- Repositório privado deste projeto.
- Root Directory: `Web`.
- Framework Preset: Other.
- Build Command e Install Command: vazios.
- Output Directory: `.`.
- Production Branch: `main`.
- `Web/vercel.json` contém os cabeçalhos de cache.
- O build usa Gzip com Decompression Fallback; os arquivos `.unityweb` não devem receber `Content-Encoding: gzip`, pois o loader faz a descompressão.
- Dados maiores que 80 MiB são separados em partes de até 16 MiB pelo exportador. O carregador reúne as partes antes de iniciar o jogo, preservando os dados originais.

## Editar plataformas

Use **Tools → Caatinga → Editor de plataformas** para adicionar plataformas com imagem e colisão integradas. Edite fora do Play, ajuste a largura pelo Inspector e salve a cena.

## Conteúdo e licenças

Este repositório inclui assets próprios e pacotes de terceiros com suas respectivas licenças. Mantenha o código-fonte e os assets em repositório privado; a publicação destina-se ao jogo compilado.
