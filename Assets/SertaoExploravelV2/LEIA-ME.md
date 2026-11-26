# Sertão Explorável V2 — quatro ambientes maiores

## O que mudou

| Ambiente | Dimensões do mapa | Exploração |
|---|---:|---|
| Trilhas do Sertão | 260 × 200 m | Vila ampliada, sítio, curral, roça de palma, capela, açude, arco de pedra, mirante com rampa e circuitos oeste/leste. |
| Caverna do Eco | Envelope de 220 × 160 m | Dez salões e galerias, circuito de retorno, duas ramificações opcionais, ponte sobre depressão, lago, estalactites e altar. Apenas os salões e túneis têm piso; o envelope inclui áreas sólidas. |
| Noite dos Encantos | 280 × 220 m | Povoado à noite, ruínas, torre lunar acessível por escada, lampiões, símbolos azuis, lua, estrelas e vagalumes. |
| Chuva no Sertão | 280 × 220 m | Rio atravessando o mapa, duas pontes com rampas, poças, iluminação encoberta e chuva. |

O mapa diurno tem **4,33 vezes a área** da versão anterior (120 × 100 m). Os mapas noturno e de chuva têm 5,13 vezes essa área. As construções, plantas, rochas e NPCs continuam em objetos separados para facilitar edições.

A direção visual retoma as fases 2D existentes `Caatinga_CavernaDoEco`, `Caatinga_NoiteDosEncantos` e `Caatinga_ChuvaNoSertao`: tons roxos e ocres da caverna, galerias e ponte, ruínas e torre lunar, céu escuro, árvores secas, carcarás e travessias na chuva. As referências foram inspecionadas nos renders e nos construtores de fases do próprio projeto. Os modelos 3D foram feitos para esta versão.

## Arquivos Blender e FBX

Cada pasta de ambiente contém um `.blend` editável, um `.fbx`, um `.json` com posições e configuração, uma vista geral e uma vista de detalhe. Os materiais são cores sólidas, sem texturas externas. Escala: uma unidade equivale a um metro. Use Blender 4.2 ou posterior.

Os arquivos Blender têm câmeras de visão geral e exploração. A visão geral da caverna foi renderizada com o teto temporariamente oculto; o teto está presente no `.blend` e no FBX para permitir exploração interna. A malha `COL_TETO_Caverna` pode ser ocultada durante a edição.

`KitNPCs` inclui modelos individuais de morador, cabra, jumento, tatu, raposa, carcará, morcego e cururu, além de um arquivo Blender de apresentação do elenco. Há **62 instâncias de NPCs** distribuídas pelas quatro cenas. Os animais e moradores são modelos novos em low poly; não são os sprites 2D.

## Usar na Unity

Os modelos, manifests e scripts estão instalados em:

`F:/Projetos/AulasDeJogos/BatalhaDeAnjico/Assets/SertaoExploravelV2`

Uma cópia portátil está em `Unity/Assets/SertaoExploravelV2` dentro deste pacote. Para instalar em outra cópia do projeto, copie essa pasta para `Assets`.

1. Abra o projeto Unity 6000.0.3f1 e aguarde a importação.
2. Use **Tools → Sertao Exploravel V2 → Criar as quatro cenas**.
3. A ferramenta cria os arquivos em `Assets/SertaoExploravelV2/Scenes`, aplica materiais URP, configura colisores, luzes e um explorador em primeira pessoa e registra as quatro cenas nos Build Settings.
4. Pressione Play. Use F1, F2, F3 e F4 para alternar entre dia, caverna, noite e chuva.

Controles: WASD/setas para andar, mouse para olhar, Shift para correr, Espaço para pular, E/F para conversar perto dos moradores, R para retornar ao início, M para mostrar coordenadas e Esc para liberar o cursor.

Os animais têm deslocamento simples e os voadores percorrem órbitas curtas. Os moradores têm falas sobre os caminhos. São comportamentos procedurais de teste, sem rig esquelético, combate ou missões. O movimento no solo verifica piso e obstáculos; não utiliza NavMesh. A chuva na Unity usa partículas que acompanham o explorador; os traços visíveis no `.blend` servem à prévia e não são exportados no FBX.

A ferramenta encontra o renderer 3D na lista URP do projeto, sem trocar o renderer padrão. Ela aproveita as faixas de áudio 2D existentes quando disponíveis. No projeto atual, URP e Input System já estão instalados.

O cenário não é gerado novamente ao entrar em Play: o comando constrói objetos apenas no editor. Depois disso, é possível editar as cenas pela Hierarchy. Reexecutar o comando de criação reconstrói somente as quatro cenas V2; salve cópias das cenas personalizadas antes de fazê-lo. A versão anterior e as fases 2D ficam separadas.

## Validação e limites

Os quatro arquivos Blender foram renderizados e revisados. `Validacao.json` registra a reimportação dos FBXs, contagens de geometria e NPCs, verificações de piso e conectividade da caverna. Os scripts C# passaram na compilação estática contra as DLLs do Unity 6000.0.3f1, URP e Input System deste projeto.

**O Play Mode e a criação das cenas `.unity` ainda precisam ser executados no editor do usuário.** O ambiente de execução do agente não conseguiu inicializar o cliente de licenciamento Unity na tentativa anterior. A compilação estática não substitui um teste dentro do editor. Após criar as cenas com sucesso, a ferramenta grava `UnityValidation.txt` na pasta V2.

Os ambientes são bases de exploração: casas têm volumes fechados, a água é visual e o altar e os símbolos são decorativos. A Cajá ainda não foi vinculada ao explorador de teste. Os obstáculos e inimigos das fases 2D foram usados como inspiração de cenário; sua lógica de combate e puzzles não foi portada.

`Fonte/build_worlds.py` contém o gerador Blender. Ele usa `outputs/SertaoExploravelV2` relativo ao diretório de execução e pode regenerar todos os ambientes ou somente os nomes passados após `--` na linha de comando do Blender.

## Correcao da caverna
As coordenadas X dos manifests agora correspondem ao importador FBX da Unity. A correcao automatica ajusta o inicio da caverna, cria setores de piso com colisao voltada para cima, usa Forward+ no renderer 3D e acrescenta candeeiros pessoais e ao longo dos tuneis. Volte ao editor, saia do Play Mode e aguarde a recompilacao. Tambem pode usar Tools > Sertao Exploravel V2 > Corrigir piso e candeeiros da caverna. O arquivo CaveRepairReport.txt registra o resultado; esta atualizacao ainda precisa ser conferida em Play Mode.
