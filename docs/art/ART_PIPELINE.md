# Pipeline de Arte com IA — Ravenscape

**Objetivo:** produzir arte consistente, leve e com qualidade de artista usando IA como ferramenta, com **controle humano em cada portão**. O dono do projeto aprova; a IA gera; scripts validam.

> Honestidade técnica: ferramentas de IA para 3D e imagem mudam rápido e variam em qualidade. IA gera bem **props, cenário e ícones**. É mais frágil em **personagens animados, mãos, simetria e topologia**. Por isso o pipeline tem limpeza e validação obrigatórias, e **personagens/animações têm tratamento diferente** (seção 5).

---

## 1. Tipos de asset e como cada um é produzido

| Tipo | Método principal | Observação |
|---|---|---|
| Props simples (rochas, árvores, caixas, cercas, casas modulares) | **Geração procedural por script** (Blender `bpy` ou Godot) e/ou IA 3D + limpeza | Baixo custo, ótimo desempenho, estilo uniforme |
| Props com identidade (poços, banco, forja, bigorna, estátuas) | Conceito por IA de imagem → 3D por IA → limpeza no Blender | Passa pelo portão de conceito |
| Terreno e texturas | Texturas pintadas/geradas em atlas + mistura por camadas | Poucas camadas, 1024 px |
| Itens (armas, armaduras, ferramentas, comida, poções) | Conceito → 3D → limpeza → entra no **atlas de paleta** + máscara emissiva | Sempre com **cartão de identidade** |
| Ícones | IA de imagem com **template fixo** → recorte → atlas | Iluminação e moldura padronizadas |
| Monstros | Conceito → 3D → limpeza → **rig** → animações | Silhueta única por família |
| Personagem jogador/NPC base | **Modelo base único e modular** (ver seção 5) | Não gerar um personagem novo por IA a cada NPC |
| VFX (poderes, hit effects, partículas) | **Feito no engine** (partículas GPU + shader) | IA só ajuda em ideia/ícone |
| Interface (molduras, botões) | Arte original vetorial/raster, 9-slice | Não reaproveitar nada das referências |
| Nomes, descrições, lore | Escritos no chat + salvos em `data/` | Catálogo antes de cada patch |

---

## 2. Etapas de produção (para todo asset novo)

**Etapa 0 — Cartão de identidade.** Preencher o cartão (ver `ART_BIBLE.md`, seção 5): família/silhueta, material, 3 cores, detalhe assinatura, cor de poder, região.

**Etapa 1 — Conceito (portão do dono).**
- Gerar conceitos com a IA de imagem usando o **Prompt Base do Ravenscape** (seção 3).
- Mostrar **3–4 opções** ao dono do projeto. Ele escolhe ou pede ajuste.
- **Nada passa para 3D sem aprovação do conceito.**

**Etapa 2 — Geração 3D.**
- A partir do conceito aprovado (imagem gerada por **nós**, nunca das referências de outros jogos), gerar o modelo 3D na ferramenta escolhida.
- Gerar **mais de uma variação** e escolher a melhor base.

**Etapa 3 — Limpeza no Blender (automatizada onde possível).** Claude Code escreve e mantém scripts Blender (`bpy`, modo sem interface) em `tools/art/`:
- Escala em **metros reais** (1 unidade = 1 m; personagem ≈ 1,8 m).
- **Pivô** no ponto correto (base do objeto, mão da arma etc.).
- Remover faces internas, normais recalculadas, **malha dentro do orçamento** (decimate/retopo).
- **UV e cores unificadas no atlas de paleta** (poucos materiais).
- AO "assado" em cor de vértice quando ajudar, em vez de textura extra.
- Gerar **LOD1/LOD2** onde exigido.
- Criar/conferir a **máscara emissiva** (runas apagadas).
- Exportar `.glb`.

**Etapa 3b — Conferência humana.** Ver o modelo em *turntable* + captura dentro do jogo na luz padrão. O dono aprova ou pede ajuste.

**Etapa 4 — Importação no Godot.**
- Nome padrão: `tipo_nome_variante_lodN` (ex.: `prop_tree_pine_a_lod0`, `item_weapon_sword_ironclad`).
- Pasta padrão: `src/Client/assets/{props,items,characters,monsters,ui,vfx}/...`.
- Script de **validação** em `tools/art/validate_assets` (seção 4). **Falhou = não entra.**

**Etapa 5 — Registro.**
- `assets/manifest.json`: id, ferramenta usada, data, **prompt e seed**, licença, autor da aprovação.
- `docs/licencas.md`: ferramenta, termos de uso comercial verificados, data da verificação.

**Etapa 6 — Teste em cena.** Colocar no mapa e conferir silhueta na distância padrão, cor na luz de cada perfil de atmosfera e custo (draw calls/tris).

---

## 3. Prompt Base e "Style Lock Sheet"

**Problema:** IA gera cada imagem num estilo ligeiramente diferente. A solução é **travar o estilo** com material nosso.

**Style Lock Sheet:** criada no Patch 2.5 em [`STYLE_LOCK.md`](STYLE_LOCK.md), com capturas do próprio jogo (arte procedural nossa) e a paleta exata. Status: aguardando aprovação do dono.
- **Capturas de herói:** cidade, floresta e selvagem, mais o corpo base do personagem e a UI skin v1.
- **Paleta:** do chão, dos prédios, do personagem e da interface, e a luz por lugar.
- **Uso:** as gerações seguintes usam **a folha aprovada** como referência de estilo (é arte nossa, não de terceiros).
- **Ainda falta:** conceitos de arma, armadura e monstro. Eles entram na folha quando forem aprovados (Patches 4 e 5).

**Prompt Base (texto)**, refinado no Patch 2.5 a partir das capturas:
```
[tipo de asset], [descrição específica do cartão de identidade],
estilo: low-poly facetado de faces planas, poucos polígonos, levemente irregular
(nada perfeito de fábrica), aparência pintada à mão por cor chapada com gradiente
suave de baixo para cima, silhueta forte e legível de cima a 15 metros,
proporções levemente exageradas (cabeça e ombros um pouco maiores em pessoas),
medieval rústico com toque arcano discreto, materiais foscos,
paleta: [3 cores do cartão] sobre tons terrosos (terracota, creme, pedra cinza-areia,
verde-musgo, madeira marrom), fundo neutro cinza, vista 3/4,
iluminação de cima-esquerda, sem brilho/emissão, sem texto, sem marca d'água
```
**Prompt negativo fixo:** fotorrealista, PBR, texturas ruidosas, normal map detalhado, superfície lisa e perfeita, saturação de plástico, neon, brilho em equipamento, tecnologia futurista, símbolos ou logos de marcas, personagens ou interfaces de jogos existentes.

> **Proibido** usar capturas de tela de outros jogos como imagem de referência/entrada em qualquer ferramenta de IA.

---

## 4. Validação automática (`tools/art/validate_assets`)

Script (Claude Code escreve) que **reprova** o asset se:
- Triângulos acima do orçamento do tipo (ver `ART_BIBLE.md`, seção 12).
- Textura acima do tamanho permitido, ou material fora do atlas.
- Escala fora da faixa esperada ou pivô fora do padrão.
- Nome fora do padrão.
- Falta máscara emissiva em item que declara `glow_on`.
- **Material com emissão ligada por padrão** em item de uso (Regra do Brilho).
- Falta entrada no `assets/manifest.json` / licença.

Gera relatório simples (aprovados/reprovados + motivo).

---

## 5. Personagens, rig e animação (cuidado extra)

- **Um único corpo base modular** (humanoide), feito/validado com cuidado e **rigado uma vez**. Variações (altura, corpo) por *blend shapes*/escala.
- **Armaduras e roupas** são peças separadas **skinadas ao mesmo rig**; **não** rigar cada peça por IA.
- **Animações:** usar **biblioteca de animações com licença comercial** ou criar ciclos-base e **retargetar**. Animação por IA pode servir de rascunho, não como entrega final sem revisão.
- **Monstros:** rig por família, com animações mínimas (parado, andar, atacar, dano, morte).
- Se o orçamento permitir no futuro: **contratar artista/animador** só para o corpo base e para os ciclos principais. Isso dá o maior ganho de qualidade pelo menor custo.

---

## 6. Ícones (padrão)

- Gerados em **128×128**, fundo transparente, **mesma direção de luz** (cima-esquerda), **contorno escuro fino**, objeto centralizado ocupando ~80% do quadro.
- **Moldura de raridade** aplicada por código (cor por tier), não desenhada em cada ícone.
- Empacotados em **atlas** e exibidos a 40–48 px. **Teste de legibilidade** a 32 px.
- Itens parecidos têm que diferir em **silhueta**, não só na cor.

---

## 7. Licenças e direitos

- **Antes de usar qualquer ferramenta de IA no projeto**, ler e registrar os **termos de uso comercial**, a **propriedade dos resultados** e as **restrições** (alguns planos gratuitos limitam uso comercial). Registrar em `docs/licencas.md`.
- Guardar **prompts, seeds e versões** dos modelos usados em cada asset.
- Evitar pedir "no estilo de [jogo/estúdio]" e **evitar conteúdo que reproduza personagens, logos ou itens reconhecíveis** de outros jogos.
- Assets de terceiros (pacotes, sons, fontes): licença comercial registrada **antes** de entrar no repositório.
- A situação legal de arte gerada por IA varia por país e muda com o tempo. **Verificar antes de qualquer lançamento comercial.**

---

## 8. Automação que o Claude Code pode assumir

- Scripts Blender (`bpy`): limpeza, decimate, atlas, LOD, exportação em lote.
- Geradores procedurais (árvores, rochas, cercas, kits de casas).
- Validação e relatório de assets.
- Importação e configuração no Godot (materiais, LOD, MultiMesh).
- Geração de dados (`data/items/*.json`) a partir do catálogo.
- Capturas padronizadas (turntable e shot in-game) para aprovação.

**O que continua sendo do dono do projeto:** **aprovar conceito, aprovar o resultado final e decidir o estilo.** O olho humano é o portão de qualidade.
