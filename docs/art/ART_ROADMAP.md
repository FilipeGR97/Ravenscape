# Roadmap de Arte — Ravenscape

A arte **não é um patch único**. É uma **trilha que anda junto com os patches**. Cada patch entrega a arte do que ele introduz, e existe **um patch de look-dev** logo após o Patch 2 para fixar a qualidade antes de produzir em volume.

Regra: **nenhuma arte em volume antes do portão de qualidade do Patch 2.5.**

---

## Visão geral

| Patch | Foco do sistema | Entrega de arte |
|---|---|---|
| **1** (em andamento) | Mundo e movimento | **Sem produção de arte.** Greybox em escala real, medição de desempenho, overlay de debug |
| **2** | Habilidades e coleta | Arte funcional de coleta (árvores, rochas, ferramentas), ícones de habilidades, UI base |
| **2.5** | **Look-dev da Região 1** | **Portão de qualidade.** Atmosfera, vegetação, água, UI skin, Style Lock Sheet, "tiro de herói" |
| **3** | Itens, banco, loja, save | Kit modular de cidade, NPC base, ícones de itens, UI de banco/loja |
| **4** | Combate base | Personagem modular, primeiros monstros, animações de combate, hit splats |
| **5** | Distância, magia, dinâmica | Arco/flechas, cajado, efeitos de poder (Regra do Brilho) |
| **6** | Produção | Peixes, comida, forja, bigorna, barras, fogueira/forno |
| **7** | NPCs e quest | NPCs principais, adereços únicos |
| **8** | Dungeon e boss | Kit de dungeon, boss, marcações de ataque no chão |
| **9** | Bots, trade, PvP | Kit da terra selvagem, variações dos bots, avisos de zona |
| **10** | Polimento | Céu, partículas, música/sons, UI final, passada de desempenho |

---

## Patch 1 — o que muda (sem produzir arte)

Somente isto, para não quebrar o escopo do patch:
1. **Overlay de debug de desempenho** (FPS, draw calls, triângulos, memória de vídeo), ligado por tecla/configuração.
2. **Greybox em escala real:** 1 tile = 1 m, personagem placeholder ≈ 1,8 m, referência de altura de portas e casas.
3. **Luz, sombra e névoa básicas** para medir custo (uma luz direcional com sombra em cascata + névoa).
4. **Baseline de desempenho** registrado em `docs/PERFORMANCE.md`, comparando com os orçamentos de `ART_BIBLE.md`, seção 12. Se algum número for irrealista, **propor ajuste** (em `docs/propostas/`).

Nada de modelagem, texturas, ícones ou interface final agora.

---

## Patch 2 — Arte funcional de coleta

- **Árvores (3 tipos)** + toco (esgotada). Silhueta distinta entre os tipos.
- **Rochas de minério (3 tipos)** + versão esgotada.
- **Ferramentas:** machado e picareta (1 tier inicial, com cartão de identidade).
- **Ícones:** habilidades (as do MVP) e itens básicos (toras, minérios).
- **UI base:** painel de inventário (28 slots), painel de habilidades, minimapa, chat básico, orbes de vida/energia. Moldura **funcional**, ainda não final.
- **Feedback:** efeito de subir de nível (curto, sem brilho em itens), partícula de coleta.
- Arte **provisória honesta**: simples, dentro do orçamento, sem fingir acabamento final.

---

## Patch 2.5 — Look-dev da Região 1 (portão de qualidade)

**Objetivo:** transformar o protótipo em algo bonito e coerente, **e travar o estilo** antes de produzir em volume.

Entregas:
1. **Style Lock Sheet** (arte original aprovada pelo dono) e **Prompt Base** refinado.
2. **Perfis de atmosfera** (cidade, floresta, selvagem, caverna/dungeon, ruínas) com névoa, luz e grading.
3. **Sistema de vegetação** (MultiMesh, vento, densidade por preset) e **shader de água** com espuma de borda.
4. **Tochas e fogueiras** (luz pontual sem sombra + halo + oscilação).
5. **Terreno** com mistura de camadas e caminhos.
6. **UI skin v1** (moldura, ícones-base, tooltips, hit splats).
7. ~~Ciclo de dia/noite~~ **DECIDIDO (dono, 2026-11-28): não há ciclo de dia e noite.** A luz muda pelo lugar: clara nas vilas e campos, mais sombria na floresta e escura só em lugares obscuros (terra selvagem, cavernas, dungeons).
8. **Corpo base do personagem** (decisão do dono, 2026-11-30): procedural, 7 partes e 5 cores trocáveis, parado e andar, para as capturas não mostrarem uma cápsula. Equipamento e combate ficam no Patch 4.
9. **Tiro de herói:** uma cena montada com 3 capturas (cidade, floresta, selvagem) para o dono aprovar.
10. Medição de desempenho dentro do orçamento, nos 3 presets.

**Status (2026-11-30):** as 10 entregas estão feitas. Capturas e Style Lock Sheet em `docs/art/STYLE_LOCK.md`; medição nos 3 presets em `docs/PERFORMANCE.md`. **Aguardando a aprovação do dono.**

**Portão:** o dono aprova as 3 capturas e a medição de desempenho. **Só então** entra a produção em volume.

---

## Patch 3 — Cidade e itens

- **Kit modular de casas** (paredes, telhados, escadas, janelas, portas, varandas): poucas peças combináveis.
- Banco, loja, taverna, ferreiro, poço, cercas, lampiões, barris, caixas, pontes.
- **NPC base** (corpo modular + 4–6 variações de roupa).
- **Ícones de itens** (~40–60) com moldura de raridade.
- **UI:** banco, loja, equipamento em silhueta, tooltips.

## Patch 4 — Combate

- **Corpo modular do jogador**, com peças dos primeiros tiers de armadura.
- **3 monstros iniciais** com silhuetas diferentes + animações (parado, andar, atacar, dano, morte).
- Armas corpo a corpo (1–2 famílias) com **cartão de identidade** e máscara emissiva apagada.
- **Hit splats**, barras de vida, efeito de impacto, animação de morte.

## Patch 5 — Distância e magia

- Arco e flechas, cajado.
- **Efeitos de poder (3–4 feitiços/especiais):** curtos, de cor própria, **acendem só no uso** (Regra do Brilho).
- Ícones de feitiços.

## Patch 6 — Produção

- Peixes, ingredientes, comidas (cru/cozido/queimado).
- Fogueira, forno, forja, bigorna, minérios e barras.
- Ícones de itens de produção.

## Patch 7 — NPCs e quest

- 8–10 NPCs com **1 detalhe memorável** cada.
- Adereços únicos e itens de quest.
- Janela de diálogo com estilo próprio.

## Patch 8 — Dungeon e boss

- **Kit de dungeon** (paredes de facetas grandes, pilares, portas, braseiros, grades, escadas).
- Perfil de atmosfera de dungeon (azul-petróleo + laranja de tocha, **legível**).
- **Boss** com silhueta marcante, fases e **marcações de ataque no chão** (decals).

## Patch 9 — Selvagem e bots

- **Kit da terra selvagem:** ossos, ruínas, corvos, árvores secas, névoa densa.
- Variações visuais dos bots (reuso do corpo modular).
- Aviso de entrada na zona e linha de fronteira no minimapa.

## Patch 10 — Polimento

- Céu, partículas finais, sons e música por região.
- UI final (ícones, molduras, estados).
- **Passada de desempenho** e ajuste de presets.

---

## Inventário estimado da Região 1 (meta de escopo, ajustável)

| Categoria | Quantidade alvo |
|---|---|
| Itens (equipamento, ferramentas, comida, materiais, poções) | 50–70 |
| Monstros (famílias) | 6–8 |
| NPCs | 8–10 |
| Tipos de árvore / rocha | 3 / 3 |
| Peças do kit de cidade | 25–40 |
| Peças do kit de dungeon | 15–25 |
| Ícones de habilidade | 10–12 |
| Feitiços/poderes | 4 |
| Perfis de atmosfera | 5 |

> Esses números **limitam o escopo** para a primeira região ser completa e polida. O mundo cresce depois, **região por região**, com o mesmo processo.

---

## Catálogo de conteúdo (nomes, descrições, lore)

Antes de cada patch, o dono e o Claude (no chat) definem o **catálogo de conteúdo** daquele patch: nomes de itens e habilidades, descrições do "Examinar", cartões de identidade (silhueta, material, 3 cores, detalhe, cor de poder). Isso é salvo em `data/` e em `docs/catalogo/` e **precede** a produção da arte.
