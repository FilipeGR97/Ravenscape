# 0004 — Terreno próprio gerado a partir da grade de tiles

- **Data:** 2026-11-28
- **Status:** aceita (decisão do dono do projeto)
- **Patch:** 1 — Mundo e movimento

## Contexto

O plano (seção 5 e decisão aberta nº 4) deixava para o Patch 1 a escolha entre um plugin de terreno (ex.: Terrain3D) ou malha própria gerada por heightmap.

## Decisão

O terreno é **desenhado em C# a partir do mesmo arquivo de dados da colisão** (`data/world/<id>.json`). Não há plugin.

## Por quê

- **O visual nunca discorda da colisão.** As duas coisas vêm do mesmo arquivo. Com um plugin, a colisão de tiles teria de ser extraída do terreno esculpido por uma ferramenta, e qualquer diferença viraria bug ("vejo chão, mas não consigo andar").
- **Sem dependência nova.** O Terrain3D é uma GDExtension em C++ com API pensada para GDScript.
- **Leve:** chão e paredes usam MultiMesh (uma chamada de desenho para cada um).

## Consequências

- O Patch 1 é plano (sem relevo). Para ter altura por tile depois, é só acrescentar um campo ao formato do mapa, sem trocar a abordagem.
- Visual de "blocos" no mapa de teste. Arte de verdade (modelos low-poly por cima dos tiles) entra quando a Região 1 for construída.
