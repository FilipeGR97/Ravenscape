# Referências visuais — Ravenscape

> **Uso interno.** Estas imagens são capturas de tela de outros jogos, guardadas **só como referência de direção** (clima, leitura, composição, organização de interface). O dono do projeto deixou claro: **são a base, não uma réplica.**
>
> **É proibido:** usar qualquer uma delas (ou recorte) como textura, modelo, ícone, sprite, fundo de interface, **ou como imagem de entrada em ferramenta de IA** (img2img, ControlNet, "style reference", treino/fine-tune). O estilo do Ravenscape é descrito em palavras e em arte **original** (ver `ART_BIBLE.md` e `ART_PIPELINE.md`).
> **Se o repositório for tornado público**, remover esta pasta ou movê-la para fora do versionamento.

Abra e **olhe** cada imagem antes de produzir qualquer arte ou interface. Há também um **vídeo de gameplay** do dono, organizado por assunto em [`VIDEO_REFERENCIA.md`](VIDEO_REFERENCIA.md). Para cada uma: o que aproveitar, o que evitar e em que patch ela importa.

---

## 00 — `00_pantano_sombrio_atmosfera.png`
**O que é:** vila em pântano, névoa verde, tochas, grama densa, interface com orbes de vida/mana e minimapa circular.
**Aproveitar:**
- **Atmosfera barata e forte:** névoa de cor sólida + luz quente pontual das tochas contra o verde frio. É a principal referência de tom para **floresta e terra selvagem**.
- Contraste de temperatura de cor (quente das tochas vs. frio do ambiente) guiando o olhar.
- Fumaça de chaminé e detalhes de vida (barco, doca, NPC) que fazem o lugar parecer habitado.
**Evitar:** densidade de grama e de vegetação desse nível em todo lugar (custo alto). Usar só em pontos de foco.
**Patch:** 2.5 (look-dev) e 9 (selvagem).

## 01 — `01_ruinas_torre_arcana.png`
**O que é:** ruínas de pedra, torre com cristal luminoso no topo, árvores secas retorcidas, ponte de corda e madeira, céu estrelado em azul.
**Aproveitar:**
- O **toque arcano-tecnológico discreto**: uma estrutura antiga com cristal/energia no topo, em meio a ruínas medievais. É exatamente a dosagem desejada para "medieval com toque futurista".
- Silhuetas fortes (torre, estátua, arcos) legíveis de longe.
- Árvores secas com forma gráfica (galhos grossos e simples).
**Evitar:** armaduras com runas **acesas em repouso** (nesta imagem as armaduras brilham). No Ravenscape o brilho só acende em **uso de poder/ataque** (ver Regra do Brilho).
**Patch:** 2.5 (ruínas), 8 (dungeon/boss).

## 02 — `02_vila_riacho_cidade_viva.png`
**O que é:** vila com casas de enxaimel e telhado vermelho, riacho turquesa, ponte de pedra, árvores estilizadas.
**Aproveitar:**
- Paleta de **cidade viva**: telhados terracota, madeira, pedra clara, água turquesa. Saturação média-alta, valores bem separados.
- Formas simples e "gordinhas", telhados com curvatura marcante: reconhecíveis de longe.
- Água com shader simples e margem clara (sem reflexão complexa).
- Caminho de pedra irregular com transição suave para grama.
**Evitar:** quantidade de detalhe de cada casa. Usar **kit modular** (poucas peças que se combinam) para segurar o custo.
**Patch:** 3 (cidade) e 2.5 (look-dev).

## 03 — `03_vila_combate_ui_tooltip.png`
**O que é:** cena com casa de palha, trilha de pedras, inimigos pequenos, combate; interface com painéis, caixa de loot e **tooltip de item** (precisão, tipo, velocidade de ataque, alcance).
**Aproveitar:**
- **Tooltip de item** com os atributos essenciais em linhas curtas: é o modelo para o nosso (precisão, tipo, velocidade, alcance, requisitos).
- Janela de **loot** separada, com valor total e "pegar tudo".
- Barra de vida flutuante curta sobre os combatentes.
- Hera/vegetação nas paredes como detalhe barato de textura.
**Evitar:** quantidade de painéis abertos ao mesmo tempo. Nosso MVP tem menos.
**Patch:** 3 (itens), 4 (combate/loot).

## 04 — `04_caverna_equipamento_hitsplat.png`
**O que é:** versão mobile, caverna com tochas, monstros grandes, **números de dano roxos sobre o personagem**, painel "Worn Equipment".
**Aproveitar:**
- **Hit splats** com ícone + número, legíveis em fundo escuro.
- Painel de equipamento com slots em **disposição de silhueta de corpo** (cabeça, capa, colar, arma, corpo, escudo, pernas, mãos/pés/anel).
- Iluminação de caverna em marrom-alaranjado (luz de tocha) com sombras profundas.
**Evitar:** ícones e molduras idênticos. Fazer os nossos.
**Patch:** 3 (equipamento), 4 (hit splats).

## 05 — `05_dungeon_gelo_silhuetas.png`
**O que é:** dungeon de gelo/pedra azul-petróleo, água com espuma, pilares, grupo de jogadores e criaturas grandes.
**Aproveitar:**
- Paleta **fria e limpa** para uma região específica (azul-petróleo, branco-gelo, acentos quentes mínimos).
- **Silhuetas de monstros bem diferentes** entre si (criaturas vermelhas e verdes grandes contra o chão azul): leitura imediata de ameaça.
- Espuma de borda na água, desenhada por profundidade (técnica barata).
- Kit de ruínas repetível (pilares, arcos, barris).
**Evitar:** muitos personagens/efeitos ao mesmo tempo (fase offline não precisa disso).
**Patch:** 8 (dungeon) e 2.5 (shader de água).

## 06 — `06_caverna_escura_tochas_barras_vida.png`
**O que é:** caverna escura azul-acinzentada com braseiros alaranjados, lobos/criaturas, hit splats vermelhos, barras de vida sobre as cabeças, interface inferior.
**Aproveitar:**
- **Caverna legível mesmo escura:** base azul-escura + **pontos de luz alaranjados** em braseiros. O jogador sempre enxerga o caminho.
- Hit splats vermelhos com ícone de arma.
- Paredes de rocha com facetas grandes (poucos triângulos, forma forte).
- Barras verde/vermelha sobre o alvo.
**Evitar:** deixar a área tão escura que perca legibilidade. Piso mínimo de luminosidade nos perfis de atmosfera.
**Patch:** 2.5 (perfil de caverna), 4, 8.

## 07 — `07_multidao_castelo_ui_densa.png`
**O que é:** muitos jogadores com trajes diferentes na frente de um castelo; interface muito cheia (chat, habilidades, barras de ação).
**Aproveitar:**
- **Diversidade de silhuetas e cores de equipamento**: cada jogador é reconhecível. É o "efeito de identidade" que queremos nos itens.
- Organização geral da tela: chat à esquerda, minimapa e painéis à direita, barras de vida/energia embaixo.
- Heráldica simples (escudos, bandeiras, estátuas) dando identidade ao castelo.
**Evitar:** a densidade total da UI. É referência de **longo prazo**, não de MVP.
**Patch:** 3 (UI), 10 (polimento).

## 08 — `08_ambiente_floresta_vila_ref_nivel_de_detalhe.png`
**O que é:** captura de outro MMO (WoW retail): floresta densa, vila com telhados azuis, caminho de pedra, lanternas, rosas, chaminés fumegando.
**Aproveitar:**
- **Composição ambiental:** caminho que conduz o olhar até a vila, foco de cor (flores vermelhas), lanternas e fumaça.
- Vegetação por **volumes de copa** (grandes massas de folhas), não folha por folha.
**Evitar:** o nível de detalhe e de efeitos: é produção AAA. É **teto de qualidade, não meta de custo**. Nosso orçamento é bem menor (ver `ART_BIBLE.md`, seção 12).
**Patch:** 2.5.

## 09 — `09_selvagem_pvp_terreno_escuro.png`
**O que é:** zona de PvP em terreno quase vazio e escuro, números de dano, avisos de sistema ("seus itens estão seguros"), muita interface.
**Aproveitar:**
- **Terra selvagem barata:** chão escuro e pouco detalhado, silhuetas de rochas ao longe, céu fechado. Perfeito para **desempenho** e para o tom sombrio.
- Aviso claro de regras da zona ao entrar (risco de perda de itens).
- Linha de fronteira visível no minimapa.
**Evitar:** deixar a área "vazia" demais. Acrescentar ossos, ruínas, corvos e névoa para dar identidade sem custo alto.
**Patch:** 9 (PvP/selvagem).

## 10 — `10_painel_equipamento_classico.png`
**O que é:** painel de equipamento clássico ao lado de um personagem com máscara vermelha de chifres, arco e bastão.
**Aproveitar:**
- **Disposição de slots em forma de corpo** e leitura imediata do conjunto equipado.
- Peso total no rodapé do painel.
- Como a **cor e a silhueta** (máscara vermelha, calça listrada, bastão espinhoso) deixam o conjunto único: modelo do "cartão de identidade" de item.
**Evitar:** copiar o layout idêntico; adaptar à nossa moldura.
**Patch:** 3.

## 11 — `11_ui_orbs_abas_laterais.png`
**O que é:** interface clássica em versão mobile: orbes de vida/energia ao lado do minimapa, abas laterais com ícones, inventário e equipamento com molduras de pedra.
**Aproveitar:**
- **Orbes de vida/energia colados ao minimapa**, economizando espaço.
- Abas de ícones grandes e claros (inventário, habilidades, equipamento, magia, social).
- Ícones de item **fortes e legíveis em 32–48 px**, com contorno escuro.
**Evitar:** estilo pixelado/baixíssima resolução. O nosso é 3D estilizado mais limpo.
**Patch:** 2 (inventário) e 3.

## 12 — `12_painel_habilidades_grade.png`
**O que é:** painel de habilidades em grade de 3 colunas, cada célula com ícone e "nível atual / nível base".
**Aproveitar:**
- **Grade compacta**: ícone + nível, leitura imediata. Ao passar o mouse, mostra XP atual, XP restante e próximo nível.
- Ordem lógica por grupos (combate, coleta, produção, utilidade).
**Evitar:** reutilizar a ordem e os ícones idênticos.
**Patch:** 2.

---

## Resumo do que as referências ensinam

| Tema | Lição |
|---|---|
| Clima | Névoa de cor + luz quente pontual criam tom sombrio **barato** (00, 06). |
| Leitura | Silhueta e cor dominante identificam objeto/monstro/item de longe (05, 07, 10). |
| Cidade | Formas simples e arredondadas, paleta quente, kit modular (02, 08). |
| Selvagem | Terreno escuro e pouco detalhado, perigo comunicado por clima e avisos (09). |
| Arcano | Uma estrutura antiga com cristal no topo, não tecnologia por toda parte (01). |
| UI | Orbes no minimapa, tooltip claro, equipamento em silhueta, habilidades em grade (03, 04, 10, 11, 12). |
| Teto de custo | O que o AAA faz (08) é inspiração, não orçamento. |
