# Vídeo de referência — gameplay clássico (PvP, hub, mundo)

> **Uso interno.** Gravação do dono do projeto (2026-11-28, 2 min 44 s) de um servidor no estilo clássico, mostrando PvP na terra selvagem, a área central cheia de jogadores, o mapa-múndi e uma área de neve.
> Arquivo: `video/gameplay-classico-pvp-hub.mp4`; 12 quadros-chave em `video/frames/` (`f00` a `f11`). **Os dois ficam fora do git** (outro jogo; repositório público).
> Mesmas regras de `REFERENCES.md`: **base, não réplica**. Proibido usar como asset ou entrada de IA. Nada de nomes, itens, mapas ou textos desse jogo.

O dono pediu: *"quero que fique organizado com cada coisa assim"*. A lição central do vídeo é **organização e leitura**: cada coisa tem seu lugar fixo na tela e no mundo, e o jogador entende tudo de relance, mesmo com dezenas de personagens em cena.

---

## 1. Interface (HUD) — o que cada canto faz

| Lugar na tela | O que tem | Para o Ravenscape | Patch |
|---|---|---|---|
| **Canto superior esquerdo** | Texto da ação sob o mouse ("Walk here") e alvo atual | Já temos o texto de ação sob o mouse. Acrescentar uma **caixa do alvo** (nome, nível, vida) | 4 |
| **Canto superior direito** | **Minimapa circular** com **orbes** colados à esquerda (vida, oração, corrida, especial) e bússola | Minimapa circular + orbes de vida, energia e especial ao lado | 2.5 (moldura) / 4 (valores) |
| **Abaixo do minimapa** | Caixa compacta de alvo/nível | Caixa do alvo com cor pela diferença de Nível de Combate (`HABILIDADES.md` 4.3) | 4 |
| **Canto inferior direito** | **Painel compacto com abas em ícones** (inventário, equipamento, magias, orações...) que troca o conteúdo | Trocar as abas de texto por **abas com ícone**, painel mais compacto | 2.5 (skin) / 3 |
| **Aba de equipamento** | Slots em **forma de corpo** (cabeça, capa, colar, arma, corpo, escudo, pernas, mãos, pés, anel, munição) | Igual em ideia, com moldura nossa | 3 |
| **Canto inferior esquerdo** | **Chat com abas** (Todos, Jogo, Público, Privado, Clã, Comércio) e mensagens coloridas por tipo | Chat com abas: Geral, Jogo, Combate, Loot; **cor por tipo** de mensagem (sistema, raro, aviso) | 3 |
| **Mensagens de destaque** | Linhas em cor forte para drops raros e eventos | Cor própria para "item raro" e "nível alto" | 4 |

**Regra que fica:** o mundo ocupa o centro e a interface fica nas bordas, sempre no mesmo lugar. Nada abre no meio da tela sem o jogador pedir.

## 2. Leitura em cima dos personagens

| Elemento | O que se vê | Para o Ravenscape | Patch |
|---|---|---|---|
| **Barra de vida** curta sobre a cabeça | Só aparece em combate | Igual (já previsto na bíblia de arte) | 4 |
| **Hit splats** | Número sobre o personagem a cada golpe | Já previsto (dano vermelho, bloqueio azul, cura verde) | 4 |
| **Ícones sobre a cabeça** | Caveira (agressor no PvP) e ícone da proteção ativa | **Caveira do corvo** para quem atacou primeiro na terra selvagem (`REFERENCIA_COMBATE.md` B7); ícone da proteção ativa (Devoção, fase C) | 9 |
| **Texto falado sobre a cabeça** | Frases curtas em amarelo ("Taste vengeance!") | Balão de fala curto para NPCs, bots e efeitos especiais | 7 |
| **XP subindo sobre o personagem** | — | Pedido do dono, já registrado em `BUGS.md` | próximo patch com UI |

## 3. Personagens e equipamentos

- **Cada jogador é reconhecível pela silhueta e pela cor dominante do equipamento** (capas com padrão forte, armas grandes, elmos marcantes). Confirma o **cartão de identidade** da bíblia de arte.
- **Armas grandes e legíveis de longe:** lanças, espadões, cajados longos. A arma é a parte mais visível de quem luta.
- **Capas** funcionam como "bandeira" do jogador: muito espaço de cor, visível de trás, que é o ângulo da câmera.
- Para nós: tiers com **silhueta + material** diferentes; capa como peça de identidade forte (Patch 3/4); armas com escala levemente exagerada.

## 4. Área central (hub)

- **Muitos serviços colados uns nos outros:** bancas, fontes de restauração, baús, estandartes, mesas e NPCs de serviço num espaço pequeno.
- Cercas, estandartes coloridos, abóboras e lanternas dão **vida e decoração barata**.
- Para nós: a vila inicial segue a ideia do hub de `REFERENCIA_COMBATE.md` (B8): banco, poço de renovação, campo de treino e portais a poucos passos, com **layout por direção** fácil de decorar. Decoração barata (estandartes, barris, lanternas, cercas) no kit modular do Patch 3.

## 5. Terra selvagem (PvP)

- Terreno **escuro, oliva e marrom**, ondulado, com **ossos e esqueletos no chão**, estacas, entrada de caverna, rio cortando a área.
- **Céu preto/fechado**, pouca cor: risco comunicado pelo clima, não por aviso de texto.
- Para nós: o perfil `wild` em `data/world/atmosphere.json` já vai nessa direção. Faltam **ossos, estacas, entradas de caverna e árvores secas** como props (Patch 9), e relevo no terreno (pós-2.5).

## 6. Mundo e mapa-múndi

- O mapa-múndi mostra um **continente grande e contínuo** com regiões de identidade forte: litoral, rios, deserto, pântano, ilhas, vilas espalhadas.
- Para nós: confirma o pilar **"um mapa só, que cresce"**. Cada região nova entra com **identidade de cor no mapa** (verde da floresta, areia do deserto, cinza da terra selvagem) e um **mapa-múndi** completo para consulta (patch pós-1.0, junto com Exploração).

## 7. Áreas especiais (neve, portais)

- Área de **neve com gelo e água azul**, pilares e um **portal com brilho roxo**.
- Para nós: região fria como região futura. O **portal pode brilhar** porque é uma fonte do mundo (exceção diegética da Regra do Brilho). Patch 8 (dungeon) ou pós-1.0.

---

## O que **não** copiar

- A densidade exagerada de tudo ao mesmo tempo. Nosso MVP é offline e mais limpo.
- Ícones, molduras, layout exato e nomes do jogo gravado.
- Gráficos de baixíssima resolução: nosso alvo é 3D estilizado mais limpo (`ART_BIBLE.md`).

## Onde isso entra (resumo por patch)

| Patch | Itens deste vídeo |
|---|---|
| **2.5** (atual) | Moldura do minimapa circular com orbes; abas com ícone no painel; clima da terra selvagem |
| **3** | Equipamento em forma de corpo; chat com abas e cores por tipo; decoração do hub |
| **4** | Barra de vida e hit splats sobre a cabeça; caixa do alvo; valores dos orbes |
| **7** | Balões de fala curtos sobre NPCs e bots |
| **9** | Caveira do agressor; props da terra selvagem (ossos, estacas, cavernas) |
| **pós-1.0** | Mapa-múndi completo; região de neve; portais |
