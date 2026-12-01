# Style Lock Sheet — Região 1 (Patch 2.5)

> **Status:** aguardando aprovação do dono (portão de qualidade do Patch 2.5).
> Depois de aprovada, esta folha **trava o estilo**. Toda arte nova (procedural, feita à mão ou com IA) é comparada com ela. Mudar a folha exige decisão do dono.

Toda a arte daqui foi **feita por nós, em código** (ADR 0005), sem textura de imagem, modelo ou referência de terceiros. As capturas são do próprio jogo, no preset **Médio**, com a interface escondida (`-- --photo=... --photo-hide-ui --graphics=medium`).

## 1. As capturas de herói (para aprovar)

| Lugar | Captura | O que ela trava |
|---|---|---|
| **Cidade** (Vila Inicial) | ![Cidade](style-lock/heroi_cidade.jpg) | Luz clara e quente, céu azul, névoa quase nenhuma. Casas enxaimel com terracota, casa de pedra com ardósia. Calçamento suave. Lampiões e tochas acesos, mas discretos de dia. |
| **Floresta** (Floresta do Norte) | ![Floresta](style-lock/heroi_floresta.jpg) | Mais sombria: chão de musgo verde-oliva, névoa verde-escura, sombras fundas. Silhuetas diferentes por árvore: pinheiro em camadas, cedro achatado de tronco vermelho. |
| **Selvagem** (Terra Selvagem) | ![Selvagem](style-lock/heroi_selvagem.jpg) | Escura e fria: céu cinza-chumbo, névoa densa, chão escuro com grama seca. Ruínas de pedra seca. A única luz quente é a tocha, que se lê de longe. |

Peças de apoio:

| Peça | Captura |
|---|---|
| Corpo base do personagem (Boneco v2: esqueleto, pose parada viva) | ![Personagem](style-lock/personagem_base.jpg) |
| UI skin v1 (moldura, ícones-base, tooltip, botões, hit splats) | ![UI](style-lock/ui_skin_v1.jpg) |

## 2. Linguagem de forma

- **Low-poly facetado:** faces planas (normais chapadas) e poucos segmentos (6 a 10 em volta). Todo vértice treme um pouco (1 a 4 cm), para nada parecer perfeito de fábrica.
- **Silhueta primeiro:** cada coisa tem que se ler pela forma, com a câmera alta e a ~15 m. Cabeça do personagem um pouco maior, ombros marcados, copas de árvore em massas (não folha por folha).
- **Escala real:** 1 tile = 1 m, personagem 1,8 m, porta 2,1 m, parede 2,5 m.
- **Sem textura de imagem no mundo:** a cor vem do vértice, e os detalhes (tufos, pedrinhas, rejunte, tábuas) vêm de padrões procedurais que somem com a distância.
- **Pedra empilhada à mão**, nunca cubo liso: blocos de tamanhos diferentes, levemente tortos, topo quebrado nas ruínas.

## 3. Paleta travada (sRGB)

**Chão** (`TerrainBuilder`):

| Chão | Cor |
|---|---|
| Grama | `#5E8542` |
| Chão de floresta | `#405930` |
| Trilha | `#9E8057` |
| Calçamento | `#94918A` |
| Areia | `#D1BD8A` |
| Terra | `#806B54` |
| Chão selvagem | `#45453D` |
| Assoalho | `#855E3D` |

**Prédios:**
- **Enxaimel:** reboco creme, vigas marrom-escuro, base de pedra, telhado de terracota.
- **Pedra:** pedra cinza-areia com cantoneiras mais claras, ardósia cinza-azulada.
- **Palha:** palha dourada em camadas.
- **Em todos:** janelas com moldura verde.

**Personagem:** 6 cores de cabelo, 6 de túnica, 5 de calça, 3 de bota e 6 de pele (`CharacterPalette`). Couro `#38261A`. Latão fosco `#997A40`.

**Interface** (`UiStyle`):

| Uso | Cor |
|---|---|
| Preto-corvo | `#0F121A` |
| Ferro | `#333030` |
| Madeira | `#4D3826` |
| Latão fosco | `#A88A4D` |
| Pergaminho | `#EBDBB8` |
| Destaque | `#FFD966` |

**Luz por lugar:** os valores ficam em `data/world/atmosphere.json`:
- **Cidade e campos:** clara.
- **Floresta:** sombria e esverdeada.
- **Selvagem:** escura, cinza e fria.
- **Caverna e ruínas:** perfis prontos para os próximos patches.

## 4. Luz e brilho

- **Não há ciclo de dia e noite.** A luz muda pelo lugar (decisão do dono).
- **Regra do Brilho:** nada que o jogador usa brilha em repouso. A fivela do cinto, as ferramentas e os veios de minério são foscos.
- **Fontes de luz do mundo** (tochas, lampiões, fogueiras) têm:
  - chama;
  - halo suave;
  - luz pontual sem sombra, oscilando por ruído.
- Só as **4 mais próximas** (2 no Baixo, 6 no Alto) acendem luz de verdade; as outras mantêm chama e halo (`LightBudget`).
- **Bloom** só acima do limiar de emissão: pega a chama e o vidro do lampião, nunca superfícies iluminadas pelo sol.

## 5. Interface

- **Moldura de metal escuro:**
  - aro de ferro iluminado de cima à esquerda;
  - faixa de madeira e filete de latão;
  - rebites nos cantos;
  - **asas de corvo** no topo dos painéis grandes.
- Tudo **fosco**; nada da interface brilha.
- **Slots afundados** e **ícones desenhados** com contorno escuro e luz de cima à esquerda. A quantidade aparece em amarelo no canto.
- **Hit splats:** forma e cor juntas, nunca só cor:
  - dano: estrela vermelha;
  - bloqueio: escudo azul com 0;
  - cura: gota verde.

## 6. O que reprova uma peça nova

- Textura fotográfica, PBR pesado, normal map, reflexo em tempo real.
- Cor fora da paleta do lugar, saturação de "plástico", neon.
- Superfície lisa e perfeita demais (sem o tremido facetado).
- Item de jogador que brilha em repouso.
- Qualquer coisa que lembre um jogo existente (nomes, formas marcantes, ícones, interface).

## 7. Como recapturar

```
<godot_console> --path src/Client --resolution 1920x1080 --write-movie <pasta>/f.png --quit-after 300 -- --photo=X,Z,GIRO,INCLINAÇÃO,DISTÂNCIA --photo-hide-ui --graphics=medium
```

| Captura | `--photo` | Extra |
|---|---|---|
| Cidade | `130,112,20,24,20` | — |
| Floresta | `60,40,100,22,15` | — |
| Selvagem | `92,237,10,22,11` | — |
| Folha de UI | `124,118,0,40,20` | troque `--photo-hide-ui` por `--ui-sheet` |
| Personagem | `129,113,0,8,3.2` | o jogador salvo nesse tile |
| Folha de animação | `128,128,0,10,10` | acrescente `--anim-sheet` (giro `180` mostra a segunda fileira) |

Use 300 quadros: a atmosfera leva de 2 a 3 segundos para chegar no perfil do lugar.
