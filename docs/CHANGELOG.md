# Changelog

Notas de cada patch, do mais recente para o mais antigo.

## Patch 0 — Fundação (em andamento)

### Adicionado
- Estrutura de pastas do plano (`docs/`, `data/`, `src/`, `tests/`, `tools/`).
- Solution .NET 10 (`Ravenscape.slnx`) com `Shared`, `Server`, cliente Godot e três projetos de teste.
- **Shared:** nome do jogo em uma constante (`GameInfo.Name`), regras de tick (600 ms), autosave (100 ticks = 1 min) e limite de comandos por tick; protocolo com `IGameConnection`, comandos e mensagens.
- **Server:**
  - `TickClock`: converte tempo real em ticks, sem acumular erro e sem "efeito avalanche" depois de travadas (no máximo 5 ticks recuperados de uma vez).
  - `TickPipeline`: ordem fixa de fases (entradas → movimento → NPCs → combate → habilidades → saves → envio de estado), testada.
  - `GameSimulation`: simulação autoritativa, sem dependência da Godot.
  - `SimulationHost`: roda a simulação em thread própria, então o FPS do cliente não altera o ritmo do jogo.
  - `LocalGameConnection`: implementação offline de `IGameConnection`.
  - Save em SQLite com transação, versão de schema (`PRAGMA user_version`) e migrações.
  - Autosave a cada minuto, save sob pedido e save ao fechar o jogo.
- **Cliente Godot:** cena principal com HUD de debug (tick atual, status do save, botão "Salvar agora").
- 54 testes automáticos (regras, relógio, pipeline, simulação, host, save, integração ponta a ponta).

### Segurança dos dados
- Save ilegível ou de versão mais nova **não** é sobrescrito: o jogo recusa iniciar e mostra o erro.
- Falha ao salvar sempre gera log de erro e aviso na tela.
- Se a simulação travar com erro inesperado, ela para **sem salvar**, para um estado quebrado nunca sobrescrever o último save bom.

### Alterado
- .NET 8 → .NET 10 LTS (ver `docs/decisoes/0001-dotnet-10.md`).
