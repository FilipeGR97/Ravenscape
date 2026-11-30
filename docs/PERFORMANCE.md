# Desempenho — Ravenscape

Orçamentos e medições. Os orçamentos vêm de [`art/ART_BIBLE.md`](art/ART_BIBLE.md), seção 12. São hipóteses iniciais e só mudam por proposta aprovada (`docs/propostas/`).

**Meta:** 60 FPS numa GPU de entrada (GTX 1650 ou integrada recente), 1080p, preset Médio.

## Como medir

1. No jogo, **F3** mostra FPS, tempo de frame, draw calls, triângulos e VRAM.
2. Para um relatório automático (3 s de aquecimento + N segundos de amostra, depois fecha sozinho):
   ```
   tools\jogar.cmd --resolution 1920x1080 --disable-vsync -- --perf-report=10
   ```
   As linhas `[Perf]` saem no terminal. Copie o resultado para a tabela de medições abaixo.
3. Para medir sempre do mesmo lugar, use o **modo foto**: `--photo=X,Z,GIRO,INCLINAÇÃO,DISTÂNCIA` para a câmera no tile (X, Z) em vez de seguir o jogador (giro 0 = olhando para o norte). Com `--photo-hide-ui` a interface some (para as capturas de herói). Exemplo: `-- --perf-report=10 --photo=40,24,30,35,22`.

## Orçamentos

| Item | Alvo | Teto |
|---|---|---|
| FPS (preset Médio, 1080p, GTX 1650) | ≥ 60 | — |
| Triângulos visíveis por frame | 500k–800k | 1,5M |
| Draw calls por frame | ≤ 600 | ≈ 1000 |
| Personagem jogador (corpo + equipamento) | 6k–10k tris | — |
| NPC | 3k–6k tris | — |
| Monstro comum / boss | 3k–8k / 15k–25k tris | — |
| Prop pequeno / médio | 100–800 / 800–3k tris | — |
| Árvore (LOD0 / LOD1 / LOD2) | 400–1500 / ~40% / impostor | — |
| Casa / peça de kit modular | 2k–6k / 200–1k tris | — |
| Textura de prop / personagem | 256–512 / 512–1024 px | — |
| Terreno | até 4 camadas, 1024 px cada | — |
| Sombras | 1 luz direcional, 2–3 cascatas, alcance ~60–80 m | — |
| Luzes dinâmicas visíveis (sem sombra) | 4–6 | — |
| Partículas por efeito de poder | ≤ ~100 | — |
| VRAM | ≤ ~2 GB | — |

## Medições

| Data | Patch | Cena | Máquina | Resolução | FPS médio | 1% baixo | Draw calls (méd/máx) | Triângulos (méd/máx) | VRAM | Observações |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-11-30 | 2.5 (final), **Médio** | Vila (`124,118,0,40,16`) | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 151 | 150 | 119 / 119 | 336k / 336k | 370 MB | **Preset-alvo.** Grama com vento, lampiões e tochas (4 luzes reais), SSAO, bloom só em emissivo, MSAA 2×. |
| 2026-11-30 | 2.5 (final), **Médio** | Floresta densa (`60,40,100,22,15`) | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 163 | 160 | 63 / 63 | 341k / 341k | 391 MB | Floresta com o dobro de pinheiros (1197 objetos no mapa) e chão de floresta. |
| 2026-11-30 | 2.5 (final), **Médio** | Selvagem (`92,226,20,35,16`) | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 150 | 144 | 50 / 50 | 272k / 272k | 370 MB | Muros de pedra seca e tochas nas ruínas. |
| 2026-11-30 | 2.5 (final), Baixo | Vila / floresta / selvagem | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 266 / 294 / 263 | 240 / 270 / 240 | 80 / 40 / 31 | 208k / 232k / 185k | 203–210 MB | Sem grama, sem SSAO, sem bloom, sem MSAA, sombra de 1 cascata (40 m), escala 3D 80% (FSR), 2 luzes reais. |
| 2026-11-30 | 2.5 (final), Alto | Vila / floresta / selvagem | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 132 / 141 / 132 | 132 / 140 / 125 | 208 / 98 / 92 | 639k / 571k / 480k | 426–445 MB | Grama 2× mais densa e até 45 m, sombra de 4 cascatas (90 m), MSAA 4×, 6 luzes reais. |
| 2026-11-30 | 2.5 (etapa 3c) | Região 1, praça da vila (`--photo=124,118,0,40,30`), chão em 2 camadas com shader procedural | GTX 1650, i5-10300H, D3D12 | 1152×648 (janela padrão) | 373 | 330 | 168 / 169 | 235k / 237k | 297 MB | Mesmos draw calls da etapa 3b. Resolução menor que a medição anterior, então o FPS não é comparável. |
| 2026-11-30 | 2.5 (etapa 3b) | Região 1, praça da vila (`--photo=124,118,0,40,30`), 9 casas medievais procedurais | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 218 | 180 | 168 / 170 | 244k / 245k | — | Dentro dos orçamentos. Cada casa é 2 malhas (térreo; andar de cima + telhado, que some com o jogador dentro). |
| 2026-11-30 | 2.5 (etapa 3a) | Região 1, floresta do norte (`--photo=40,24,30,35,22`), 811 objetos em MultiMesh por chunk 32×32 | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 245 | 220 | 122 / 124 (36 sem a interface) | 183k / 183k | 237 MB | **Dentro de todos os orçamentos.** Árvores e rochas viraram uma malha low-poly por tipo, repetida por MultiMesh; esferas e cones deixaram de usar 64 segmentos. ~90 draw calls são da interface (slots do inventário, minimapa). |
| 2026-11-28 | 2.5 (etapa 1) | Região 1 256×256, floresta do norte, 811 objetos, terreno em malha por chunk | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 296 | 284 | 1338 / 1338 | 1,08M / 1,08M | 964 MB | **Acima do teto de draw calls** (1000) e do alvo de triângulos: cada árvore/rocha ainda é desenhada como nós separados. Corrigir na etapa 3 (MultiMesh por tipo de objeto). |
| 2026-11-28 | 1 | Campo de testes 64×64, câmera padrão no spawn, jogador + 3 bots | GTX 1650, i5-10300H, D3D12 | 1920×1067 (janela) | 357 | 330 | 49 / 54 | 184k / 192k | 193 MB | **Baseline.** VSync desligado. Greybox em escala real, sol com sombra (PSSM 2 cascatas, 70 m), névoa e céu procedural. |

### Leitura do Patch 2.5 (portão de qualidade)

- **Dentro de todos os orçamentos nos 3 presets.** No Médio, a GTX 1650 em 1080p fica entre 150 e 163 FPS (a meta é 60), com 50 a 119 draw calls (alvo ≤ 600) e ~270k a 340k triângulos (alvo 500k–800k).
- O custo do Médio sobre o Baixo é quase todo por pixel (SSAO, MSAA 2× e resolução cheia); draw calls e triângulos mudam pouco. Por isso o FPS fica parecido nas três cenas.
- **Luzes:** no máximo 2, 4 ou 6 luzes pontuais reais (Baixo, Médio e Alto), sempre as mais próximas da câmera (`LightBudget`); as outras tochas mantêm chama e halo.
- Ponto de atenção do Patch 2 resolvido: as fogueiras entram no mesmo orçamento de luzes.
- **Medir de novo** quando entrarem os NPCs e o kit de cidade (Patch 3) e os monstros (Patch 4).

### Leitura do baseline (Patch 1)

- Folga enorme em tudo: **~6× acima da meta de FPS**, draw calls em **8% do alvo**, triângulos em **~25% do alvo mínimo** e VRAM em **~10%**.
- Chão (4096 blocos) e paredes são **MultiMesh**: 1 draw call cada, independente do tamanho do mapa.
- **Nenhum orçamento parece irrealista** para a engine nesta máquina, então não há proposta de ajuste. A próxima medição que importa é no **Patch 2.5**, com vegetação, água e atmosfera, nos 3 presets.

### Pontos de atenção registrados (Patch 2)

- O estado do mundo manda **todos** os objetos (árvores, rochas, fogueiras) a cada tick. Com o mapa crescendo, passar a mandar só o que mudou ou só o que está perto do jogador.
- Cada fogueira tem uma `OmniLight3D` sem sombra. Orçamento: 4–6 luzes dinâmicas visíveis. Se muitas fogueiras ficarem acesas juntas, limitar a luz às mais próximas.
