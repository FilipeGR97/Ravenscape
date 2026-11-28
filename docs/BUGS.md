# Bugs

Prioridades e regras em `CLAUDE.md`, seção 9. Todo bug corrigido ganha teste de regressão.

| Id | Prioridade | Descrição | Como reproduzir | Status |
|---|---|---|---|---|
| — | — | Nenhum bug registrado. | — | — |

## Limitações conhecidas (não são bugs)

- **Falha no save final ao fechar só aparece no log** (`godot.log`), porque a janela já está fechando. Resolver antes do Patch 3 (inventário/banco): segurar o fechamento, salvar e mostrar aviso se falhar.
- **Backup antes de migrar o schema do save:** hoje só existe a migração 0→1 (arquivo novo), então não há risco. Ao criar a primeira migração de um save que já tem dados, copiar o arquivo para `ravenscape.db.v{N}.bak` antes de migrar.
- **Parar o jogo pelo botão "Stop" do editor Godot encerra o processo sem o save final.** O progresso volta para o último autosave (no máximo 1 minuto). Fechar a janela do jogo salva normalmente.
