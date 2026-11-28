# Catálogo de conteúdo — Patch 2 (Habilidades e coleta)

- **Status:** ✅ aprovado pelo dono do projeto em 2026-11-28.
- Nomes **originais**. Os minérios seguem a `REFERENCIA_COMBATE.md` (D1). Depois de aprovado, vira dados em `data/`.
- Os números de XP, níveis e tempos são **valores iniciais**. O subagente balanceador ajusta para o ritmo aprovado (~200 h até o 99).

## Como a coleta funciona (decisão do dono, revisada em 2026-11-28)

- **Um clique** na árvore ou rocha: o personagem anda até ela e trabalha sozinho, tentando a cada poucos ticks, **até aquele recurso acabar**.
- Quando a árvore cai (ou a rocha esgota), **o personagem para**. Ele só volta a trabalhar quando o jogador clica em outro recurso. Clicar num toco ou rocha esgotada não faz nada.
- Também para quando o inventário enche ou o jogador clica em outro lugar.
- **Fogueira:** um clique numa tora acende **uma** fogueira; o personagem dá um passo para o lado e para.
- **Sem botões, sem minijogo.** Botões e poderes existem só no combate.

## Habilidades do patch

| id | Nome | Grupo |
|---|---|---|
| `woodcutting` | Lenharia | coleta |
| `mining` | Mineração | coleta |
| `survival` | Sobrevivência | vida no mundo (só fogueira neste patch) |

As 11 habilidades da Fase A aparecem no painel desde já. As que ainda não têm conteúdo ficam no nível inicial.

## Árvores (Lenharia)

| id | Nome | Nível | XP por tora | Tora (item) | Silhueta e cores (cartão de identidade) |
|---|---|---|---|---|---|
| `tree_pine` | Pinheiro | 1 | 20 | `log_pine` — Tora de pinheiro | Cone alto e estreito; verde-escuro, casca marrom-acinzentada |
| `tree_ash` | Freixo | 15 | 45 | `log_ash` — Tora de freixo | Copa redonda e larga, tronco claro e liso; verde-médio, casca cinza-clara |
| `tree_red_cedar` | Cedro-rubro | 30 | 90 | `log_red_cedar` — Tora de cedro-rubro | Copa em camadas achatadas, casca avermelhada e fibrosa; verde-azulado, casca vermelho-ferrugem |

- Toda árvore esgotada vira **toco** (`tree_stump`) e volta depois de um tempo, valor em JSON.

**Examinar:**
- Pinheiro: "Alto e reto. Cheira a resina."
- Freixo: "Madeira clara e firme, boa para cabos."
- Cedro-rubro: "A casca solta lascas vermelhas como brasa."
- Toco: "Alguém chegou antes de você."
- Tora de pinheiro: "Leve e cheia de resina. Pega fogo fácil."
- Tora de freixo: "Firme e lisa."
- Tora de cedro-rubro: "Pesada, com cheiro forte e veios avermelhados."

## Rochas (Mineração)

| id | Nome | Nível | XP por minério | Minério (item) | Cor de identidade |
|---|---|---|---|---|---|
| `rock_copper` | Rocha de cobre | 1 | 18 | `ore_copper` — Cobre | Laranja-queimado |
| `rock_tin` | Rocha de estanho | 1 | 18 | `ore_tin` — Estanho | Cinza-azulado claro |
| `rock_iron` | Rocha de ferro | 12 | 40 | `ore_iron` — Ferro | Cinza-grafite |

- Rocha esgotada: `rock_depleted` — "Rocha esgotada". Volta depois de um tempo, valor em JSON.
- Pela Regra do Brilho, os minérios são **foscos em repouso**.

**Examinar:**
- Rocha de cobre: "Veios alaranjados correm pela pedra."
- Rocha de estanho: "Manchas cinzentas e opacas na rocha."
- Rocha de ferro: "Escura e pesada. Vai dar trabalho."
- Rocha esgotada: "Não sobrou nada de útil aqui."
- Cobre: "Mole e alaranjado. Junto com estanho, vira bronze."
- Estanho: "Cinzento e fácil de dobrar."
- Ferro: "Pesado e escuro. A base de muita coisa boa."

## Fogueira (Sobrevivência)

| Lenha | Nível | XP | Duração da fogueira |
|---|---|---|---|
| Tora de pinheiro | 1 | 30 | 60 ticks |
| Tora de freixo | 15 | 60 | 90 ticks |
| Tora de cedro-rubro | 30 | 120 | 120 ticks |

- Para acender: usar uma tora no chão com a **Pederneira** na bolsa de ferramentas. Não se acende em tile de porta nem em cima de outra fogueira.
- Fogueira (`fire`): "Quente e acolhedora." Quando acaba, ela some e deixa **cinzas** por alguns ticks (só visual).

## Ferramentas (bolsa de ferramentas)

A **Bolsa de ferramentas** guarda as ferramentas fora dos 28 slots do inventário (`REFERENCIA_COMBATE.md`, C3). Todo personagem novo começa com as três ferramentas abaixo.

| id | Nome | Nível | Efeito | Cartão de identidade |
|---|---|---|---|---|
| `tool_hatchet_field` | Machadinha de campo | 1 | Ritmo base de corte | Cabo curto de freixo com tira de couro, cabeça de ferro escuro com um entalhe na lâmina; cores: madeira clara, ferro escuro, couro marrom; cor de poder: âmbar |
| `tool_pickaxe_field` | Picareta de campo | 1 | Ritmo base de mineração | Cabo de freixo, ponta única e grossa com reforço de anel; cores: madeira clara, ferro escuro, couro marrom; cor de poder: âmbar |
| `tool_flint` | Pederneira | 1 | Acende fogueiras | Pedra escura e lascada presa num aro de ferro; cores: preto-pedra, ferro, couro; sem cor de poder |

**Examinar:**
- Machadinha de campo: "Simples, mas o fio está bom."
- Picareta de campo: "Pesa mais do que parece."
- Pederneira: "Duas batidas e sai faísca."
- Bolsa de ferramentas: "Cada ferramenta tem o seu lugar."

## Mensagens do jogo

| Situação | Texto |
|---|---|
| Começou a cortar | "Você começa a cortar a árvore." |
| Conseguiu tora | "Você consegue uma tora." |
| Árvore esgotou | "A árvore não aguenta mais cortes." |
| Começou a minerar | "Você começa a minerar a rocha." |
| Conseguiu minério | "Você extrai um pouco de minério." |
| Nível insuficiente | "Você precisa de nível {nivel} em {habilidade} para isso." |
| Inventário cheio | "Seu inventário está cheio." |
| Fogueira acesa | "O fogo pega." |
| Subiu de nível | "Parabéns! Você alcançou o nível {nivel} em {habilidade}." |
