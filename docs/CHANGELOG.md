# Changelog

Notas de cada patch, do mais recente para o mais antigo.

## Patch 2.5 — Look-dev da Região 1 (em andamento)

### Decisões do dono
- **Arte do look-dev procedural, feita em código** (ADR 0005). IA entra depois, só para peças de destaque.
- **O mundo único cresceu para a Região 1** (256×256).
- **Prédios em estilo medieval:** enxaimel com telhado de terracota, casas de pedra com ardósia e casas de palha.
- **Sem ciclo de dia e noite:** a luz muda pelo lugar (clara nas vilas e campos, sombria na floresta, escura na terra selvagem e em cavernas).
- **Energia de corrida clássica** (ADR 0006): correr gasta, andar e ficar parado recuperam, zerou volta a andar. Resolve o conflito 9 do plano.
- **Modelos 3D de referência** baixados pelo dono ficam fora do git, só como referência de estilo (`docs/art/references/MODELOS_REFERENCIA.md`).

### Etapa 1 — Mundo da Região 1
- Mapa com **tipos de chão** (grama, caminho, pedra, areia, terra, chão selvagem, madeira), **água**, **regiões** com perfil de atmosfera e **prédios** (para os telhados).
- `tools/gerar_mundo.py` gera a Região 1: vila medieval com 9 prédios em volta de uma praça, estradas para os quatro lados, floresta ao norte (pinheiros, freixos a nordeste e cedros a noroeste), pedreiras a leste, rio com margens de areia e duas pontes, e terra selvagem depois de uma linha de pedras com passagens.
- 811 objetos (698 árvores e 113 rochas), todos alcançáveis a partir do spawn (testado).
- Perfis de atmosfera em `data/world/atmosphere.json` (vila, campos, floresta, selvagem, caverna, ruínas), validados.
- Terreno desenhado como malha por chunk 64×64, com cores que se misturam nas bordas e leito do rio afundado; água translúcida.
- Busca de caminho com orçamento maior, para desvios longos no mapa grande.

### Etapa 2 — Atmosfera por região
- O sol, a luz ambiente, a névoa e o céu seguem o **perfil da região** em que o jogador está, com transição suave de 2 a 3 segundos. Não há ciclo de dia e noite.
- O **nome da região** aparece rapidamente ao entrar nela (Floresta do Norte, Vila Inicial, Pedreiras do Leste, Terra Selvagem).
- Piso de luminosidade por perfil: lugares escuros continuam jogáveis.
- Grading leve de contraste e saturação; terreno com normais corretas (o sol agora ilumina o chão).

### Minimapa e corrida (adiantado da etapa 4, a pedido do dono)
- **Minimapa redondo** no canto superior direito, centrado no jogador e **girando com a câmera**. Mostra chão, água, muros (claros), portas (vermelhas), árvores e rochas (pontinhos), as pessoas (pontos brancos) e a **bandeira** do destino.
- **Clique no minimapa** para andar até lá; **roda do mouse** sobre ele dá zoom.
- **Bússola:** a agulha aponta o norte; clicar nela vira a câmera para o norte.
- **Orbe de corrida:** mostra a energia em % (a cor do número vai de verde a vermelho) e acende dourado quando a corrida está ligada. Clique para ligar ou desligar.
- **Correr** anda 2 tiles por tick e gasta energia; andando ou parado ela volta (parado é mais rápido). Ao zerar, a corrida desliga sozinha e o chat avisa. Os números ficam em `data/world/run_energy.json`.
- O personagem correndo desliza pelos dois tiles do caminho, sem cortar quinas de muro.
- Save no schema v4 (energia e estado da corrida); saves antigos ganham backup e começam descansados.
- Painel lateral passou para o canto inferior direito (layout clássico) e cabe em telas de 648 px de altura.

### Etapa 3 — Vegetação e rochas
- **Árvores e rochas novas, low-poly facetadas:** pinheiro em quatro camadas, freixo de copa redonda com galho, cedro em andares achatados sobre tronco vermelho, toco com raiz, pedras com pedrinha ao lado e **veios de minério na superfície** (foscos, Regra do Brilho).
- Cada árvore e rocha tem **giro, tamanho e tom próprios** (fixos por tile), então nenhuma vizinha é igual.
- **Vento leve nas copas:** a base fica parada, o topo balança; cada árvore no seu ritmo, todas na mesma direção.
- **Desempenho:** árvores e rochas são desenhadas com MultiMesh, em pedaços de 32×32 tiles. Na floresta, draw calls caíram de 1338 para ~122 (36 do mundo 3D) e triângulos de 1,08M para ~183k (`docs/PERFORMANCE.md`).
- **Modo foto** para look-dev e capturas: `--photo=X,Z,GIRO,INCLINAÇÃO,DISTÂNCIA` e `--photo-hide-ui`.

### Etapa 3 — Casas medievais
- Os 9 prédios da vila deixaram de ser caixas cinza. Seguem as regras do kit modular de referência:
  - **Casa enxaimel:** base de pedra, reboco creme entre vigas escuras (postes, travessas e mãos-francesas), **andar de cima em balanço**, telhado de terracota a 45° em fileiras de telha, chaminé de tijolo.
  - **Casa de pedra:** paredes em fiadas de pedra com cantoneiras mais claras, telhado de ardósia a 50°.
  - **Casa de palha:** paredes enxaimel baixas e telhado de quatro águas em **camadas de palha** com beiral fundo.
  - Janelas com moldura verde, cruz e peitoril; venezianas nas casas de madeira. Batente e verga nas portas. Oitões preenchidos (com vigas nas casas de madeira).
- **O telhado e o andar de cima somem quando o jogador entra** na casa (clássico), e voltam ao sair.
- Clicar num telhado escolhe o tile embaixo dele (anda para dentro da casa); a porta continua clicável.
- As paredes continuam saindo da grade de colisão: o desenho nunca discorda do que a simulação permite.
- Cada casa custa 2 draw calls. Vila: ~168 draw calls e ~244k triângulos, a 218 FPS (`docs/PERFORMANCE.md`).

### Etapa 3 — Chão em duas camadas
- **O chão deixou de parecer borrado.** Antes, cada canto misturava a cor dos 4 tiles em volta, e a estrada "escorria" na grama. Agora são duas camadas:
  - **Chão natural** (grama, areia, terra, chão da terra selvagem) continua se misturando suave entre os tiles.
  - **Chão feito pelo homem** (trilha, calçamento, assoalho) fica por cima com **borda nítida**. Em volta dele a grama fica levemente gasta, puxando para terra.
- **Curvas e diagonais arredondadas sozinhas:** onde a borda vira, o tile é cortado na diagonal (canto de fora cortado, canto de dentro preenchido). Uma escada de tiles vira uma estrada diagonal lisa. Ninguém precisa desenhar esses formatos no mapa: saem dos vizinhos (`GroundLayout`, com testes).
- **Detalhe pintado sem textura de imagem** (shader procedural): manchas e tufos na grama, pedrinhas na trilha, **calçamento de pedras com rejunte** e tábuas com emendas no assoalho. O calçamento escurece um pouco na beirada, como meio-fio gasto.
- Onde dois chãos feitos se encontram (trilha e ponte, estrada e praça), a junção fica reta. O arredondamento só acontece contra chão natural.
- **Desempenho:** mesmo número de draw calls (vila: 168).

### Etapa 3 — Água com espuma
- **A água sabe a distância até a margem** (`WaterDepthMap`, com testes): é clara e rasa junto à margem e escurece no meio do rio.
- **Espuma na beira:** uma faixa branca ondulada que "respira" (avança e recua devagar), com bolhas e uma segunda linha mais fina por fora.
- **Ondulação** lenta que se desloca na superfície, e um leve sobe-e-desce da água.
- Toda a água é uma malha só (1 draw call), sem textura de imagem.

### Etapa 3 — Corpo base do personagem
- **A cápsula virou gente:** um corpo low-poly facetado, nosso, em escala real (1,8 m), com cabeça levemente maior e ombros marcados para ler bem com a câmera alta.
- **Estrutura clássica de 7 partes:** cabeça e cabelo, barba, tronco, braços, mãos, pernas e pés. Mais **5 cores trocáveis**: cabelo, túnica, calça, botas e pele (`CharacterAppearance`, com testes). Estilos: cabelo curto, longo ou careca; sem barba, barba cheia ou bigode.
- Túnica com barra, cinto de couro com fivela de latão (fosca, Regra do Brilho), gola, rosto com olhos, sobrancelhas, nariz e orelhas.
- **Animação em código:** ao andar, pernas e braços balançam em oposição e o corpo sobe e desce. O passo acompanha a distância percorrida, então o pé não desliza. Correndo, o passo é mais largo e o corpo inclina para a frente. Parado, ele respira de leve.
- **A ferramenta vai na mão direita** e o braço inteiro faz o golpe: sobe devagar por cima da cabeça e desce rápido.
- Cada bot tem um visual próprio e estável (o mesmo bot sempre tem a mesma aparência). Escolher e salvar a aparência fica para o Patch 4, junto com o equipamento.
- 5 draw calls por personagem (corpo, 2 braços, 2 pernas); as malhas são compartilhadas entre quem tem a mesma aparência.
- O modo foto aceita câmera bem perto (1,2 m), para retratos do personagem.

### Etapa 3 — Luzes, grama, ponte e ruínas
- **Calçamento mais suave** (pedido do dono): rejunte mais claro e menos variação entre as pedras. De longe, todo detalhe fino do chão se desfaz em manchas suaves, sem tremer nem "agitar".
- **Lampiões e tochas:**
  - 8 lampiões na praça e nas entradas da vila, uma tocha ao lado de cada porta e tochas nas ruínas da terra selvagem.
  - Ficam no mapa como **decorações** em tiles de parede (`decorations` em `mundo.json`, com testes). Mudam só o desenho, nunca a colisão.
- **Fogo com chama, halo e luz que oscila.** Só as fontes mais próximas da câmera acendem luz de verdade (2, 4 ou 6, conforme o preset), dentro do orçamento de 4–6 luzes. As outras mantêm chama e halo. A fogueira ganhou anel de pedras e entra no mesmo orçamento.
- **Ponte de verdade:** guarda-corpo com postes, corrimão e travessa, viga na borda e estacas descendo no rio. Sai sozinha do mapa: assoalho de madeira com água do lado ganha corrimão (`BridgeEdges`, com testes).
- **Muros de pedra seca:** ruínas, a linha de pedras da terra selvagem e a borda do mundo deixaram de ser caixas cinza. São blocos de pedra empilhados, tortos e com o topo quebrado. A borda do mundo fica inteira; parede com tocha também.
- **Grama com vento:** tufos em MultiMesh no chão natural, da cor do chão embaixo, balançando na mesma brisa das árvores. Somem aos poucos com a distância, sem "pular". Grama seca e mais rala na terra selvagem; nenhuma em trilha, calçamento ou areia.
- **Floresta do Norte mais densa e sombria:**
  - Chão novo de **musgo e agulhas** (mais escuro que a grama), com borda irregular que se mistura com os campos.
  - O dobro de pinheiros no miolo da floresta.
  - Névoa verde-escura no lugar da névoa clara.
  - O resto do mapa não mudou.

### Etapa 4 — UI skin v1
- **Moldura própria desenhada em código:**
  - aro de ferro iluminado de cima à esquerda;
  - faixa de madeira e filete de latão fosco;
  - rebites nos cantos;
  - **asas de corvo** no topo dos painéis grandes.
- Vale para o painel lateral, o chat, as dicas (tooltips) e as janelas.
- **Abas, botões e slots** no mesmo estilo: aba ativa em madeira com filete de latão, slots afundados.
- **Ícones-base desenhados:**
  - tora com anéis no corte;
  - minério com pedaços da cor do metal;
  - machadinha, picareta e pederneira.
- Os ícones têm contorno escuro e luz de cima à esquerda; a quantidade aparece em amarelo no canto. O nome e o "Examinar" aparecem ao passar o mouse.
- **Hit splats prontos para o combate (Patch 4)**, com forma e cor juntas e reaproveitados de um pool:
  - dano: estrela vermelha;
  - bloqueio: escudo azul com 0;
  - cura: gota verde.
- Folha de UI para revisão: `-- --ui-sheet`.

### Etapa 5 — Presets, capturas e Style Lock Sheet
- **Presets de gráficos Baixo, Médio e Alto.** **F4** troca, o chat avisa e a escolha fica salva. Para uma partida só: `-- --graphics=low|medium|high`.
- **O que cada preset muda:**
  - sombras (cascatas e alcance);
  - densidade e distância da grama;
  - SSAO (desligado no Baixo);
  - bloom só em chama e vidro de lampião (desligado no Baixo);
  - MSAA;
  - escala 3D (80% no Baixo);
  - distância de desenho;
  - quantas tochas acendem luz real.
- **Desempenho medido nos 3 presets** em vila, floresta e terra selvagem (`docs/PERFORMANCE.md`). No Médio, a GTX 1650 em 1080p fica entre 150 e 163 FPS, com 50 a 119 draw calls. Tudo dentro do orçamento.
- **Capturas de herói** (cidade, floresta, selvagem), retrato do personagem e folha de UI em `docs/art/style-lock/`.
- **Style Lock Sheet** em `docs/art/STYLE_LOCK.md`, com a paleta exata, a linguagem de forma e as regras de luz e de interface. O **Prompt Base** foi refinado (`ART_PIPELINE.md`). **Aguardando aprovação do dono** (portão de qualidade).
- As ações do jogador (cliques no mundo, no minimapa e no inventário) saíram do `Main` para `PlayerActions`.

### Corrigido (revisão do Patch 2.5)
- Recusar a corrida por falta de energia não apaga mais a bandeira de destino (o personagem continua andando até ela).
- O ruído visual por tile (`TileNoise`, com testes) nunca chega a 1,0. Antes, um muro num tile "azarado" travaria o carregamento do mundo.
- O validador de dados confere `run_energy.json` mesmo quando outro arquivo tem erro.
- **Prédios sobrepostos no mapa agora são recusados** na carga (dois telhados disputariam o mesmo tile). Ganharam testes as regiões e os prédios do mapa, e também estilo e atmosfera desconhecidos no validador.
- Um nó do orçamento de luzes vazava ao fechar o jogo.
- Trocar de mapa no futuro mantém o preset de gráficos. A atmosfera para de se atualizar a cada quadro depois que a transição termina.
- A ajuda na tela cita o F4 (gráficos).

### Boneco v2 — esqueleto e animação (pedido do dono, 2026-12-01)
- **Esqueleto de verdade:**
  - 13 ossos: quadril, tronco, cabeça, braço e antebraço, coxa, canela e pé.
  - Uma malha só por personagem (1 draw call em vez de 5).
  - Cotovelos e joelhos dobram, com articulações arredondadas para não abrir fresta.
- **Corpo refeito:**
  - peito mais largo que a cintura;
  - mãos maiores com polegar;
  - bota com bico, sola e dobra no cano;
  - queixo marcado, e a cabeça um pouco maior.
- **Duas camadas de animação:**
  - O movimento (parado, andar, correr, de lado, de costas, virar no lugar) e a ação (cortar, minerar, acender fogo) tocam juntos.
  - A ação comanda braços e tronco, e as pernas seguem o movimento.
  - Toda troca de animação é suavizada.
- **Pés plantados (cinemática inversa):**
  - O pé de apoio fica parado no chão enquanto o corpo passa por cima: não escorrega mais.
  - O calcanhar toca primeiro, o pé sai pela ponta, e o quadril sobe e desce na medida certa.
  - A corrida tem fase no ar.
  - Andar de lado é passo-junta: as pernas nunca se cruzam.
  - Em diagonal, os pés também ficam plantados.
- **Andar contínuo:**
  - O boneco percorre os tiles na ordem, sem cortar quina, e nunca para entre dois ticks. Antes parava um instante e parecia deslizar ou flutuar.
  - Se fica para trás, acelera para alcançar o servidor.
  - O corpo vira com velocidade limitada.
- **Ações:**
  - Cortar é um golpe na horizontal, com o tronco girando.
  - Minerar é um golpe por cima da cabeça, com o corpo descendo junto.
  - Acender fogo é ajoelhado, batendo a pederneira.
  - A ferramenta aparece na mão só durante a ação.
  - O som sai no instante do impacto.
  - Pedir a mesma ação de novo não reinicia o golpe.
- **Lógica sem Godot e com testes**, em `src/Shared/Animation/` (o cliente só desenha a pose). Os testes garantem que:
  - o pé plantado não escorrega;
  - a sola toca o chão;
  - os pés nunca se cruzam;
  - joelhos e cotovelos nunca dobram ao contrário;
  - há um impacto por golpe;
  - o boneco não para entre ticks.
- **Folha de animação** para conferir cada movimento de perto: `-- --photo=X,Z,0,10,10 --anim-sheet`.
- **Estudo completo do xrsps** (código e 589 commits), só técnica e categorias, em [REFERENCIA_ANIMACAO.md](REFERENCIA_ANIMACAO.md).
- **Desempenho:** vila no Médio a 157 FPS e 110 draw calls (antes, 151 e 119).
- **Depois da revisão:**
  - Nas quinas, o quadril vira primeiro e o tronco acompanha, sem tropeçar num passo de lado.
  - Na meia-volta, os pés também não se cruzam.
  - A corrida vem do servidor: um engasgo de quadro não faz mais o boneco "disparar a correr".
  - Virar para a árvore não congela mais o golpe.
  - A mesma ação voltando depois de um tick parado continua o golpe em vez de recomeçar.
  - Materiais e pele são compartilhados entre os bonecos.
  - Decisão registrada em `docs/decisoes/0007-animacao-em-shared.md`.

### Decisão do dono: personagem
- O personagem ganha um **corpo base procedural nosso ainda no Patch 2.5**, para as capturas de herói não mostrarem uma cápsula. Estrutura clássica: 7 partes (cabelo, barba, tronco, braços, mãos, pernas, pés), 5 cores trocáveis (cabelo, tronco, pernas, pés, pele), animações de parado e andar. Equipamento e animações de combate continuam no Patch 4.
- O projeto aberto xrsps (emulador de Old School RuneScape) foi estudado só pela técnica. Os modelos, o mapa e as fontes dele são da Jagex e **não** são usados nem consultados como base.

## Patch 2 — Habilidades e coleta (concluído em 2026-11-28)

### Decisões do dono
- **Coleta é point-and-click puro:** um clique e o personagem trabalha sozinho **até aquele recurso acabar**; então para e espera o próximo clique. Vale para todas as habilidades (a fogueira acende uma por clique). Botões e poderes ficam só no combate. Proposta 0001 (Técnicas de Ofício) recusada.
- **Um mapa só, vivo:** o antigo campo de testes virou **o mundo** (`data/world/mundo.json`), que cresce região por região. Ganhou **floresta ao norte** e **mineração a leste**.
- Catálogo de conteúdo aprovado (`docs/catalogo/patch-2.md`). Ritmo de XP aprovado: ~200 h até o 99.
- **Personagens podem passar uns pelos outros** (modelo clássico): jogador e bots não se bloqueiam.

### Adicionado
- **Curva de XP única** (`data/skills/xp_curve.json`): ~60 mil XP no nível 50 e ~10 milhões no 99.
- **11 habilidades** da Fase A em dados. Painel com nível, XP ao passar o mouse, **Nível total** e **Nível de combate**.
- **Inventário de 28 slots** (toda operação é tudo ou nada: sem perder nem duplicar item) e **bolsa de ferramentas** fora do inventário.
- **Lenharia:** Pinheiro (1), Freixo (15), Cedro-rubro (30). **Mineração:** Cobre e Estanho (1), Ferro (12). Árvores viram toco e renascem; rochas esgotam a cada minério e renascem.
- **Fogueira (Sobrevivência):** clicar numa tora acende uma fogueira; o personagem dá um passo ao lado (evitando vãos de porta). A fogueira bloqueia o tile, ilumina em volta e apaga depois de um tempo. O ritmo vem da Pederneira.
- **Largar item:** Ctrl+clique no inventário.
- **Bolsa de ferramentas visível:** fileira de slots abaixo do inventário; a ferramenta na mão tem o formato certo (machadinha ou picareta).
- **Examinar:** Shift+clique no mundo ou no inventário. O texto da ação aparece sob o mouse ("Cortar Pinheiro").
- **Feedback:** chat com as mensagens do jogo, XP subindo na tela, aviso grande de nível, animação de trabalho e sons provisórios (gerados em código, sem licença).
- **Dados validados de ponta a ponta:** `GameContent` confere toda referência (tipo de objeto, item produzido, ferramenta, texto). Validador e jogo usam o mesmo código.
- **Save versão 3:** habilidades, inventário e ferramentas na mesma transação; backup antes de migrar.
- **Fechar com save falhando:** o jogo salva antes de fechar e, se falhar, pergunta se quer fechar mesmo assim; "Cancelar" volta ao jogo sem perder nada.
- 230 testes automáticos.

### Corrigido
- A/D e setas da câmera giravam para o lado oposto.
- **(revisão, P1)** Um id de item, habilidade ou ferramenta renomeado em `data/` fazia o próximo autosave apagar aquilo do save. Agora o jogo recusa carregar e não toca no arquivo (mesma regra do save corrompido). Linhas impossíveis (ferramenta no inventário, quantidade inválida) também são recusadas.
- Textos de interface (abas, bolsa, dicas de XP, nível total, aviso de nível) saíram do código e foram para `data/`.
- O texto da ação sob o mouse ficava velho em cima do painel e quando a árvore virava toco.
- O XP mostrado é o que realmente entrou (no teto de XP, pode ser menor).

## Patch 1 — Mundo e movimento (concluído em 2026-11-28)

### Adicionado
- **Mapa de teste** `data/world/campo_de_testes.json` (64×64): duas casas, um muro com duas portas dividindo o mapa, um campo de pilares e duas paredes que se tocam só na quina. Gerado por `tools/gerar_mapa_teste.py`.
- **Shared:**
  - Grade de tiles (`CollisionMap`), carregador de mapa com validação e mensagens claras (`WorldMapLoader`).
  - A\* próprio em 8 direções, sem cortar quina, que leva ao tile alcançável mais próximo quando o destino é parede.
- **Simulação:**
  - Clique para andar validado no servidor: distância máxima, dentro do mapa, caminho calculado pela simulação. Anda 1 tile por tick, e cada passo é reconferido.
  - Portas: o jogador anda até o lado da porta e abre ou fecha. Não fecha com alguém na passagem.
  - 3 bots (Bruna, Tomé e Iara) passeiam perto de onde nasceram, com o mesmo A\* e a mesma colisão do jogador.
  - Save versão 2 guarda a posição do jogador. **Antes de migrar um save antigo, é feito um backup** (`ravenscape.db.v1.bak`).
- **Cliente:**
  - Mundo 3D desenhado a partir da mesma grade da colisão (ADR 0004).
  - Câmera orbital: setas, A/D ou botão do meio giram; a roda dá zoom; a inclinação é limitada.
  - Clique no chão para andar, com marcador de destino. Clique em porta para abrir ou fechar.
  - Movimento suavizado entre ticks, nomes sobre a cabeça e mensagens de recusa ("Longe demais.", "Não dá para chegar lá.").
- **Ferramentas:** validador de dados (`tools/DataValidator`, atalho `tools/validar-dados.cmd`).
- **Direção de arte:** bíblia de arte, pipeline de arte com IA e roadmap de arte em `docs/art/`. O roadmap ganhou o **Patch 2.5 (Look-dev)** e uma linha "Entrega de arte" em cada patch. As imagens de referência ficam só na máquina, fora do git.
- **Catálogo de habilidades** (`docs/HABILIDADES.md`), fonte de verdade das habilidades: **Ataque removido**, "Corte de árvores" virou **Lenharia** e entrou **Sobrevivência** (fogueira no Patch 2).
- **Overlay de desempenho (F3)** e modo de relatório (`-- --perf-report=N`). Baseline registrado em `docs/PERFORMANCE.md`: 357 FPS, 49 draw calls e 184k triângulos numa GTX 1650 a 1080p.
- **Greybox em escala real:** personagem com 1,8 m, portas com 2,1 m e paredes com 2,5 m. Sombra em 2 cascatas com alcance de 70 m.
- **Referência de combate** (`docs/REFERENCIA_COMBATE.md`): estudo + proposta para combate, morte, PvP, hub, coleta e minérios. Conflitos com o catálogo de habilidades registrados no plano (seção 17).
- **Nível de Combate** em `src/Shared/Combat/` (fórmula do `HABILIDADES.md`, coeficientes em `data/combat/combat_rules.json`), com os 6 exemplos do catálogo como testes. Validado também pelo `validar-dados`.
- Os resultados dos testes agora vão para `tests/TestResults/`, sem criar pasta na raiz.
- **Câmera:** W/S dão zoom, e segurar o botão direito e arrastar gira a câmera em qualquer direção, sempre centrada no jogador. A inclinação vai de quase rente ao chão (10°) até quase vista de cima (85°).
- 146 testes automáticos.

### Corrigido (revisão do Patch 1)
- Clicar logo depois de uma porta aberta fechava a porta em vez de passar por ela.
- Valores enormes em `wanderRadius` ou `maxIdleTicks` nos dados derrubavam a simulação. Agora o validador recusa.
- Salvar parado no vão de uma porta mandava o jogador para o spawn. Agora ele volta ao lado da porta.
- Depois de um engasgo, personagens deslizavam em linha reta cortando paredes na tela.
- O marcador de destino às vezes sumia logo depois do clique.
- Num flood de cliques, os mais novos eram descartados. Agora vale sempre o último, e só ele calcula caminho.
- Coordenadas extremas (`int.MinValue`) não estouram mais o cálculo de distância do A\*.

## Patch 0 — Fundação (concluído em 2026-11-28)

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
- 61 testes automáticos (regras, relógio, pipeline, simulação, host, save, integração ponta a ponta).
- Atalhos de clique duplo em `tools/`: `testar.cmd`, `jogar.cmd`, `abrir-editor.cmd`.

### Segurança dos dados
- Save ilegível ou de versão mais nova **não** é sobrescrito: o jogo recusa iniciar e mostra o erro.
- Falha ao salvar sempre gera log de erro e aviso na tela.
- Se a simulação travar com erro inesperado, ela para **sem salvar**, para um estado quebrado nunca sobrescrever o último save bom.

### Corrigido (revisão do Patch 0)
- **Duas janelas do jogo abertas no mesmo save** podiam uma apagar o progresso da outra. Agora a segunda é recusada com aviso (trava de sessão `ravenscape.db.lock`).
- Corrida entre iniciar e parar a simulação em threads diferentes podia pular o save final.
- Comandos enviados enquanto a simulação estava parando eram perdidos sem log; agora geram aviso.
- Erro inesperado ao iniciar (ex.: DLL do SQLite ausente) deixava a tela travada em "Iniciando simulação..."; agora mostra o erro.
- A pasta do save dependia do nome do projeto na Godot; agora é fixa em `%APPDATA%\Ravenscape\`.
- Teste novo garante que uma falha inesperada da simulação **não** salva por cima do último save bom.

### Alterado
- .NET 8 → .NET 10 LTS (ver `docs/decisoes/0001-dotnet-10.md`).
