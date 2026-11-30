# Bugs

Prioridades e regras em `CLAUDE.md`, seção 9. Todo bug corrigido ganha teste de regressão.

| Id | Prioridade | Descrição | Como reproduzir | Status |
|---|---|---|---|---|
| — | — | Nenhum bug registrado. | — | — |

## Limitações conhecidas (não são bugs)

- **Jogo exportado ainda não acha a pasta `data/`:** em desenvolvimento ela é lida direto do repositório. Ao fazer o primeiro export (Patch 10), copiar `data/` junto do executável e ajustar `DataPaths`.
- **Largar um item faz ele sumir.** Itens no chão chegam junto com o loot (Patch 4). Até lá, Ctrl+clique destrói o item; use com cuidado.
- **Minério ainda não tem uso** (forja no Patch 6) e **não há banco** (Patch 3). Por enquanto, largue o minério para continuar minerando.
- **Sons são provisórios** (gerados em código). A arte do Patch 2.5 é procedural e segue a Style Lock Sheet; os ícones são **ícones-base** desenhados em código, até a arte de itens do Patch 3.
- **Orbes de vida e de ataque especial e hit splats na tela** entram no Patch 4, quando existir combate. Os hit splats já estão desenhados (veja `-- --ui-sheet`).
- **A grama não se abre quando alguém passa** e não é salva por tile: é só visual e sai igual em toda partida.
- **Árvores, rochas e fogueiras não são salvas:** ao abrir o jogo, todas estão disponíveis e as fogueiras somem.
- **Personagens existentes não recebem ferramentas novas do kit inicial.** O kit só vai para personagem novo. Se um patch futuro colocar uma ferramenta nova no kit, entregar por migração do save.
- **Som e animação do golpe têm ritmo próprio no cliente** (um golpe a cada 1,2 s), sem acompanhar as tentativas reais da simulação (a cada 4 ticks). Sincronizar quando houver animações de verdade.
- **Portas sempre carregam fechadas.** O estado das portas não é salvo, de propósito, por enquanto. Quem salvou parado no vão volta num tile ao lado da porta.
- **Bots não abrem portas.** Se o jogador fechar uma porta depois que um bot passou, o bot fica daquele lado até a porta ser aberta de novo.
- **Caminho até porta pode sair 1 tile maior que o ótimo** (heurística do A\* mira a porta, não os vizinhos dela). Sem efeito na jogabilidade hoje.
- **Parar o jogo pelo botão "Stop" do editor Godot encerra o processo sem o save final.** O progresso volta para o último autosave (no máximo 1 minuto). Fechar a janela do jogo salva normalmente.

## Pedidos para patches futuros

- **XP subindo em cima do personagem** enquanto ele coleta (pedido do dono). Hoje o "+XP" aparece no centro da tela.
