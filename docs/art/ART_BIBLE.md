# Bíblia de Arte — Ravenscape

**Versão 0.1.** Direção visual para todo o projeto. As decisões marcadas como **DECIDIDO** vieram do dono do projeto e valem sobre qualquer sugestão. O resto é proposta inicial, sujeita a validação com medição de desempenho e com playtest.

Referências visuais: `references/REFERENCES.md` (olhar as imagens antes de produzir qualquer coisa).

---

## 0. Decisões do dono (DECIDIDO)

1. **Medieval com toque futurista discreto**, sem perder a essência clássica.
2. **Brilho e energia só em uso.** Nada de armas/armaduras brilhando em repouso (por enquanto). O brilho aparece **só quando o jogador usa um poder ou ataca**.
3. **Cada item, tier e região tem identidade e cores próprias.** Nada de "o mesmo item com número maior".
4. **Desempenho vale mais do que gráfico de ponta.** Bonito sim, pesado não.
5. A arte será feita **com IA**, em pipeline controlado para chegar à qualidade de um artista (ver `ART_PIPELINE.md`).
6. As imagens de referência são **base de direção, não réplica.**
7. O tom varia por região: acolhedor nas cidades, sombrio na terra selvagem, cavernas, dungeons e covis de boss.

---

## 1. Princípios

1. **Legibilidade primeiro.** O jogador reconhece árvore, minério, NPC, inimigo, porta, banco e fogueira a distância, só pela silhueta e cor dominante.
2. **Poucas formas, bem escolhidas.** Silhueta forte vale mais que detalhe.
3. **Cor com função.** Cor indica região, tier, ameaça e interatividade. Nunca decoração aleatória.
4. **Contraste de valor** (claro/escuro) antes de contraste de cor.
5. **Coesão acima de detalhe.** Um jogo com estilo uniforme e simples parece melhor do que um com peças ótimas em estilos diferentes.
6. **Desempenho por design.** Cada asset nasce dentro de um orçamento, não é "otimizado depois".
7. **Atmosfera antes de geometria.** Névoa, cor de luz e grading criam clima mais barato que modelar mais coisas.

---

## 2. Estilo visual

**Alvo:** "RuneScape clássico reinterpretado com tecnologia moderna", em **low-poly estilizado, com aparência pintada à mão.**

- **Modelagem:** formas simples e arredondadas, facetas grandes. Ferramentas, mãos e pés levemente exagerados para leitura de longe.
- **Texturas:** **atlas de paleta + gradientes** (cor por material), pouco ruído. Textura pintada só onde ajuda (pedra, madeira, terreno).
- **Sombreamento:** iluminação direta simples, leve realce de borda (rim), **sem PBR pesado e sem normal maps complexos.** Isso substitui a sugestão genérica de "PBR quando apropriado" da spec original.
- **Contorno:** nenhum por padrão. Opção futura para destacar objeto interativo sob o mouse (realce, não contorno permanente).
- **Proporções de personagem:** realistas-estilizadas, cabeça levemente maior, silhueta clara. Câmera alta, então a leitura vem da cabeça, ombros e arma.

---

## 3. Medieval com toque futurista (arcano-tecnológico)

**Dosagem:** cerca de **95% medieval / 5% arcano** nas cidades e **90/10** em ruínas, dungeons e magia.

**Permitido (o "futurista" é arcano, não sci-fi):**
- Runas gravadas em pedra, metal e armas (apagadas em repouso).
- **Cristais** como fonte de energia em ruínas e estruturas antigas (ref. 01).
- Torres/faróis arcanos antigos, aparatos de engrenagens e mecanismos mágicos nas ruínas.
- Metais com inscrições, peças encaixadas, juntas mecânicas elegantes em armaduras de tiers altos.

**Fora do estilo:** neon, lasers, painéis tecnológicos, plástico, superfícies lisas e frias demais, cores saturadas "de videogame futurista".

---

## 4. Regra do Brilho (emissão) — DECIDIDO

1. **Em repouso, nada que o jogador usa emite luz.** Armas, armaduras, ferramentas, joias: nenhuma brilha.
2. **Exceções diegéticas** (fontes de luz do mundo): tochas, fogueiras, lampiões, braseiros, janelas acesas, **cristais de ambiente** em locais específicos (ruínas, dungeons).
3. **Runas e entalhes existem no modelo**, mas "apagados". O material tem uma **máscara emissiva** que fica em 0.
4. **Ao usar poder, ataque especial ou feitiço:** a máscara emissiva acende por uma curta duração com a **cor de poder do item** (cada item tem a sua) e apaga ao terminar.
5. **Implementação sugerida:** canal de máscara emissiva no atlas do item + parâmetro de shader `power_glow` (0 a 1) controlado por evento de animação/dados. Dados do item: `power_color`, `glow_on` (ex.: `special`, `spell`).
6. **Custo:** bloom leve **só** acima de um limiar de emissão. O preset Baixo desliga o bloom e mantém apenas a mudança de cor.
7. Exceção futura (item raríssimo que brilha em repouso) só por **proposta aprovada**.

---

## 5. Identidade por item — "Cartão de identidade"

Todo item de equipamento relevante tem um cartão (em `data/items/`, campos de arte):

| Campo | Exemplo (ilustrativo) |
|---|---|
| Nome e tier | definido no catálogo de conteúdo |
| Família / silhueta | capuz pontudo, ombreira larga, lâmina curva |
| Material | couro curtido, ferro escuro, osso, madeira clara |
| Cor primária / secundária / acento | 3 cores, nesta ordem de peso |
| **Detalhe assinatura** | 1 elemento que só esse item/tier tem |
| **Cor de poder** | cor que acende só no uso (Regra do Brilho) |
| Região de origem | onde faz sentido ver esse estilo |

**Regras:**
- Dois itens do mesmo slot **precisam diferir em silhueta OU em cor primária**.
- Tiers diferentes se distinguem por **silhueta + material**, não só por cor.
- Não depender só de cor para informação (acessibilidade): a forma também comunica.
- O jogador de longe deve poder dizer "esse está com equipamento de nível alto" só pela silhueta.

---

## 6. Paletas e atmosfera por região (direção)

| Região | Cor dominante | Acento | Luz | Névoa / clima |
|---|---|---|---|---|
| **Cidades e vilas** | terracota, madeira, pedra clara | azul-água, vermelho-flor | sol quente, sombras suaves | pouca névoa, céu claro |
| **Estradas e campos** | verdes médios, terra | amarelo-trigo | sol neutro | névoa leve ao fundo |
| **Floresta** | verde profundo, âmbar | luz filtrada dourada | luz entre copas | névoa média esverdeada |
| **Terra selvagem (PvP)** | oliva dessaturado, cinza, preto-corvo | vermelho-sangue, roxo-corvo | céu fechado, pouca luz direta | **névoa densa**, ossos, corvos |
| **Cavernas e dungeons** | azul-petróleo escuro, rocha | **laranja de tocha/braseiro** | pontos de luz quentes | escuro, mas **legível** (piso mínimo de luminosidade) |
| **Ruínas arcanas** | pedra azul-acinzentada | cristal ciano/violeta (só diegético) | luz fria, estrelas | névoa baixa |

**Cor de assinatura do Ravenscape:** **preto-corvo** (azul-escuro quase preto), usado na marca, em heráldica e nos detalhes de interface. As cores de cada região são ajustadas por **perfil de atmosfera** (seção 10).

---

## 7. Personagens, monstros e NPCs

- **Jogador:** **um único rig humanoide**, corpo **modular** (peças por slot de equipamento), compatível também com os **bots**. Personalização inicial pequena (cabelo, tom de pele, 2 corpos).
- **Armaduras e roupas:** malhas "skinadas" ao mesmo rig, **1 material do atlas por peça**. Troca de equipamento = troca de peças, sem recalcular nada pesado.
- **Monstros:** **silhueta única por família** (ref. 05), cor dominante ligada à região. Ameaça comunicada por tamanho e forma, não só por número.
- **NPCs:** reaproveitam o corpo modular com roupas e adereços próprios. **Cada NPC tem 1 detalhe memorável** (chapéu, cicatriz, ferramenta).
- **Animações:** biblioteca única compartilhada (parado, andar, correr, ataque por tipo, defesa, dano, morte, coleta, cozinhar, forjar, magia, comer, interagir), com retarget entre corpos. Exageradas o suficiente para serem entendidas de longe.

---

## 8. Interface (UI)

**Layout do MVP** (derivado das referências 03, 04, 07, 10, 11, 12):
- **Minimapa circular** no canto superior direito, com **orbes de vida e energia** ao lado.
- **Inventário de 28 slots** (grade fixa) em painel à direita, com abas de ícones grandes (inventário, equipamento, habilidades, magia, quests, social, configurações).
- **Equipamento** em disposição de silhueta de corpo, com peso total.
- **Habilidades** em grade de 3 colunas (ícone + nível), com XP atual/restante ao passar o mouse.
- **Chat** à esquerda embaixo, com abas (Geral, Combate, Sistema, Loot).
- **Tooltip de item** com linhas curtas: nome, tipo, **precisão, velocidade, alcance, requisitos**.
- **Janela de loot** com "pegar tudo".
- **Barra de vida** curta sobre quem está em combate. **Hit splats** com ícone + número.

**Estilo:** moldura de **metal escuro + madeira/pergaminho**, detalhes de corvo, cantos em 9-slice. **Densa, mas organizada**, começando só com o essencial.
**Hit splats:** dano em vermelho, **bloqueio (0) em azul**, cura em verde, efeitos em cor própria.
**Acessibilidade:** escala de UI configurável (80% a 150%), contraste AA, informação nunca só por cor.
**Ícones:** gerados em 128 px, exibidos em 40–48 px, **iluminação fixa de cima-esquerda**, contorno escuro, **moldura de cor por raridade**, empacotados em atlas.

---

## 9. Câmera e leitura

- Câmera orbital elevada, ângulo diagonal, personagem sempre visível.
- FOV moderado, **sem profundidade de campo pesada**. A profundidade vem da **névoa por distância**.
- O jogador enxerga área considerável ao redor. Objetos interativos precisam ser reconhecíveis na distância padrão da câmera.
- Realce leve no objeto sob o mouse (interativo).

---

## 10. Iluminação e atmosfera (baixo custo)

**Perfil de atmosfera por região**, em arquivo de dados (`data/world/atmosphere/*.json`), com:
- Cor e intensidade do sol, cor ambiente, direção da luz.
- **Névoa:** cor, densidade, altura.
- **Color grading** (LUT) por região.
- Skybox, limiar de bloom, partículas de ambiente (poeira, folhas, vagalumes, neve, brasas).
- Faixa de **luminosidade mínima** (para nunca ficar ilegível).

**DECIDIDO (dono, 2026-11-28): não há ciclo de dia e noite.** A luz muda pelo lugar: clara nas vilas e campos, mais sombria na floresta e escura só em lugares obscuros (terra selvagem, cavernas, dungeons). Entre regiões, o cliente interpola os perfis suavemente.
**Tochas e fogueiras:** luz pontual **sem sombra** + halo (sprite) + oscilação por ruído. **Limite de luzes dinâmicas visíveis** (ver orçamento). As demais são "falsas" (emissivo + halo).
**Terra selvagem barata:** chão escuro e pouco detalhado, névoa densa, silhuetas ao longe (ref. 09).

---

## 11. Água, vegetação e efeitos

- **Água:** shader simples (cor por profundidade, espuma de borda, ondulação), **sem reflexão em tempo real** (usar skybox/cubemap).
- **Vegetação:** **MultiMesh**, copas em massas de volume (não folha por folha), vento no shader de vértice, **densidade configurável por preset**, grama densa só em pontos de foco.
- **Partículas:** em GPU, com orçamento por efeito (ver seção 12).
- **Efeitos de poder:** curtos, de cor própria do item, **só no uso** (Regra do Brilho).

---

## 12. Orçamentos de desempenho — hipóteses iniciais

> **São pontos de partida.** O Patch 1 deve **medir um baseline** (grayboxes com escala real, luz, névoa e sombra) e **ajustar estes números com o profiler**. Registrar resultado em `docs/PERFORMANCE.md`.

**Meta:** **60 FPS em PC de entrada** (GPU tipo GTX 1650 ou integrada recente), **1080p, preset Médio.** Presets Baixo e Alto existem.

| Item | Orçamento inicial |
|---|---|
| Triângulos visíveis por frame (cena típica) | alvo 500k–800k; teto 1,5M |
| Draw calls por frame | alvo ≤ 600; teto ≈ 1000 |
| Personagem jogador (corpo + equipamento) | 6k–10k tris |
| NPC | 3k–6k tris |
| Monstro comum / boss | 3k–8k / 15k–25k tris |
| Prop pequeno / médio | 100–800 / 800–3k tris |
| Árvore (LOD0 / LOD1 / LOD2) | 400–1500 / ~40% / impostor |
| Casa / peça de kit modular | 2k–6k / 200–1k tris |
| Textura de prop (atlas de paleta) | 256–512 px |
| Textura de personagem | 512–1024 px |
| Terreno | até 4 camadas misturadas, 1024 px cada |
| Ícones | 128 px fonte, empacotados em atlas |
| Sombras | **1 luz direcional**, 2–3 cascatas, alcance ~60–80 m |
| Luzes dinâmicas visíveis | máx. 4–6 (sem sombra) |
| Partículas ativas por efeito de poder | ≤ ~100 |
| VRAM | ≤ ~2 GB (alvo) |
| Pós-processamento | névoa + grading sempre; SSAO leve (off no Baixo); bloom só em emissivo |

---

## 13. Técnicas obrigatórias de desempenho

- **MultiMesh/instancing** para vegetação, pedras e props repetidos.
- **LOD** em tudo que se repete (e impostor para árvores distantes).
- **Atlas de material**: poucos materiais, muitos objetos por material.
- **Culling** por distância e por chunk, **streaming** de chunks.
- **Pool de objetos** para efeitos, hit splats, projéteis.
- Evitar **transparência pesada e overdraw** (grama em cartões limitados, folhagem recortada com cuidado).
- **Shaders simples**; nada de reflexão/refração em tempo real.
- **Presets** (Baixo/Médio/Alto): sombras (resolução e alcance), densidade de vegetação, SSAO, bloom, distância de desenho.

---

## 14. Portão de qualidade (um asset é reprovado se…)

- Estoura o orçamento da seção 12.
- **Quebra o estilo** (muito realista, muito detalhado, cor fora da paleta da região).
- **Silhueta ilegível** na distância padrão da câmera.
- **Brilha em repouso** (violação da Regra do Brilho).
- Escala, pivô ou nome fora do padrão do pipeline.
- Falta o **cartão de identidade** (itens) ou o registro de licença/origem.
- Parece um item existente de outro jogo.

---

## 15. O que NÃO fazer

- Não usar as imagens de referência como textura, modelo, ícone ou **entrada de IA**.
- Não misturar estilos, nem perseguir fotorrealismo.
- Não deixar item brilhando em repouso.
- Não usar normal maps pesados, reflexão em tempo real, nem dezenas de luzes com sombra.
- Não produzir arte em volume antes do **portão de qualidade do Patch 2.5** (ver `ART_ROADMAP.md`).
- Não criar item novo sem cartão de identidade.
