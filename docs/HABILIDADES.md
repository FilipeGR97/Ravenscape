# Catálogo de Habilidades e Combate — Ravenscape

**Versão 1.0 — aprovada para uso.** Fonte de verdade para o sistema de habilidades, o Nível de Combate e a relação entre as habilidades de combate.

- Nomes e textos são **originais** do Ravenscape. Uma lista de habilidades de outro jogo foi usada **só como contexto de design**. Nada de lore, textos ou sistemas específicos dele foi copiado.
- O jogo é **single-player offline**. Não existe assinatura, conta, "membros" nem conteúdo pago. Qualquer conceito desse tipo **está fora do projeto**.
- **Implementação:** cada habilidade entra no patch indicado. Fórmulas ficam em `src/Shared/` com **testes**. Valores de balanceamento ficam em `data/`, não no código.

---

## 1. Princípios

1. **Sem classe.** Qualquer habilidade vai de 1 a 99, para qualquer personagem. A identidade do jogador vem do que ele treina.
2. **Menos habilidades, mais profundas.** Muitas habilidades deixam o jogo massante. Cada uma precisa ter um verbo próprio e alimentar uma cadeia.
3. **Habilidades de combate são interligadas** (seção 3) e **juntas definem o Nível de Combate** (seção 4).
4. **Habilidades de coleta e produção não afetam o Nível de Combate.** Chegar ao nível 99 em Lenharia não muda o quão perigoso o jogador é; muda só o que ele consegue fazer no mundo.
5. **Cada habilidade desbloqueia algo a cada poucos níveis** e tem mais de um método de treino.
6. **Sem grind artificial.** Toda repetição precisa ter recompensa, variedade ou decisão.

---

## 2. Habilidades por fase

### Fase A — 11 habilidades até o Patch 10

| Grupo | Habilidade | O que faz | Patch |
|---|---|---|---|
| Combate | **Força** | Habilidade ofensiva do **corpo a corpo**: define o **dano máximo** e a precisão com armas de perto; libera armas melhores | 4 |
| Combate | **Defesa** | Reduz a chance de ser acertado, por qualquer estilo; libera armaduras melhores | 4 |
| Combate | **Vida** | Pontos de vida máximos | 4 |
| Combate | **Distância** | Habilidade ofensiva à distância: precisão **e** dano com arcos e armas de arremesso; libera armas e armaduras do estilo | 5 |
| Combate | **Magia** | Habilidade ofensiva mágica: precisão dos feitiços (o dano vem do feitiço e do equipamento), feitiços novos, equipamento mágico e defesa mágica | 5 |
| Coleta | **Lenharia** | Cortar árvores; níveis maiores = árvores melhores e madeira de mais qualidade | 2 |
| Coleta | **Mineração** | Extrair minério; níveis maiores = minérios mais raros e valiosos | 2 |
| Coleta | **Pesca** | Pescar em rios, lagos e mar; níveis maiores = peixes melhores | 6 |
| Produção | **Cozinha** | Transformar ingredientes em comida que cura; risco de queimar em níveis baixos | 6 |
| Produção | **Forja** | Fundir minério em barra e forjar equipamento de metal | 6 |
| Vida no mundo | **Sobrevivência** | Fogueiras, acampamentos, rastros e armadilhas; habilita a Cozinha e dá segurança na terra selvagem | 2 (fogueira) e 6 (resto) |

> **Ataque foi removido.** A precisão do corpo a corpo vem do **nível de Força**, do **bônus de precisão da arma** e do **estilo de ataque**. Assim, cada estilo de combate tem **uma habilidade ofensiva** (Força, Distância, Magia), de forma consistente.

### Fase B — depois da versão 1.0, uma por vez, por proposta
| Habilidade | Ideia |
|---|---|
| **Artesanato** | Joias, couro, cajados, **arcos e flechas** e itens utilitários |
| **Herbalismo** | Cultivar ervas e preparar poções |
| **Exploração** | XP por descobrir lugares, segredos e relíquias; mapa e viagem rápida |
| **Agilidade** | Atalhos e travessias no mundo (sem percursos de treino repetitivos) |
| **Runaria** | Criar runas e inscrevê-las em equipamentos (liga à Regra do Brilho) |
| **Roubo** | Furtar NPCs, abrir baús e desarmar armadilhas, com risco e recompensa |

### Fase C — assinatura e extras
| Habilidade | Ideia |
|---|---|
| **Corvaria** | **Habilidade-assinatura do Ravenscape:** corvos companheiros |
| **Artifícios** | Engenhocas mecânico-arcanas (toque futurista discreto) |
| **Devoção** | Bônus ativáveis contra tipos de ataque, só se as mecânicas de boss pedirem |

---

## 3. Como as habilidades de combate se conectam

### 3.1 Papel de cada uma
| Habilidade | Papel no combate |
|---|---|
| **Força / Distância / Magia** | **Ofensivas.** Uma por estilo. Definem **precisão** e **dano** (ou precisão e feitiço, no caso da Magia) |
| **Defesa** | **Defensiva.** Reduz a chance de o inimigo acertar, e é pré-requisito de armaduras |
| **Vida** | **Resistência.** Quanto de dano o jogador aguenta |

### 3.2 Como um golpe é resolvido
1. **Chance de acerto** = comparação entre a **precisão do atacante** e a **defesa do alvo**.
   - Precisão do atacante = nível da habilidade ofensiva do estilo + bônus de precisão do equipamento + modificador do estilo de ataque.
   - Defesa do alvo = nível de **Defesa** + bônus de defesa da armadura **contra aquele estilo**.
2. Se acertar, o **dano é sorteado de 0 até o dano máximo**.
   - Dano máximo = nível ofensivo + bônus de dano do equipamento + modificador do estilo.
3. **Consequência:** um jogador de **Força 99** contra um de nível 60 tem dano máximo maior e acerta mais, mas **nem todo golpe é máximo** (o sorteio varia). O nível maior **se sobressai com o tempo**, sem garantir cada hit.
4. Valores e curvas exatas ficam em `src/Shared/Combat/` e `data/`, com **testes**.

### 3.3 Estilos de ataque (escolha do jogador, trocável na luta)
| Estilo | Efeito | XP vai para |
|---|---|---|
| **Agressivo** | Mais dano, menos defesa | Habilidade ofensiva do estilo |
| **Preciso** | Mais precisão | Habilidade ofensiva do estilo |
| **Defensivo** | Mais defesa | **Defesa** |
| **Equilibrado** | Pequenos bônus em tudo | Dividido entre a ofensiva e **Defesa** |

- **Vida sempre recebe XP** a cada dano causado, em qualquer estilo.
- Distância e Magia têm os estilos equivalentes (ex.: rápido, longo alcance, defensivo).
- É assim que o jogador escolhe o que quer treinar **sem criar outro personagem**.

### 3.4 Requisitos de equipamento (um complementa o outro)
| Equipamento | Exige |
|---|---|
| Armas de corpo a corpo | **Força** |
| Arcos e armas de arremesso | **Distância** |
| Cajados e armas mágicas | **Magia** |
| Armadura de metal | **Defesa** |
| Armadura de couro | **Defesa** e **Distância** (nos tiers altos) |
| Vestes mágicas | **Defesa** e **Magia** (nos tiers altos) |

### 3.5 Triângulo de estilos (pelas armaduras)
| Contra... | Vai melhor | Porque |
|---|---|---|
| Armadura de **metal** (corpo a corpo) | **Magia** | Metal protege pouco contra magia |
| **Vestes** (magia) | **Distância** | Vestes protegem pouco contra ataques físicos à distância |
| **Couro** (distância) | **Corpo a corpo** | Quem se aproxima neutraliza a distância |

Cada família de armadura tem bônus de defesa **diferentes por estilo** (dados em `data/items/`).

---

## 4. Nível de Combate

O **Nível de Combate** resume o poder de combate do personagem em **um número**, visível em **todo jogador, bot e monstro**. Ele só depende de **habilidades de combate**.

### 4.1 Fórmula
```
base      = 0,25 × (Defesa + Vida)
ofensiva  = 0,34 × floor(1,5 × N)      # N = nível da habilidade ofensiva
melhor    = maior valor de "ofensiva" entre Força, Distância e Magia

Nível de Combate = floor(base + melhor)
```
- Só conta a **melhor** habilidade ofensiva. Treinar as três **não infla** o número.
- **Vida começa no nível 10** (personagem novo). As demais começam em 1.
- Coeficientes iniciais, **ajustáveis em `data/` no balanceamento**. A fórmula vive em `src/Shared/Combat/`.

### 4.2 Exemplos (use como **casos de teste**)
| Força | Distância | Magia | Defesa | Vida | Nível de Combate |
|---|---|---|---|---|---|
| 1 | 1 | 1 | 1 | 10 | **3** (personagem novo) |
| 60 | 1 | 1 | 60 | 60 | **60** |
| 99 | 1 | 1 | 1 | 10 | **53** |
| 1 | 80 | 1 | 40 | 50 | **63** |
| 70 | 80 | 50 | 40 | 50 | **63** (conta só a melhor ofensiva) |
| 99 | 99 | 99 | 99 | 99 | **99** (máximo) |

### 4.3 Onde aparece e o que faz
- **Mira em alvo:** mostra o nível do alvo. **Cor por diferença** em relação ao jogador: verde (alvo mais fraco), amarelo (parecido), vermelho (alvo bem mais forte).
- **Perfil do personagem:** mostra Nível de Combate e **Nível Total** (soma de todas as habilidades), separados.
- **Monstros:** o Nível de Combate é **calculado pela mesma fórmula** a partir das estatísticas do monstro em `data/monsters/`.
- **Terra selvagem (PvP):** só é possível atacar outro jogador (ou bot) **dentro de uma faixa de níveis**, que **aumenta com a profundidade** na zona. Parâmetros em `data/world/`. Evita que um jogador muito mais forte aprisione os fracos.
- **Gatilho de tela:** ao subir o Nível de Combate, mensagem e efeito próprios.

---

## 5. Habilidades novas e originais do Ravenscape

### Sobrevivência (Fase A)
Junta o que seriam "caça" e "fogueira" e ganha o tom da terra selvagem.
- **Fogueira:** gasta lenha, dá XP e habilita a Cozinha. É um **ralo de recurso** natural.
- **Acampamento:** barraca + fogueira que dá **cura lenta e ponto de retorno**; melhores em níveis altos.
- **Rastreio e armadilhas:** capturar animais por métodos diferentes, produzindo carne, couro e ingredientes.

### Exploração (Fase B)
Recompensa o pilar "o mapa recompensa quem explora".
- XP por **descobertas** (lugares, segredos, passagens, relíquias). Cresce com o tamanho do mundo.
- Desbloqueios: mais detalhe no mapa, pistas de segredos, **viagem rápida** descoberta, **relíquias com bônus passivos** leves.

### Runaria (Fase B)
Liga à **Regra do Brilho** da bíblia de arte.
- Cria **runas** (para feitiços) e **inscreve runas em equipamentos**.
- Itens têm **entalhes apagados**; a runa inscrita dá um **poder** que **só acende ao usar**, na cor de poder do item.
- Poucos slots de runa por item, combinações bem pensadas.

### Corvaria (Fase C, assinatura)
- **Corvos companheiros**: *olheiro* (revela inimigos e recursos), *coletor* (busca itens pequenos soltos), *distração* (atrai a atenção de um inimigo por um instante), *mensageiro* (leva itens ao banco, com limite).
- Níveis maiores: mais corvos, funções melhores e variações de aparência.

### Artifícios (Fase C)
- **Aparatos mecânico-arcanos:** lanternas especiais, travas, armadilhas melhores, cabeças de picareta eficientes.
- Complementa o Artesanato com engenhocas.

### Devoção (Fase C, opcional)
- Bônus ativáveis (por exemplo, proteção contra um tipo de ataque).
- **Recarrega em altares e santuários**, sem treino repetitivo.

---

## 6. Sistemas que ajudam contra o massante

Todos **aditivos**, **por proposta** (`docs/propostas/`) e **atrás de chave**.

1. **Quadro de Contratos** (depois do Patch 7): NPCs oferecem contratos (derrotar criaturas, entregar recursos, produzir itens). Dão metas intermediárias e variedade, com recompensas em várias habilidades.
2. **Métodos múltiplos por habilidade:** em cada faixa de nível, mais de um jeito de treinar, com risco e recompensa diferentes.
3. **Decisão ativa:** qualidade do recurso, chance de falha, eventos raros. Nunca só "clicar e esperar".
4. **Marcos a cada ~5 níveis:** algo novo para desbloquear.
5. **Sinergias:** comida de nível alto dá bônus em dungeons; acampamento melhora a cozinha; Exploração revela veios raros.
6. **Inspiração (para teste):** ao trocar de atividade, o próximo ganho de XP vem com um pequeno bônus. **Só recompensa**, nunca pune quem foca em uma habilidade.
7. **Nenhuma habilidade é obrigatória** para chegar ao conteúdo final por outro caminho.

---

## 7. Cadeias econômicas (Fase A)

```
Lenharia → lenha ─┬→ Sobrevivência (fogueira, acampamento) → habilita Cozinha
                  └→ (futuro) Artesanato (arcos e flechas)

Mineração → minério → Forja (fundição) → barra → Forja → armas e armaduras → Combate

Pesca → peixe cru → Cozinha → comida → Combate (cura)

Sobrevivência (rastreio) → carne e couro → Cozinha / (futuro) Artesanato
```

---

## 8. O que ficou de fora de propósito

- **Ataque:** removido (ver seção 2).
- **Assinatura, membros, conteúdo pago, online:** fora do projeto.
- **Habilidades presas à lore de outros jogos:** não entram.
- **Mais de 11 habilidades antes da versão 1.0.**
- **Construção** como habilidade: vira um sistema de **casa do jogador**, pós-1.0.
- **Dungeon** como habilidade: vira conteúdo de **masmorras profundas**, pós-1.0.
- **Extermínio** como habilidade: vira o **Quadro de Contratos**.

---

## 9. Regras de dados (para o Patch 2 em diante)

```
id: strength               # estável, nunca reutilizar ou renomear sem migração
name: Força
group: combat              # combat | gathering | production | world | ...
role: offensive            # offensive | defensive | resilience | none
combat_style: melee        # melee | ranged | magic | null
affects_combat_level: true
start_level: 1             # Vida começa em 10
max_level: 99
icon: icon_skill_strength
identity_color: (cartão de identidade de arte)
methods: [ ...métodos de treino por faixa de nível... ]
unlocks: [ {level, action/item/recurso} ]
tool: (quando houver)
chains: [ ... ]
```

- Tabela de XP por nível em **`src/Shared/Skills/`** (curva exponencial; fonte única), com **testes**.
- Fórmula do Nível de Combate em **`src/Shared/Combat/`**, com os **casos de teste da seção 4.2**.
- Habilidades com `affects_combat_level: true`: **Força, Distância, Magia, Defesa, Vida**. Todas as outras: `false`.
