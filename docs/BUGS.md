# Bugs

Prioridades e regras em `CLAUDE.md`, seção 9. Todo bug corrigido ganha teste de regressão.

| Id | Prioridade | Descrição | Como reproduzir | Status |
|---|---|---|---|---|
| — | — | Nenhum bug registrado. | — | — |

## Limitações conhecidas (não são bugs)

- **Falha no save final ao fechar só aparece no log** (`godot.log`), porque a janela já está fechando. Resolver antes do Patch 3 (inventário/banco): segurar o fechamento, salvar e mostrar aviso se falhar.
- **Jogo exportado ainda não acha a pasta `data/`:** em desenvolvimento ela é lida direto do repositório. Ao fazer o primeiro export (Patch 10), copiar `data/` junto do executável e ajustar `DataPaths`.
- **Mensagens de recusa ficam no código do HUD de debug** (`DebugHud.cs`). Vão para arquivo de dados quando existir a caixa de chat de verdade.
- **Portas sempre carregam fechadas.** O estado das portas não é salvo, de propósito, por enquanto. Quem salvou parado no vão volta num tile ao lado da porta.
- **Bots não abrem portas.** Se o jogador fechar uma porta depois que um bot passou, o bot fica daquele lado até a porta ser aberta de novo.
- **Caminho até porta pode sair 1 tile maior que o ótimo** (heurística do A\* mira a porta, não os vizinhos dela). Sem efeito na jogabilidade hoje.
- **Parar o jogo pelo botão "Stop" do editor Godot encerra o processo sem o save final.** O progresso volta para o último autosave (no máximo 1 minuto). Fechar a janela do jogo salva normalmente.
