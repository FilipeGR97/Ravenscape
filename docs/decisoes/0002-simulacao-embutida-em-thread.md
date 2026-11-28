# 0002 — Simulação embutida rodando em thread própria

- **Data:** 2026-11-28
- **Status:** aceita
- **Patch:** 0 — Fundação

## Contexto

Na fase offline a simulação roda dentro do processo do jogo. Ela precisa de ticks de 600 ms estáveis e não pode depender da Godot, para virar um servidor dedicado no futuro sem reescrita.

Havia duas opções:
1. O cliente "empurra" a simulação a cada frame (`_Process`).
2. A simulação roda em uma **thread própria** e conversa com o cliente só por filas.

## Decisão

Opção 2. Camadas:

- `GameSimulation`: lógica pura, single-thread, determinística. Sabe processar **um** tick.
- `SimulationHost`: dono da thread. Usa `TickClock` para saber quantos ticks rodar, e duas `ConcurrentQueue` (comandos entrando, mensagens saindo).
- `LocalGameConnection`: implementa `IGameConnection` em cima do host.
- No cliente, `GameConnectionNode` é o **único** ponto que sabe que a conexão é local.

## Consequências

- O FPS do cliente, travadas de render ou o editor pausado não mudam o ritmo dos ticks. É o mesmo comportamento de um servidor real.
- Só a thread da simulação toca no estado do mundo e no arquivo de save, então não há disputa de acesso.
- Na fase online, `SimulationHost` + `GameSimulation` viram o processo do servidor, e o cliente troca `LocalGameConnection` por uma conexão de rede.
- Custo: código com thread precisa de testes cuidadosos (`SimulationHostTests`). Mensagens chegam ao cliente no frame seguinte ao tick (latência de até ~16 ms, irrelevante com tick de 600 ms).
