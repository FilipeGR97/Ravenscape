# Ravenscape — Referência de Combate, Habilidades de Coleta e Mundo (v2.0)

> Documento de **estudo + proposta** para o Claude Code. Junta lições de duas fontes de leitura:
> 1. **Wiki do RuneScape** (runescape.wiki e oldschool.runescape.wiki): Combat, Combat level, Hit chance, Combat triangle, Death, Wilderness, Attack speed, Hit delay.
> 2. **Wiki do New School 99** (newschool99.com/wiki), um jogo já online, no estilo RS pré-EoC com combate de ação opcional.
>
> **Regras deste arquivo**
> - Tudo está **reescrito com palavras próprias**. Nada de texto, nomes, itens, mapas, imagens ou ícones copiados (o wiki do RS é CC BY-NC-SA; as imagens do NS99 são ativos de terceiros). **Não baixar nem usar nenhuma imagem dessas fontes.**
> - As decisões já fechadas continuam valendo: **Força = dano e precisão corpo a corpo**, **sem Ataque**, Nível de Combate do `HABILIDADES.md` v1.0, **offline first**, sem assinatura/online, tick de **600 ms**, **Regra do Brilho** (brilho só ao usar poder/ataque).
> - Todos os números são **valores iniciais**: vivem em `data/**/*.json`, nunca fixos no código, e são calibrados por simulação.
> - O NS99 é multiplayer; **ignorar tudo que for de servidor, rede, instalação, Linux/Mac, votação, ranks de apoiador, loja de voto, GE e mercado entre jogadores**. Só importa o que vira regra ou sensação de jogo.

---

## PARTE A — Lição central: como evoluir sem repetir o erro do EoC

O NS99 faz o que queremos para a nossa filosofia: **o núcleo clássico continua**. Os mesmos atributos, equipamentos, precisão, dano máximo e velocidades de arma existem, e o combate de ação é uma **camada por cima**, com a coleta oferecendo dois modos: o **Ação** (clique esquerdo, interativo, com bônus) e o **Clássico** (clique direito, ritmo antigo). Ou seja, o jogador escolhe, e quem prefere o clássico nunca é forçado.

**Decisão Ravenscape**
1. O **núcleo é tick-based** (600 ms): rolagem de ataque, dano 0..máx, velocidade de arma em ticks.
2. A **camada dinâmica** (esquiva, estamina, telégrafos, aberturas, especial) entra **por cima**, atrás de *feature flag*, **depois** que o núcleo estiver estável e testado.
3. Na coleta, existem **Modo Clássico** (padrão, funciona sozinho) e **Modo Ativo** (opcional, ganha qualidade, não quantidade essencial). Nada de conteúdo essencial *só* no Modo Ativo.
4. Não adotar combate em tempo real contínuo (mira livre, lock-on, golpes por contato). Isso é outro jogo e custa muito em netcode/QA. Pegamos a **sensação** (telégrafo legível, esquiva, janela de abertura) dentro de tiles e ticks.

---

## PARTE B — Combate

### B1. Núcleo (do RuneScape, adaptado)

| Tema | Resumo do que aprendemos | Decisão Ravenscape |
|---|---|---|
| Fim de combate | Combate "acaba" depois de ~10 s sem ação | Encerra após **16 ticks (9,6 s)** sem atacar nem ser atacado |
| Triângulo | Corpo a corpo > distância > magia > corpo a corpo, via bônus de defesa por tipo de armadura | Triângulo **leve**: ±15% de precisão; a vantagem cai se o alvo veste tier maior |
| Híbrido | Dá acesso a mais de um ponto do triângulo com stats menores | Itens híbridos com **~25% menos** bônus |
| Armadura de classe errada | Reduz precisão | Penalidade proporcional ao bônus da peça fora da classe (capa/acessórios isentos) |
| Precisão | Rolagem de ataque contra rolagem de defesa | Modelo ataque×defesa, fórmula própria (B2) |
| Dano | Quase uniforme de 0 até o máximo | Dano 0..máx, sorteio uniforme |
| Velocidade | Medida em ticks de 0,6 s por arma | Intervalos de **3 a 6 ticks**; padrão 4 |
| Atraso do projétil | Distância aumenta o tempo até o dano cair | Dano cai após `1 + floor(distância/6)` ticks |
| Nível do monstro | Maioria usa fórmula; chefes manuais | `0,7 × (defesa + maior ofensiva)`; chefes manuais no JSON |
| Agressão | Monstros param de atacar quem é muito mais forte | Monstro comum solta jogador com nível ≥ `2×nível+1` |

### B2. Fórmulas propostas (originais, ajustáveis)

```
ef_ofensivo  = nivel_skill_ofensiva + 8 + bonus_de_estilo      // Agressivo/Preciso: +3 na skill usada
ef_defensivo = nivel_Defesa + 8 + bonus_de_estilo              // Defensivo: +3
ataque = ef_ofensivo  × (bonus_ataque_arma + 64) × mod_triangulo × mod_classe_armadura
defesa = ef_defensivo × (bonus_defesa_do_tipo + 64)
chance_acerto = clamp( ataque / (ataque + defesa), 0.05, 0.95 )

dano_max = floor( 1 + ef_dano × (1 + bonus_forca_equip / 80) / 10 )
dano     = inteiro uniforme em 0..dano_max (só se acertou)

mod_triangulo        = 1.15 (vence) | 0.85 (perde) | 1.00
mod_classe_armadura  = 1 − min(0.30, soma(bonus das peças fora da classe) × fator)
```

Pontos de checagem para teste (nível, bônus equip., estilo → `dano_max`): (1, 0, neutro → 1), (40, 20, neutro → 7), (99, 100, Agressivo → 25).
Teste de simulação: 100 000 lutas por par de estilos; o triângulo deve dar vantagem de **~55–65%**, não 90%.

### B3. Ideias aproveitadas do NS99 para a camada dinâmica (tudo atrás de flag)

**Esquiva em tiles (*Esquiva*).** No NS99 o rolamento tem janela de invulnerabilidade curta, gasta estamina, não tem recarga fixa (se repetir rápido demais, perde a invulnerabilidade) e não funciona atordoado. Para nós, em tick:
- Ação **Esquiva**: mover até **2 tiles** em 1 tick na direção escolhida; o jogador fica imune a golpes **que caem naquele tick** (janela = 1 tick).
- Custa estamina; esquiva repetida em menos de **2 ticks** não dá imunidade (ainda move).
- Ataques de chefe com marcação no chão: quem estiver fora da área (ou em Esquiva) não leva dano. Alguns golpes **não podem ser atravessados**: obrigam a sair da área.
- Dá **XP em Exploração/Agilidade** (a skill de movimento definida no catálogo).

**Estamina no lugar de energia de corrida.** No NS99, andar e correr são grátis; só correr rápido (sprint), rolar e atacar gastam. A barra começa em 100 e cresce com Agilidade; regenera mais parado, menos em combate; zerar deixa o jogador "sem fôlego" até 20%. Para nós:
- Andar/correr **grátis** (menos tédio).
- Gasta: **Esquiva**, **Corrida Rápida** e ataques especiais de movimento. Ataques normais **não** gastam (diferente do NS99, porque nosso núcleo é tick).
- Barra base 100 → até 200 com **Exploração/Agilidade 99**; custos −25% e regen +60% no nível 99 (escala linear, JSON).
- Em combate, regen reduzida até ~7 ticks após a última ação.
- Zerou = "sem fôlego": sem Esquiva/Corrida Rápida até 20%.

**Telégrafo e leitura de chefe.** O NS99 mostra a área do golpe forte no chão durante o preparo, o monstro brilha na cor do estilo do ataque, e alguns golpes miram durante o preparo e fixam o alvo tarde. Para nós:
- Todo golpe forte tem **preparo de N ticks** e marca os tiles (cor do estilo: vermelho = corpo a corpo, verde = distância, azul = magia).
- Regra do Brilho: a marca no chão só existe **durante o preparo**; o monstro em repouso nunca brilha.
- **Fases**: a maioria dos chefes muda perto da metade da vida, para por instantes e ganha golpes novos.
- **Enraivecimento**: perto do fim, descansa menos entre golpes, **nunca abaixo de um tempo mínimo de aviso** (constante global, ~2 ticks).
- **Aberturas**: após golpe pesado, o chefe fica parado 2 ticks (limite de "segurar": 3 ticks; empurrão: 2 tiles). São limites de justiça: o chefe nunca tira o controle por mais que isso.
- **Reação a hábito** (fase futura): o chefe muda padrão se o jogador só fica colado, só foge, só rola, só fica parado. Combate nunca vira loop único.

**Especial com barra de energia.** No NS99, o especial é o golpe mais forte da arma, gasta energia, recarrega ~1% por tick (cerca de 1 min vazio→cheio), ganha um pouco acertando monstros e recarrega mais devagar contra jogadores. Para nós:
- Barra de **Energia Especial** própria; recarga base 1% por tick (≈ 1 min), bônus pequeno ao causar dano normal em monstros, **metade** em PvP.
- Custo do especial por **classe de velocidade** (arma rápida custa menos).
- O especial **substitui** um ataque normal; não dá golpe extra.

**Hotbar de combate (9 slots).** NS99: slot 1 = especial da arma, 2–3 = poderes do deus, 4–9 = comida, poção, oração, equipamento, feitiço ou viagem. Pontos úteis: auto-preencher o primeiro alimento e a primeira poção, mostrar a tecla em cada slot, mensagens de bloqueio claras ("precisa de alvo"), e **três conjuntos** (corpo a corpo / distância / magia) trocáveis. Para nós:
- Barra de **9 slots**: 1 = Especial; 2–3 = poderes futuros (Corvaria, fase C); 4–9 livres.
- Troca rápida de conjunto por estilo. Pressionar sem estoque mostra "sem estoque" e mantém o slot.
- Se não puder comer/beber ainda, o clique **fica na fila** e dispara quando puder.
- Comer custa o **mesmo tempo** pela barra ou pelo inventário.

**Alcance, arco e varredura de armas.** NS99 agrupa armas em famílias com assinatura de alcance/arco (adaga curta, duas mãos longa, alabarda com +1 tile, lança estreita) e deixa as pesadas atingirem até 3 alvos (dano cheio, metade, um quarto). Para nós, em tiles:
- **Famílias de arma** (Ravenscape): espadas, espadões, adagas, machados, maças/martelos, lanças/alabardas, chicotes, garras. Distância: arcos, bestas, arremesso. Magia: cajados e varinhas.
- Alcance em tiles: corpo a corpo 1 (alabarda/lança 2), arco longo 9, arremesso curto 4–5, magia 8.
- **Varredura** só para armas pesadas de duas mãos: até **3 alvos adjacentes** (100% / 50% / 25%).
- Cada família tem **assinatura visual e de papel legível de relance** (e cor própria, Regra do Brilho).

**Distância e magia.** Observações úteis: munição cai no chão ~4 de cada 5 vezes e é recolhida ao passar por cima; capa especial economiza munição; erro **não desperdiça a carga** do próximo tiro; magia gasta o conjunto completo de insumos mesmo em lançamento fraco; efeitos extras (congelar etc.) disparam no máximo 1 vez por ciclo base. Para nós: aproveitar esses mesmos limites como proteção contra exploit e frustração.

**Aviso de PvP.** Na zona de PvP, uma marca vermelha no chão mostra por onde o disparo vai passar e a esquiva funciona até o projétil cair. Em fase PvP futura: **telégrafo de projétil também em PvP** (o jogador reage, não perde por latência).

### B4. Nível de Combate na prática

- **Cor do alvo** pela diferença de nível: ≤ −10 verde brilhante → 0 amarelo → ≥ +10 vermelho puro, com degradê.
- Clique padrão ataca se `nivel_seu ≥ nivel_monstro`; menu de clique direito sempre permite. Opção nas configurações: sempre atacar / só por menu / por nível.
- Nível de Combate vale para **contratos e masmorras**, **nunca** para equipar (equipar exige nível da skill).

### B5. XP e retenção

- XP de combate proporcional ao **dano**; Vida ganha ~1/3 em paralelo.
- Bônus de XP por monstro forte; valor manual para chefes.
- **Treino em grupo** (fase online futura): bônus ao dividir monstro. Ignorar por enquanto.
- Evitar "melhor método óbvio" de treino; manter vários métodos e contratos.

### B6. Morte

Combinando a lógica do RS e do NS99:

- **Zona segura**: sem perda. Renasce no **hub** (primeira cidade) com uma pequena invulnerabilidade de poucos ticks e uma frase de despertar.
- **Zona perigosa**: guarda os **3 itens mais valiosos** (+1 com *Proteção de Item*; empilháveis guardam **1 unidade**). **Moedas e a bolsa de ferramentas nunca se perdem.**
- **Túmulo**: o resto vai para um túmulo no local. Duração por tipo (**5 a 15 min** de jogo, valor inicial 5 min); o relógio **pausa** ao fechar o jogo (até 60 min). Avisos em 1 min e 30 s; depois do colapso há **1 min só para o dono** e **2 min** livre antes de sumir.
- **Melhorar o túmulo**: um NPC do hub vende tipos mais longos (preço de 50 até 500 000, JSON).
- Morrer de novo faz o túmulo antigo ruir; para o excesso, **depósito do guardião** (taxa ~1%, nunca some).
- Morte em sala trancada/instância: o túmulo aparece **na entrada**.
- **Anti-frustração**: itens da morte são gravados no SQLite **no mesmo tick**; crash nunca causa perda; transação "tudo ou nada".
- Dica de UI: cartão de morte com marcador no mapa, seta de direção e botão "Ir perto do túmulo".

### B7. PvP e Terra Selvagem (projetar já; implementar depois, com bots)

- **Nível de profundidade** mostrado só na interface; a faixa de ataque é `|nível_A − nível_B| ≤ profundidade`, valendo o **menor** nível quando dois jogadores estão em profundidades diferentes.
- **Opt-in**: confirmação ao cruzar (pode ser desligada), marca visível permanente, **faixa-tampão** de 2 tiles.
- **Caveira**: quem dá o **primeiro golpe** vira caveira; bater num jogador enquanto luta com monstro também. Evitar acidente: o alvo travado em monstro não é trocado por um jogador.
- **Teleporte**: bloqueado acima de profundidade ~20 (JSON); botão "voltar para casa" não funciona acima de ~20, nem sob ataque, e recarrega **5 min** fora de áreas seguras.
- **Sem túmulo**: itens ficam para quem matou.
- **Mensagem clara fora da faixa**: "Diferença de nível grande demais; vá mais fundo."
- **Recompensa casada com o risco**: recursos exclusivos e respawn mais rápido; pontos de descanso neutros.
- Camada de **código moral opcional** (fase C, Devoção): votos com perda pequena de pontos ao quebrar (ex.: não atacar sem ser atacado, não fugir com vida baixa, não atacar quem tem nível muito inferior), no máx. 1 vez por 10 min por tipo.
- **Duelo amistoso** (fase futura): ninguém morre, sem XP, restaura tudo no fim, aceita só dentro de 15 tiles, 3-2-1.

### B8. Hub inicial

Do hub do NS99 vale a ideia (não a arquitetura): **uma cidade-núcleo segura onde tudo do dia a dia fica a poucos passos**: banco, cura, treino, viagem, mestres. Para nós, a **cidade inicial** deve ter:
- Banco com **18 predefinições de equipamento**.
- **Poço de Renovação** (restaura vida, estamina, especial, cura veneno; só funciona 10 s fora de combate).
- **Campo de treino** com 5 bonecos e medidor de dano (os únicos alvos que não revidam), o único lugar de combate dentro da cidade.
- **Portais/viagem**: começa com 1 destino e **destrava mais com marcos** (chefe morto 10x, tarefa de contrato ativa, evento mundial).
- **Guardião da morte** e **vendedor de túmulos**.
- **Layout por direção** (banco a oeste, treino a oeste, viagem a leste, renascimento ao sul) para orientação rápida.

---

## PARTE C — Habilidades de coleta (Modo Clássico × Modo Ativo)

Do NS99 vem a melhor ideia para o nosso objetivo de **"jogador por horas sem enjoar"**: transformar coleta passiva em **minijogo opcional**, sem apagar o jeito antigo. Ele faz isso com 3 modos: Ação, Clássico e variantes de item melhores.

### C1. Desenho Ravenscape

- **Modo Clássico** (padrão): clicar e esperar; o ritmo é o de sempre. **Nunca** produz variantes aprimoradas.
- **Modo Ativo** (opcional): durante a coleta aparecem **pontos fracos** no recurso; acertar no tempo (clique/tecla dentro de uma janela de ticks) gera **qualidade** (Normal → Limpo → Perfeito) e **combo** (mais itens e XP). Os pontos fracos **só aparecem durante a ação** (Regra do Brilho).
- **Variantes melhores** (nome de família nosso: "**Pura**" para minério, "**Reta**" para tora): item aprimorado com **bônus pequeno e específico**, preço ~5% maior, mesma função básica. Nunca bloqueia progressão.
- A **ferramenta melhor** aumenta a chance de variante no Modo Ativo (+1% por tier acima de aço/ferro, +5% no topo) e a **velocidade** no Clássico.
- **Veios ricos**: em cada grupo de até 4 rochas do mesmo minério, uma tem um veio com vários minérios (5 em cobre/estanho/ferro, 3 em carvão, 2 em prata/ouro). Quando esgota, o veio **muda de rocha** no grupo (com marca visual). Quebra a fila parada e cria decisão de posicionamento.
- **Árvores caem** e deixam um **tronco** para serrar (melhor chance de variante).
- **Pesca ativa**: até +60% de XP no modo ativo; peixes grandes só no ativo.
- **Habilidade que sobe por jogar**: Agilidade sobe pela corrida rápida (ideia a reaproveitar em Exploração).

### C2. Variantes: bônus propostos (JSON)

| Variante | Bônus (valor inicial) |
|---|---|
| Minério Puro (fundir) | +25% XP de Forja naquela barra; −1 carvão nas barras que usam carvão; 10% de chance de uma 2ª barra; nunca falha ao fundir |
| Tora Reta | +20% flechas/estacas por corte; +10% XP de Artesanato ao virar arco/base; fogueira dura 1,5× |

Preço de loja ~5% maior; os dois de topo **só trocáveis entre jogadores** (fase online) ou, offline, **só vendáveis a NPC** a preço fixo.

### C3. Ferramentas (escala de tiers)

O NS99 usa 8 níveis de picareta e machado com **mesmo tier de nível** e ritmo (do mais lento ao mais rápido) + bônus de variante. Estrutura de tiers a copiar como **forma**, não nome: 8 tiers (níveis 1, 1, 6, 21, 31, 41, 61 e especial) com ritmo no Clássico indo de ~4,8 s para ~1,5 s por tentativa (8 → 3 ticks). Ravenscape usa **nomes e metais próprios** (D1) e uma **bolsa de ferramentas** (as ferramentas ficam guardadas e contam sem ocupar inventário).

### C4. Qualidade de vida (aproveitar já)

- **Janela de saque em área**: lista tudo que você pode pegar na sua tile e nas 8 vizinhas; tecla `L`; "Pegar tudo" com espaço; atualiza a cada coleta; fecha se afastar mais de 1 tile; paredes bloqueiam saque diagonal; se o inventário estiver cheio, completa o que empilha (moedas, runas) e avisa.
- **Tabela de drops** visível antes de lutar (examinar monstro).
- **Registro de coleção** (livro de itens obtidos) como meta de longo prazo.
- Esses três são **QoL baratos e altos em retenção**. Entram nos patches de itens/loot.

---

## PARTE D — Catálogo de minérios Ravenscape (proposta original)

O NS99 lista 15 minérios/rochas (de argila a runita) em 8 patamares, com ícone por item e variante "pura" de 8 deles. **Não usar nenhum nome, ícone, nível exato ou imagem deles.** Fazer um conjunto **nosso**: nomes, cores de identidade e regiões próprias.

### D1. Minérios e materiais (valores iniciais, JSON em `data/items/ores.json`)

| id | Nome | Nível | Onde | Cor de identidade | Notas |
|---|---|---|---|---|---|
| `clay` | Argila | 1 | rio, margens | marrom-terroso | para cerâmica/crafting |
| `copper` | Cobre | 1 | região inicial | laranja-queimado | |
| `tin` | Estanho | 1 | região inicial | cinza-azulado claro | par do cobre (liga bronze) |
| `iron` | Ferro | 12 | região inicial | cinza-grafite | |
| `silver` | Prata | 20 | cavernas | prata-fria | |
| `coal` | Carvão | 28 | minas | preto fosco | combustível de forja |
| `gold` | Ouro | 38 | cavernas profundas | amarelo-quente | comércio/joias |
| `noctite` | Noctita | 52 | minas profundas | azul-noite | corte afiado, tom frio |
| `embersteel` | Brasaço (pirita-rubra) | 68 | vulcânico/ruínas | vermelho-brasa | calor/resistência |
| `corvinite` | **Corvinita** | 85 | **só terras sombrias/Terra Selvagem** | preto com veio azul-corvo | **assinatura do jogo**; liga com o corvo |

Bônus de identidade (cada um com tom e textura próprios, sem "brilho em repouso"):
- Em repouso: textura fosca, sem emissivo.
- **Brilho só durante a coleta/fundição ativa** ou ao ser usado em ataque/poder no item final.

Variantes **Puras** para: cobre, estanho, ferro, prata, ouro, noctita, brasaço, corvinita (8 variantes), nome `pure_<id>`.

### D2. Barras e árvore de forja (esboço)

- Bronze = cobre + estanho; Ferro; Aço = ferro + carvão; barras de Prata/Ouro; **Noctaço**; **Brasaço**; **Corvaço** (liga final).
- Cada tier tem **uma paleta de armadura/arma própria** (ART_BIBLE) e requisito de **nível da skill** (Forja/Força/Defesa/etc.).

### D3. Especificação de imagem por minério (sem copiar o NS99)

Para cada item, o Claude Code deve **exigir um cartão de identidade** (já definido na ART_BIBLE) e gerar:
- Ícone de inventário **64×64** (fundo transparente), versão mineral crua + versão barra.
- Modelo 3D de **rocha** do nó de coleta (≤ 300 tris, atlas de paleta) com variantes **cheia / esgotada**.
- **Marcador de ponto fraco** (só no Modo Ativo; some ao terminar).
- Nomes de arquivo: `ore_<id>_icon.png`, `ore_<id>_node.glb`, `bar_<id>_icon.png`.
- Pipeline de IA com **portão de aprovação do conceito** antes de modelar.

---

## PARTE E — Habilidades e ferramentas do Claude Code

### E1. Onde isso entra no roadmap

| Patch | Entra |
|---|---|
| 1 (em curso) | **Nada de combate/coleta ainda.** Só garantir `Shared/Combat/` vazio + testes de Nível de Combate |
| Combate núcleo | B1, B2, B4, B6 (morte básica), B8 hub com campo de treino, hotbar simples |
| Combate dinâmico | B3 (Esquiva, estamina, telégrafo, abertura, especial) **atrás de flag** |
| Coleta | C1–C4, D (minérios e forja), tabela de drops, janela de saque |
| Chefes | fases, enraivecimento, aberturas, limites de justiça |
| PvP/Terra Selvagem | B7 com bots; só depois online |

### E2. Código e dados

- `src/Shared/Combat/`: `CombatMath` (funções puras), `CombatLevel`, `DeathRules`, `Stamina`, `SpecialEnergy`.
- `src/Shared/Skilling/`: `GatherQuality` (Normal/Limpo/Perfeito), `RichVein`, `ToolTier`.
- `data/combat/combat_rules.json`, `data/items/ores.json`, `data/items/tools.json`, `data/world/death_rules.json`.
- Aleatoriedade por `IRng` injetável com seed fixa nos testes.
- Testes mínimos: pontos de checagem de B2; limites 5%/95%; agressão por nível; morte (3 itens guardados, empilháveis, moedas, excesso, crash na transação); estamina (custo, regen, "sem fôlego"); veio rico (muda ao esgotar); variante pura só no Modo Ativo.

### E3. O que **não** fazer

- Não implementar mira livre, lock-on contínuo, colisão de golpe por contato.
- Não tornar o Modo Ativo obrigatório para progredir.
- Não copiar nomes/itens/ícones/mapas do RS ou do NS99.
- Não mexer em **online, mercado entre jogadores, GE, votação, ranks** agora.

---

## Fontes de estudo (somente leitura, não copiar)

- runescape.wiki: Combat, Combat level, Hit chance, Combat triangle, Death (mechanic), Wilderness.
- oldschool.runescape.wiki: Combat level, Attack speed, Hit delay, Maximum melee hit, Player killing/Mechanics.
- newschool99.com/wiki: Free combat, Dodge roll, Stamina, Lock-on, Special attacks, Weapons, Combat hotbar, Bosses, Death and gravestones, PvP, Wilderness, Skills, Mining, Pristine ore, Straight logs, Hatchets and pickaxes, Magic/Ranged in free combat, Area loot, The Sanctum.
