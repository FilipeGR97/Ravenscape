# Bugs

Prioridades e regras em `CLAUDE.md`, seção 9. Todo bug corrigido ganha teste de regressão.

| Id | Prioridade | Descrição | Como reproduzir | Status |
|---|---|---|---|---|
| B001 | P3 | Recusar a corrida (energia zerada) apagava a bandeira de destino, mas o personagem continuava andando até ela. | Andar para longe e clicar no orbe de corrida com a energia abaixo de 1%. | Corrigido (Patch 2.5). Só o cliente muda; sem teste automático porque o cliente ainda não tem projeto de testes. |
| B002 | P3 | O ruído por tile podia devolver exatamente 1,0 por arredondamento de `float`, e um muro solto nesse tile estouraria o índice das variantes ao montar o mundo. O mapa atual não tem esse tile. | Latente: um muro novo num tile "azarado" (chance de ~3 em 100 milhões). | Corrigido (Patch 2.5): `TileNoise` único em `Shared`, sempre em [0, 1), com testes. |
| B004 | P2 | O personagem parecia deslizar e flutuar ao andar: o pé "de apoio" escorregava (a perna balançava num ritmo que não acompanhava o corpo) e o boneco parava por um instante a cada tile, entre um tick e outro. | Andar em linha reta e olhar os pés. | Corrigido (Patch 2.5, Boneco v2): pés plantados por cinemática inversa e andar contínuo entre ticks. Testes `APlantedFoot_StaysStillOnTheGround_AsTheBodyPassesOverIt` e `SteadySteps_WithSmoothing_NeverStopBetweenTiles`. |
| B005 | P3 | No andar de lado, as pernas se atravessavam (achado pelo dono na folha de animação). | `-- --photo=128,128,180,10,13 --anim-sheet`, boneco WalkRight. | Corrigido (Patch 2.5): passo-junta com base larga; o quadril vira primeiro nas diagonais. Teste `TheFeet_NeverRunIntoEachOther`, em todas as direções. |
| B003 | P3 | O validador só lia `run_energy.json` quando todos os outros arquivos estavam sem erro. | Quebrar `atmosphere.json` e `run_energy.json` juntos: só o primeiro aparecia. | Corrigido (Patch 2.5), com teste de regressão. |

## Limitações conhecidas (não são bugs)

- **Jogo exportado ainda não acha a pasta `data/`:** em desenvolvimento ela é lida direto do repositório. Ao fazer o primeiro export (Patch 10), copiar `data/` junto do executável e ajustar `DataPaths`.
- **Largar um item faz ele sumir.** Itens no chão chegam junto com o loot (Patch 4). Até lá, Ctrl+clique destrói o item; use com cuidado.
- **Minério ainda não tem uso** (forja no Patch 6) e **não há banco** (Patch 3). Por enquanto, largue o minério para continuar minerando.
- **Sons são provisórios** (gerados em código). A arte do Patch 2.5 é procedural e segue a Style Lock Sheet; os ícones são **ícones-base** desenhados em código, até a arte de itens do Patch 3.
- **Orbes de vida e de ataque especial e hit splats na tela** entram no Patch 4, quando existir combate. Os hit splats já estão desenhados (veja `-- --ui-sheet`).
- **A grama não se abre quando alguém passa** e não é salva por tile: é só visual e sai igual em toda partida.
- **Árvores, rochas e fogueiras não são salvas:** ao abrir o jogo, todas estão disponíveis e as fogueiras somem.
- **Personagens existentes não recebem ferramentas novas do kit inicial.** O kit só vai para personagem novo. Se um patch futuro colocar uma ferramenta nova no kit, entregar por migração do save.
- **Som e animação do golpe têm ritmo próprio no cliente** (um golpe a cada 2 ticks), sem acompanhar as tentativas reais da simulação (a cada 4 ticks). Sincronizar quando o servidor mandar o momento de cada tentativa.
- **Portas sempre carregam fechadas.** O estado das portas não é salvo, de propósito, por enquanto. Quem salvou parado no vão volta num tile ao lado da porta.
- **Bots não abrem portas.** Se o jogador fechar uma porta depois que um bot passou, o bot fica daquele lado até a porta ser aberta de novo.
- **Caminho até porta pode sair 1 tile maior que o ótimo** (heurística do A\* mira a porta, não os vizinhos dela). Sem efeito na jogabilidade hoje.
- **Parar o jogo pelo botão "Stop" do editor Godot encerra o processo sem o save final.** O progresso volta para o último autosave (no máximo 1 minuto). Fechar a janela do jogo salva normalmente.

## Perguntas para o dono

- **Energia de corrida enquanto coleta:** o comentário de `data/world/run_energy.json` diz que coletar recupera como andando (0 a 100% em 400 ticks), mas hoje recupera como parado (mais rápido), porque quem coleta não anda. Qual dos dois vale? Até a decisão, fica como está.

## Pedidos para patches futuros

- **XP subindo em cima do personagem** enquanto ele coleta (pedido do dono). Hoje o "+XP" aparece no centro da tela.
