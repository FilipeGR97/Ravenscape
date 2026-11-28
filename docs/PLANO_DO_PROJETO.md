# PLANO DO PROJETO — MMORPG 3D medieval (estilo clássico, identidade própria)

> Nome do jogo: **Ravenscape** (ver seção 2). Documento para ser colocado na raiz do repositório e lido pelo Claude Code.
> A especificação longa original (85 itens) fica salva como `docs/spec-completo.md`. Este plano diz **o que fazer primeiro e em que ordem**. A spec completa é a referência de longo prazo.

---

## 0. NOTA DE DESIGN — Evoluir sem repetir o erro do EoC

**Contexto.** No fim de 2012, o RuneScape trocou o combate clássico pelo *Evolution of Combat* (EoC), junto com mudanças de interface e do cliente. Parte da comunidade rejeitou, houve petições e protestos, muitos jogadores saíram, e o jogo antigo voltou como Old School RuneScape em 2013. O erro não foi mudar: foi **trocar o coração do jogo de uma vez, ignorando o feedback, sem opção de voltar**.

**Objetivo do Ravenscape.** Manter a **essência** do combate e da progressão clássicos e **melhorar por cima**, nunca por substituição.

### Instrução para o Claude (e para qualquer agente que trabalhe neste projeto)
O Claude **deve trazer ideias novas e melhorias**, não apenas executar o que está escrito. Mas toda inovação segue estas regras:

1. **Respeitar a arquitetura e os pilares** deste plano. Se uma ideia exige quebrar um pilar, ela não entra.
2. **Aditiva, não substitutiva.** A inovação se soma ao núcleo (clique, ticks, habilidades sem classe, progressão lenta). Nunca troca o núcleo.
3. **Proposta antes de código.** Ideia nova vira um arquivo curto em `docs/propostas/` com: problema que resolve, descrição, como respeita os pilares, riscos, como medir se funcionou e como desligar. **O dono do projeto aprova antes de implementar.**
4. **Atrás de uma chave (feature flag).** Toda mudança de sistema central pode ser ligada e desligada por configuração, para testar e voltar atrás sem drama.
5. **Testar com jogadores antes de oficializar.** Mudança de gameplay passa por teste fechado e feedback. Dados e opinião de quem joga pesam mais que a nossa convicção.
6. **Nunca mudar o núcleo de uma vez.** Alterações grandes entram em etapas pequenas, com período de teste e opção de manter o comportamento anterior até estabilizar.
7. **Ouvir a comunidade.** Feedback recorrente vira item de backlog com prioridade, não é ignorado.

### Meta de retenção: jogar por horas sem enjoar
O jogo precisa segurar o jogador por muito tempo **por boas razões**, não por grind vazio:

- **Variedade dentro da sessão:** sempre existir uma alternativa a poucos minutos (trocar de habilidade, fazer uma quest, explorar, lutar).
- **Metas em três escalas:** curta (próximo nível, próximo item), média (equipamento, nível 50, quest) e longa (nível 99, itens raros, domínio de um boss).
- **Dificuldade de progressão real:** subir de nível exige esforço, e cada nível alto tem peso. O ritmo é lento, mas **sempre com sensação de avanço** (barra de XP clara, feedback a cada ação, desbloqueios frequentes).
- **Desafio que exige habilidade do jogador**, não só tempo: bosses com mecânicas, quests com puzzles, PvP com risco, otimização de rotas e de produção.
- **Recompensa por maestria:** perks e utilidades ao dominar uma habilidade (por exemplo, atalhos, ferramentas especiais, receitas), não apenas números maiores.
- **Surpresa e descoberta:** áreas secretas, itens raros, eventos ocasionais, detalhes escondidos no mapa.
- **Sem grind artificial.** Toda repetição precisa ter recompensa, variedade e objetivo intermediário.

### Como o Claude deve propor inovações (exemplos de direção, não são ordens)
- Pequenos sistemas que dão profundidade ao combate sem virar action RPG (leitura de padrões, preparação, posicionamento).
- Sinergias entre habilidades (por exemplo, cozinha melhorar a regeneração em dungeons, forja melhorar a durabilidade).
- Conteúdo que escale com a dedicação (desafios opcionais de alta dificuldade para quem já dominou o básico).
- Qualidade de vida que **respeite** o valor da progressão (interface melhor, busca no banco, rotas de viagem desbloqueáveis por habilidade).

> Regra de bolso: **se a ideia faria o jogador antigo dizer "isso ainda é o meu jogo, só que melhor", ela serve. Se faria dizer "mudaram tudo", ela precisa ser repensada.**

---

## 1. Visão em uma frase

Um MMORPG 3D medieval, mundo aberto único e contínuo, **sem classes** (o personagem é definido pelas habilidades que treina), combate em ticks com camada dinâmica, economia dos jogadores, PvP em zona selvagem. Gráfico estilizado e bonito, que roda bem em PC modesto. Feito por uma pessoa, em patches pequenos e testados.

### Regras de ouro
1. **Poucos bugs vale mais que muitas features.** Bug aberto de prioridade alta bloqueia feature nova.
2. **Código limpo e modular.** Nada de script gigante. Pastas por responsabilidade.
3. **Servidor autoritativo.** O cliente só mostra e pede. O servidor decide.
4. **Orientado a dados.** Itens, monstros, NPCs, quests e habilidades vivem em arquivos de dados, não no código.
5. **Pequeno em escala, completo em sistemas.** Um pedaço pequeno do mundo, mas com a cadeia inteira funcionando.
6. **Identidade própria.** Nenhum nome, mapa, item, música, arte ou lore do RuneScape. A inspiração é a filosofia, não o conteúdo.
7. **Offline primeiro, online muito depois.** O jogo começa **single-player**: só o dono do projeto joga, com NPCs e **bots** (jogadores simulados). Ainda nem existe alpha. **Não implementar rede, login, contas nem servidor dedicado** até a fase online. Mesmo assim, **manter a separação de arquitetura**: o cliente conversa com a simulação do jogo por uma interface (por exemplo, `IGameConnection`), com implementação **local** agora e **de rede** no futuro. A simulação nunca depende da Godot. Assim o online entra depois sem reescrever o jogo.
   - **Banco de dados:** não precisa de servidor de banco. Basta um arquivo local de save (SQLite), com transações para evitar corrupção e duplicação.
   - **Bots:** servem para testar economia, trade, PvP e a sensação de mundo habitado, e também podem treinar habilidades e negociar para o mundo não parecer vazio.

---

## 2. Nome do jogo (terminando em "scape")

Sugestões originais (verificar disponibilidade de domínio, marca e redes antes de decidir):

| Nome | Tom |
|---|---|
| Aldenscape | clássico, nórdico-medieval |
| Ravenscape | sombrio, corvos, floresta |
| Eldrascape | fantasia antiga |
| Emberscape | fogo, forja, aventura |
| Valdscape | curto, forte |
| Thornscape | natureza hostil, espinhos |
| Ironscape | forja, guerra, mineração |
| Oakenscape | floresta, vida simples |
| Kindrascape | comunidade, clãs |

**Decisão: Ravenscape** (escolhido pelo dono do projeto). Pendente: verificar disponibilidade de domínio, marca e redes sociais antes de divulgar. No código, o nome fica concentrado em **uma única constante/arquivo** para facilitar troca, caso a verificação aponte conflito.

### Tom do mundo (decidido)

O tom **muda conforme o lugar**, em vez de ser sombrio o jogo inteiro:

| Tipo de área | Tom | Como aparece |
|---|---|---|
| Cidades, vilas, estradas, áreas de coleta | Vivo e acolhedor, aventura clássica | Cores quentes, luz clara, música calma, NPCs conversando, animais, fumaça de chaminé |
| Florestas e regiões intermediárias | Misterioso, com tensão leve | Neblina, luz filtrada, sons de corvos e vento, caminhos mais estreitos |
| **Terra selvagem (PvP)** | Sombrio e perigoso | Céu fechado, cores dessaturadas, música tensa, ossos, ruínas, corvos, sensação de risco |
| **Cavernas, dungeons e covis de boss** | Muito sombrio | Pouca luz (tochas, magia), eco, gotejar, música pesada, ambientes opressivos |

Isso reforça o contraste: voltar para a cidade dá sensação de alívio, e entrar na terra selvagem ou numa dungeon dá sensação de risco. O corvo (raven) é o símbolo recorrente do mundo: aparece na lore, em heráldica, em NPCs e como detalhe de ambiente, mais frequente nas áreas sombrias.

---

## 3. Decisões técnicas (já tomadas)

| Área | Escolha | Motivo |
|---|---|---|
| Engine do cliente | **Godot 4** (renderer Forward+, com preset de qualidade baixa) | Grátis, leve, ótimo para low-poly estilizado, arquivos em texto (bom para o Claude Code editar) |
| Linguagem | **C# (.NET 10 LTS) em tudo** (ver `docs/decisoes/0001-dotnet-10.md`) | Uma linguagem só para cliente, servidor e regras. Permite testes automáticos fora da engine |
| Servidor | **Autoritativo, .NET.** No início roda **embutido no próprio jogo** (modo offline). Vira processo separado só na fase online | Mantém a separação de responsabilidades sem exigir rede agora |
| Código compartilhado | Biblioteca `Shared` (protocolo, fórmulas de combate, tabela de XP, modelos de dados) | Fonte única da verdade e fácil de testar |
| Rede | **Adiada** para a fase online (depois do Patch 10). Candidatas: LiteNetLib ou WebSocket | Hoje o cliente fala com a simulação por uma interface local |
| Salvamento | **SQLite** (um arquivo local de save) | Sem instalação, com transações. PostgreSQL só se/quando houver fase online |
| Dados do jogo | **JSON** em `data/` lidos por cliente e servidor | Expandir sem reescrever código |
| Pathfinding | **A\* em grade de tiles**, escrito por nós, igual no servidor e no cliente | Determinístico. NavMesh da Godot **não** serve para validar no servidor |
| Plataforma | **PC primeiro** (Windows). Navegador fica para depois, se der | Simplifica tudo no começo |

> Observação: a spec original sugeria GDScript. Trocamos por C# para compartilhar as regras com o servidor e poder testar sem abrir a engine. Isso reduz bugs.

---

## 4. Estrutura de pastas

```
nome-do-jogo/
├── CLAUDE.md                  # regras para o Claude Code (seção 12)
├── README.md
├── docs/
│   ├── spec-completo.md       # spec longa original
│   ├── PLANO_DO_PROJETO.md    # este arquivo
│   ├── CHANGELOG.md           # patch notes
│   ├── BUGS.md                # lista de bugs com prioridade
│   ├── decisoes/              # ADRs: uma decisão técnica por arquivo
│   └── propostas/             # ideias novas (inovações) aguardando aprovação
├── data/                      # dados do jogo (JSON)
│   ├── items/
│   ├── monsters/
│   ├── npcs/
│   ├── skills/
│   ├── quests/
│   ├── loot_tables/
│   └── world/                 # manifestos de regiões, spawns, objetos
├── src/
│   ├── Shared/                # protocolo, regras, fórmulas, modelos
│   ├── Server/
│   │   ├── Core/              # loop de ticks, sessões, rede
│   │   ├── World/             # mapa, tiles, chunks, pathfinding
│   │   ├── Players/
│   │   ├── Skills/
│   │   ├── Inventory/
│   │   ├── Combat/
│   │   ├── Npcs/
│   │   ├── Quests/
│   │   ├── Economy/           # trade, lojas, banco, logs
│   │   └── Persistence/       # banco, migrations, save
│   └── Client/                # projeto Godot
│       ├── scenes/
│       ├── scripts/           # Networking, Camera, UI, Audio, Rendering
│       ├── assets/            # modelos, texturas, sons, música
│       └── ui/
├── tests/
│   ├── Shared.Tests/
│   ├── Server.Tests/
│   └── Integration.Tests/
└── tools/                     # scripts: validar dados, gerar mapa, build
```

Regras: um sistema por pasta; nenhum arquivo passa de ~300 linhas sem motivo; um módulo não conhece o interior do outro, só sua interface.

---

## 5. Mundo e mapa

- **Um único mundo contínuo.** Sem telas de loading entre regiões.
- Coordenadas **globais em tiles** (1 tile ≈ 1 metro de lógica). O mundo é dividido em **chunks de 64x64 tiles**.
- Cada chunk tem: altura/terreno, mapa de **colisão** (andável/bloqueado/porta/escada), objetos, spawns.
- O mapa de colisão é **gerado a partir do mundo** por uma ferramenta em `tools/` e usado pelo servidor. Cliente e servidor leem o mesmo arquivo.
- **Região 1 (primeira versão): cerca de 256x256 tiles (4x4 chunks).** O formato já nasce preparado para crescer: novas regiões entram como novos chunks e um manifesto, sem mexer nas antigas.
- Layout da Região 1:
  - Centro: cidade inicial (banco, loja, taverna, ferreiro, 4–6 NPCs).
  - Norte: floresta (corte de árvores).
  - Leste: área de mineração.
  - Sul: rio e pesca.
  - Oeste: monstros de nível baixo.
  - Mais distante: entrada de uma pequena dungeon.
  - Uma **zona selvagem de PvP** pequena, bem marcada, chega só na Fase 9.
- Terreno: usar um plugin de terreno para Godot (ex.: Terrain3D) ou malha por heightmap. Decidir na Fase 1.

---

## 6. Câmera e movimento

- Câmera orbital em terceira pessoa, elevada, em volta do personagem.
- **Girar** com as teclas (setas e/ou A/D) e com botão do meio do mouse. **Zoom** com a roda. Inclinação limitada para nunca parecer ação moderna.
- **Movimento principal: clicar no chão** e o servidor valida o caminho (A\* em tiles). **WASD** opcional como alternativa.
- Correr/andar com gasto de energia, no modelo clássico (orbe ao lado do minimapa). Ver `decisoes/0006-energia-de-corrida-classica.md`.
- Cliente faz **interpolação** do movimento entre ticks para parecer suave.

---

## 7. Loop do servidor (tick)

- **Tick de 600 ms** (como o RuneScape clássico). Tudo que é lógica acontece por tick: movimento, ataques, coleta, regeneração, respawn.
- Ordem fixa de processamento por tick (documentar e testar): entradas → movimento → NPCs → combate → habilidades → saves pendentes → envio de estado.
- Cliente pode mostrar animações mais fluidas que o tick, mas o resultado vem sempre do servidor.

---

## 8. Combate (base + camada dinâmica)

O combate base é por ticks, com clique para atacar, como no RS clássico. Para ficar **dinâmico** sem virar action RPG, a camada dinâmica fica em 5 pontos:

1. **Triângulo de estilos:** corpo a corpo, distância e magia, cada um forte contra um e fraco contra outro. Trocar equipamento no meio da luta é uma decisão tática.
2. **Velocidade da arma em ticks:** armas rápidas dão menos dano por golpe e mais frequência. Armas lentas, o contrário.
3. **Ataque especial com barra de energia:** cada arma de tier alto tem um especial que carrega com o tempo/golpes.
4. **Posicionamento:** arqueiros e magos precisam de linha de visão e distância. Fugir, kitar e usar obstáculos importa.
5. **Bosses com mecânicas visíveis:** ataques anunciados no chão (tiles marcados), fases e padrões. O jogador sai do tile ou troca de proteção. Boss nunca é só uma barra de vida.

Cálculos:
- Teste de acerto (precisão x defesa) e dano máximo por estilo, com fórmulas em `Shared/Combat`, **100% cobertas por testes**.
- Hit splats (números sobre a cabeça): dano, cura, bloqueio (0), efeito, com cores distintas.
- Comida cura vida. Comer tem custo em tempo (ticks).
- Morte: respawn, e perda parcial de itens conforme a zona (regra clara por zona, ver Fase 4).

Habilidades de combate: Força, Defesa, Vida, Distância, Magia. **Ataque foi removido:** cada estilo tem uma única habilidade ofensiva (Força, Distância, Magia). Detalhes, fórmula de acerto e Nível de Combate em [`HABILIDADES.md`](HABILIDADES.md).

---

## 9. Habilidades, XP e progressão

- **Sem classe.** Nível 1–99 por habilidade, curva de XP exponencial (definida em `Shared`, uma tabela só).
- A identidade do personagem vem do que ele treina. Trocar de estilo é só trocar equipamento e treinar outra habilidade.
- **Fonte de verdade das habilidades:** [`HABILIDADES.md`](HABILIDADES.md) (catálogo aprovado, v1.0).
- **Habilidades até o Patch 10 (11):** Força, Defesa, Vida (Patch 4); Distância, Magia (Patch 5); Lenharia, Mineração (Patch 2); Pesca, Cozinha, Forja (Patch 6); Sobrevivência (fogueira no Patch 2, o resto no Patch 6).
- **Nível de Combate:** um número calculado só pelas habilidades de combate (fórmula e casos de teste em `HABILIDADES.md`, seção 4).
- Mostrar sempre: nível, XP atual, XP para o próximo, progresso.
- Progressão lenta e com significado. Nada de subir 20 níveis em minutos.

---

## 10. Itens, inventário, banco, economia

- **Inventário** de 28 slots (valor ajustável em dados). Itens empilháveis ocupam 1 slot.
- **Equipamento:** cabeça, corpo, pernas, mãos, pés, arma, escudo/secundária, capa, anel, colar, munição.
- **Banco:** armazenamento persistente com busca e depósito/retirada em quantidade.
- **Itens orientados a dados** (id, nome, descrição, valor, empilhável, slot, atributos, requisitos).
- **Tiers com identidade**, não só números maiores. Poucos itens bons valem mais que centenas de variações.
- **Economia:** trade direto com **dupla confirmação**, lojas de NPC com estoque limitado, e **ralos de moeda** (taxas, reparos, viagens, produção). Todo movimento de item/dinheiro vai para **log**.
- Mercado/leilão fica para depois da versão 1.0.

---

## 11. Gráficos e performance

Alvo: **estilizado, legível e leve.** Direção completa em [`art/ART_BIBLE.md`](art/ART_BIBLE.md); medições em [`PERFORMANCE.md`](PERFORMANCE.md).

- Visual: low-poly estilizado com aparência pintada à mão, cores fortes, silhuetas claras, **atlas de paleta + gradientes**. **Sem PBR pesado e sem normal maps complexos.**
- **Medieval com toque arcano discreto** (cerca de 95/5 nas cidades, 90/10 em ruínas e dungeons).
- **Regra do Brilho:** nada que o jogador usa brilha em repouso; só acende ao usar poder, ataque especial ou feitiço.
- Iluminação: uma luz direcional com sombras em cascata, luz ambiente, **sem ciclo de dia e noite** (a luz muda pelo lugar: clara nas vilas, escura na terra selvagem e em cavernas), névoa para dar profundidade ao horizonte, SSAO leve, água com shader simples, partículas moderadas.
- Performance: **MultiMesh/instancing** para árvores, pedras e grama; **LOD**; culling; pool de objetos; carregar/descarregar chunks.
- **Meta:** 60 FPS em PC modesto (GPU de entrada, ex.: GTX 1650 ou integrada recente) com preset Médio. Presets Baixo / Médio / Alto.
- **Atmosfera por região:** cada região tem um perfil de iluminação, névoa, cor e música (arquivo de dados), aplicado ao entrar. Cidades claras e quentes; terra selvagem e dungeons escuras e dessaturadas, mas **sempre legíveis** (o jogador nunca pode ficar sem enxergar o suficiente para jogar).
- Qualquer objeto interativo precisa ser reconhecido de longe (árvore, minério, banco, NPC, porta, fogueira).
- Assets: **arte feita com IA** em pipeline com portões de aprovação do dono ([`art/ART_PIPELINE.md`](art/ART_PIPELINE.md)), ou pacotes com licença comercial. Toda ferramenta e asset registrado em `docs/licencas.md`. Nada de ripar assets de outros jogos; as imagens de referência **nunca** são asset nem entrada de IA.
- **Orçamentos de desempenho:** `art/ART_BIBLE.md`, seção 12. Baseline do Patch 1 em `PERFORMANCE.md`.

---

## 12. Como trabalhar com o Claude Code

### Arquivo `CLAUDE.md` (colocar na raiz)
Conteúdo mínimo:
- Contexto do projeto (resumo da seção 1) e stack (seção 3).
- Regras: código limpo e modular, um sistema por pasta, arquivos pequenos, **nunca** lógica de jogo no cliente.
- **Todo sistema novo vem com testes.** Nada é considerado pronto sem teste passando.
- Antes de codar: ler este plano e o patch atual. Depois de codar: atualizar `CHANGELOG.md` e `BUGS.md`.
- Dados do jogo sempre em `data/`, nunca hardcoded.
- Comandos oficiais de build, teste e execução (preencher na Fase 0).
- Proibido copiar nomes/assets do RuneScape.

### Subagentes sugeridos (um papel cada)
- **revisor:** lê o diff, procura bugs, brechas de segurança e quebra de arquitetura.
- **qa:** escreve e roda testes, tenta quebrar o sistema novo (duplicar item, flood de pacotes, desconexão no meio do trade).
- **balanceador:** confere XP, drops, preços e valores de combate contra a economia.
- **conteudo:** escreve falas de NPC, descrições de "Examinar", quests (em português; textos em arquivos de dados).

### Fluxo por patch
1. Uma branch por patch (`patch/p2-habilidades`).
2. Plano curto antes do código. Implementar em passos pequenos. Commits pequenos.
3. Testes automáticos + teste manual do dono do projeto.
4. Revisão pelo subagente revisor.
5. Atualizar CHANGELOG e BUGS. Só então fazer merge.

---

## 13. Política de bugs

| Prioridade | Exemplo | Regra |
|---|---|---|
| **P0** | Perda/duplicação de item ou dinheiro, crash do servidor, save corrompido | Para tudo. Corrigir antes de qualquer outra coisa |
| **P1** | Sistema principal quebrado (combate, banco, trade) | Bloqueia feature nova |
| **P2** | Bug visível mas contornável | Corrigir no próprio patch ou no seguinte |
| **P3** | Detalhe visual, texto | Fila de polimento |

- Todo bug corrigido ganha um **teste de regressão**.
- Operações de inventário, banco, trade e loot rodam em **transações**. Proteção contra duplicação desde o início.
- Logs de economia, trade e combate desde a Fase 3.
- Saves automáticos periódicos + save ao desconectar. Falha de save nunca perde progresso silenciosamente.

---

## 14. Roadmap de patches

Cada patch termina com algo **jogável e testável**. Não pular etapas.

A **arte é uma trilha que anda junto com os patches** (detalhes em [`art/ART_ROADMAP.md`](art/ART_ROADMAP.md)): cada patch entrega a arte do que introduz, e **nenhuma arte em volume entra antes do portão de qualidade do Patch 2.5**.

### Patch 0 — Fundação
Repositório, estrutura de pastas, `CLAUDE.md`, testes automáticos, projeto Godot vazio ligado à simulação do jogo **embutida** (interface `IGameConnection` com implementação local), loop de ticks de 600 ms, save mínimo em SQLite. **Sem rede.**
**Pronto quando:** o cliente abre, a simulação roda os ticks, salva e carrega um arquivo, e os testes rodam com um comando.
**Entrega de arte:** nenhuma.

### Patch 1 — Mundo e movimento
Terreno de teste, câmera orbital (girar, zoom), clique para andar, A\* em tiles, colisão, bloqueios, portas. O jogador e alguns NPCs/bots andam no mesmo mapa.
**Pronto quando:** jogador e bots andam sem atravessar paredes e a posição é validada pela simulação do servidor.
**Entrega de arte:** sem produção de arte. Greybox em escala real (1 tile = 1 m, personagem 1,8 m), luz com sombra em cascata e névoa, overlay de desempenho e **baseline** registrado em `PERFORMANCE.md`.

### Patch 2 — Habilidades e coleta
Sistema de habilidades e XP, tabela de níveis, inventário, interface (inventário, habilidades), **Lenharia e Mineração** com respawn, e **fogueira** (primeira parte de Sobrevivência). Feedback completo (animação, som, XP, item).
**Pronto quando:** cortar, minerar e acender fogueira funcionam de ponta a ponta com XP e níveis corretos.
**Entrega de arte:** arte funcional e provisória de coleta: 3 árvores + toco, 3 rochas de minério + esgotada, machado e picareta (com cartão de identidade), ícones de habilidades e itens básicos, UI base (inventário 28 slots, habilidades, minimapa, chat básico, orbes), efeito de subir de nível.

### Patch 2.5 — Look-dev da Região 1 (portão de qualidade)
Transforma o protótipo em algo bonito e coerente e **trava o estilo** antes de produzir em volume: Style Lock Sheet e Prompt Base, perfis de atmosfera (cidade, floresta, selvagem, caverna, ruínas), vegetação (MultiMesh com vento) e água, tochas e fogueiras, terreno com camadas, UI skin v1, transição suave de atmosfera entre regiões e um "tiro de herói" com 3 capturas.
**Pronto quando:** o dono do projeto **aprova as 3 capturas** (cidade, floresta, selvagem) e a **medição de desempenho fica dentro do orçamento** nos 3 presets.
**Entrega de arte:** é o próprio patch.

### Patch 3 — Itens, banco, loja, persistência
Itens em dados, equipamento, banco, loja de NPC, **save em SQLite**, logs de economia.
**Pronto quando:** sair do jogo e voltar mantém tudo, sem duplicação.
**Entrega de arte:** kit modular de cidade (casas, banco, loja, taverna, ferreiro, poço, cercas), NPC base com 4–6 roupas, ~40–60 ícones de itens com moldura de raridade, UI de banco, loja, equipamento e tooltips.

### Patch 4 — Combate base
Monstro simples, ataque por tick, vida, hit splats, comida, loot com tabela de drop, **morte e respawn**.
**Pronto quando:** dá para lutar, morrer, voltar e pegar o loot, tudo validado no servidor.
**Entrega de arte:** corpo modular do jogador com os primeiros tiers de armadura, 3 monstros com silhuetas diferentes e animações básicas, armas corpo a corpo com cartão de identidade (máscara emissiva apagada), hit splats e barras de vida.

### Patch 5 — Distância, magia e combate dinâmico
Arco/munição, feitiços básicos, triângulo de estilos, ataque especial, troca de equipamento em luta.
**Pronto quando:** os três estilos funcionam e o balanceamento básico está testado.
**Entrega de arte:** arco, flechas e cajado; 3–4 efeitos de poder que **acendem só no uso** (Regra do Brilho); ícones de feitiços.

### Patch 6 — Produção
Pesca, cozinha, fundição e forja, resto de Sobrevivência, cadeia completa minério → barra → equipamento e peixe → comida.
**Pronto quando:** dá para progredir só produzindo e vendendo.
**Entrega de arte:** peixes, ingredientes e comidas (cru/cozido/queimado), fogueira, forno, forja, bigorna, barras e ícones de produção.

### Patch 7 — NPCs, diálogos e primeira quest
NPCs com rotina, diálogo ramificado, "Examinar", registro de quests, uma quest com história e recompensa real.
**Pronto quando:** a quest pode ser concluída e desbloqueia algo no mundo.
**Entrega de arte:** 8–10 NPCs com 1 detalhe memorável cada, adereços e itens de quest, janela de diálogo.

### Patch 8 — Dungeon e boss
Pequena dungeon com chaves, atalhos e um boss com mecânicas de tiles.
**Pronto quando:** o boss é vencível com preparo e não é só uma barra de vida.
**Entrega de arte:** kit de dungeon, perfil de atmosfera de dungeon (escuro mas legível), boss com silhueta marcante e marcações de ataque no chão.

### Patch 9 — Bots, trade e PvP (offline)
Bots que treinam, trocam e lutam; **trade com dupla confirmação** (contra bots), zona selvagem de PvP contra bots com regras de perda de itens, chat local.
**Pronto quando:** o trade com um bot é seguro e sem duplicação, e o PvP só ocorre na zona marcada.
**Entrega de arte:** kit da terra selvagem (ossos, ruínas, corvos, árvores secas, névoa densa), variações visuais dos bots, aviso de entrada na zona e fronteira no minimapa.

### Patch 10 — Polimento e teste fechado
Áudio, música, partículas, ajustes de UI, otimização, correção de bugs acumulados, build para amigos testarem.
**Pronto quando:** o dono do projeto joga por horas seguidas sem P0/P1. Se quiser, amigos testam a versão offline.
**Entrega de arte:** céu, partículas finais, sons e música por região, UI final e passada de desempenho nos presets.

### Fase Online (muito depois, só após o Patch 10)
Servidor dedicado, rede, contas e login, PostgreSQL, anti-cheat, chat e trade entre jogadores reais, PvP real. O trabalho aqui é trocar a implementação local de `IGameConnection` por uma de rede, sem reescrever a simulação.

### Depois da versão 1.0 (backlog)
Novas regiões, mais habilidades (Agricultura, Alquimia, Agilidade, Roubo), clãs, mercado/leilão, casas, conquistas, títulos, eventos mundiais, clima, versão para navegador.

---

## 15. Fora do escopo agora (para não se perder)

Multiplayer online, contas e login, casas, clãs, leilão, conquistas, títulos, cosméticos, clima, eventos de mundo, agricultura offline, navegador. Estão na spec completa e voltam depois do Patch 10.

---

## 16. Primeiro prompt sugerido para o Claude Code

> Leia `docs/PLANO_DO_PROJETO.md` e `docs/spec-completo.md`. Execute o **Patch 0 — Fundação**: crie a estrutura de pastas da seção 4, o `CLAUDE.md` seguindo a seção 12, a solution .NET com os projetos `Shared`, `Server` e os testes, o projeto Godot em `src/Client` e o loop de ticks de 600 ms na simulação, **embutida no jogo** (sem rede), com a interface `IGameConnection` e um save mínimo em SQLite. **Não implemente rede, login nem PostgreSQL.** Trabalhe em passos pequenos, rode os testes a cada passo e atualize `CHANGELOG.md` no final. Não implemente nada além do Patch 0.

---

## 17. Decisões ainda abertas (o dono do projeto decide)

1. ~~Nome do jogo~~ **Ravenscape** (falta só verificar disponibilidade).
2. ~~Tom do mundo~~ **decidido**: varia por região (seção 2). Falta definir a lore básica (origem do corvo, história do reino).
3. Biblioteca de rede (adiada para a fase online).
4. ~~Plugin de terreno~~ **decidido**: terreno próprio gerado a partir da grade de tiles (`decisoes/0004-terreno-proprio-por-tiles.md`).
5. ~~Fonte dos assets 3D~~ **decidido**: arte feita com IA, em pipeline com portões de aprovação do dono (`art/ART_PIPELINE.md`). Falta escolher as ferramentas e registrar os termos de uso comercial em `licencas.md`.
6. Regras exatas de perda de itens na morte e no PvP (Patch 4 e 9). **Proposta pronta** em `REFERENCIA_COMBATE.md` (B6 e B7): 3 itens guardados, túmulo, depósito do guardião. Confirmar no Patch 4.

### Pontos a resolver entre `HABILIDADES.md` e `REFERENCIA_COMBATE.md`

Decidir no patch indicado, antes de implementar:

| # | Conflito | Patch |
|---|---|---|
| 7 | **Dano máximo:** `HABILIDADES.md` 3.2 diz "nível ofensivo + bônus + estilo"; `REFERENCIA_COMBATE.md` B2 propõe `floor(1 + ef_dano × (1 + bônus/80) / 10)`. Os pontos de checagem de B2 só valem para a segunda. | 4 |
| 8 | **Nível de Combate de monstro:** `HABILIDADES.md` 4.3 diz "mesma fórmula dos jogadores"; B1 propõe `0,7 × (defesa + maior ofensiva)`. | 4 |
| 9 | ~~Energia/estamina~~ **Decidido (2026-11-28): energia de corrida clássica** (`decisoes/0006-energia-de-corrida-classica.md`): andar grátis, correr gasta, zerou volta a andar. A estamina de combate de B3, se aprovada, é outra barra. | 2.5 |
| 10 | **XP de Esquiva e bônus de Tora Reta** usam Exploração, Agilidade e Artesanato, que só existem depois da 1.0 (Fase B). Até lá, essa XP vai para onde, ou fica de fora? | 5 e 6 |
| 11 | ~~Modo Ativo de coleta (C1)~~ **Decidido (2026-11-28): não existe Modo Ativo.** Coleta e produção são **point-and-click puro**: um clique, o personagem trabalha sozinho **até aquele recurso acabar** e então para; o próximo recurso exige um novo clique. **Botões e poderes só no combate.** Proposta 0001 recusada. | 2 |
| 12 | **Botão direito:** hoje gira a câmera (pedido do dono). B4 e o estilo clássico usam o clique direito para o menu de ações. Proposta: clicar e soltar abre o menu; segurar e arrastar gira. | 7 |
