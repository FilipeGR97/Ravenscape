# Bugs

Prioridades e regras em `CLAUDE.md`, seção 9. Todo bug corrigido ganha teste de regressão.

| Id | Prioridade | Descrição | Como reproduzir | Status |
|---|---|---|---|---|
| — | — | Nenhum bug registrado. | — | — |

## Limitações conhecidas (não são bugs)

- **Falha no save final ao fechar só aparece no log** (`godot.log`), porque a janela já está fechando. Resolver antes do Patch 3 (inventário/banco): segurar o fechamento, salvar e mostrar aviso se falhar.
- **Jogo exportado ainda não acha a pasta `data/`:** em desenvolvimento ela é lida direto do repositório. Ao fazer o primeiro export (Patch 10), copiar `data/` junto do executável e ajustar `DataPaths`.
- **Largar um item faz ele sumir.** Itens no chão chegam junto com o loot (Patch 4). Até lá, Ctrl+clique destrói o item; use com cuidado.
- **Minério ainda não tem uso** (forja no Patch 6) e **não há banco** (Patch 3). Por enquanto, largue o minério para continuar minerando.
- **Arte, ícones e sons são provisórios:** formas simples seguindo os cartões de identidade, e sons gerados em código. A arte de verdade vem depois do portão de qualidade do Patch 2.5.
- **Minimapa e orbes de vida/energia** (UI base do roadmap de arte) ficam para o Patch 4, quando existirem vida e energia.
- **Árvores, rochas e fogueiras não são salvas:** ao abrir o jogo, todas estão disponíveis e as fogueiras somem.
- **Portas sempre carregam fechadas.** O estado das portas não é salvo, de propósito, por enquanto. Quem salvou parado no vão volta num tile ao lado da porta.
- **Bots não abrem portas.** Se o jogador fechar uma porta depois que um bot passou, o bot fica daquele lado até a porta ser aberta de novo.
- **Caminho até porta pode sair 1 tile maior que o ótimo** (heurística do A\* mira a porta, não os vizinhos dela). Sem efeito na jogabilidade hoje.
- **Parar o jogo pelo botão "Stop" do editor Godot encerra o processo sem o save final.** O progresso volta para o último autosave (no máximo 1 minuto). Fechar a janela do jogo salva normalmente.
