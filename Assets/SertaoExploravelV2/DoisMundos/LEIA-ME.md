# Os Ecos do Umbuzeiro — missão de dois mundos

Abra `EcosDoUmbuzeiro.unity` nesta pasta ou use **Angico > Dois mundos > Criar ou abrir teste**. A abertura permite escolher independentemente as versões masculina e feminina de Cajá e Tareco. Teclado: esquerda/direita escolhe Cajá, cima/baixo escolhe Tareco. No joystick, use o direcional; Start inicia.

## Missão e relógio
O comboio parte em dez minutos. O prazo começa ao sair da seleção e **continua correndo nos dois mundos**. O HUD separa o tempo gasto no sertão e nos Ecos; esses contadores não são prazos independentes. Trocar de mundo não recupera tempo. Cada carga de água acrescenta 30 segundos; o cristal do tempo acrescenta 20.

Nos Ecos, Tareco resolve três mecanismos físicos. No sertão, Cajá precisa vencer os dois guardas de cada carga, cujo lacre deve ter sido liberado pelo mecanismo correspondente. Recupere as três cargas e volte ao poço para concluir a missão.

## Mecanismos no cenário
- **Canais:** E / Y gira a peça próxima; reconecte a fonte à saída pelos quatro canais em cotovelo.
- **Luzes:** as alavancas afetam a própria luz e as vizinhas. Acenda todas.
- **Pedras:** aproxime-se por um lado e use E / Y para empurrar uma célula. Coloque as duas pedras nos encaixes, sem bloqueá-las contra a borda.

Q / B reinicia apenas o mecanismo próximo, se ainda não foi resolvido. Não há mais senha de texto Lua/Raiz/Sol. As soluções são dadas pelo estado físico e pelas conexões visíveis.

## Controles
| Ação | Computador | Controle |
|---|---|---|
| Movimento / câmera | WASD / mouse | analógicos esquerdo / direito |
| Correr / pular | Shift / Espaço | RB / A |
| Faca / pulso de Tareco | J ou mouse esquerdo | X |
| Baladeira / semente de luar | K ou mouse direito | RT |
| Interagir | E | Y |
| Reiniciar puzzle próximo | Q | B |
| Trocar de mundo | Tab | View/Select |
| Mapa completo | M | direcional para cima |
| Reiniciar após derrota/vitória | R | Start |

O ataque segue a orientação do corpo, independentemente da câmera. A faca atinge um cone frontal; Tareco usa pulso em área. A baladeira tem 18 pedras e recarrega no poço ou na bolsa de pedras. A semente de luar não consome pedras.

## Mapa e itens
O minimapa usa uma câmera real de cima e muda com o mundo. **Ciano/verde:** mecanismo pendente/resolvido; **ouro/cinza:** água liberada/lacrada; **vermelho:** inimigos; **P branco:** poço e entrega. Os números relacionam mecanismos e cargas. Verde pequeno sinaliza o bosque.

Itens do pacote Simple Gems: poção vermelha cura uma vida; chevron azul dá vigor por dez segundos; relógio dá vinte segundos; caveira causa maldição, lentidão e perda de quinze segundos; gema de provisão recarrega pedras. Os efeitos negativos são distinguíveis pela caveira. A arma vem do prefab Dagger do pacote Low-Poly Weapons, ajustada pela maior dimensão para não ficar desproporcional.

## Personagens, cenário e validação
Os inimigos usam o ZIP **Star_Raider_20261107**. A aventureira usa **Starcap_Adventurer_20261114** com o Hit_Reaction original e adaptação das demais poses do esqueleto principal. A vaqueira esférica usa **Starlight_Cowgirl_20261108_texture_remesh_tri**; a movimentação acompanha o balanço e os pequenos pulos de Tareco. Seus ataques e reações usam a animação corporal procedural do personagem esférico, pois esse FBX não contém um conjunto completo de clipes.

O bosque tem dezoito árvores do SimpleNaturePack. Três colinas possuem malha com declives e MeshCollider. As áreas de interação foram desobstruídas das pedras e árvores antigas que atravessavam os mecanismos.

Os relatórios de montagem e Play ficam em `Upgrade/`. Esta ainda é uma missão experimental separada da campanha. Próximas etapas: testar a leitura dos puzzles e o prazo com jogadores, ajustar as transições das variantes e então integrar a missão ao mapa de mundos.
