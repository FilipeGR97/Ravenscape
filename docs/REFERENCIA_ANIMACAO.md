# Ravenscape — Referência de Animação e Sistemas (estudo, v1.0)

> **O que é:** estudo do emulador xrsps (cliente e servidor de um MMO clássico, código BSD-2), feito em 2026-12-01. Foram lidos o código inteiro e os 589 commits do histórico.
> **Regra:** aqui ficam **só técnicas e categorias**. Nenhum modelo, animação, número de animação, nome de conteúdo, texto ou arte de lá entra no Ravenscape (regra 7 do CLAUDE.md). Os assets de lá são da Jagex. Tudo nosso é feito em código, com identidade própria (ADR 0005).

## Parte A — Como o sistema clássico de animação funciona

### A1. Duas camadas, sempre
Todo personagem toca **duas animações ao mesmo tempo**:
- **Movimento:** parado, andando, correndo ou virando. Muda sozinho, conforme o personagem anda.
- **Ação:** golpe, cortar, comer, emote. É pedida pelo servidor e tem início e fim.

Quando as duas tocam juntas, uma **máscara por grupo do corpo** diz quem manda em cada parte: a ação comanda braços e tronco, o movimento comanda as pernas. Por isso dá para comer andando sem "deslizar".

### A2. Conjunto de movimento (a "postura")
Cada postura é um pacote completo:

| Grupo | Animações |
|---|---|
| Parado | parado (com respiração) |
| Virar | virar à esquerda, virar à direita |
| Andar | frente, trás, esquerda, direita |
| Correr | frente, trás, esquerda, direita |
| Lento | rastejar ou mancar, nas 4 direções (quando a velocidade cai muito) |

- **A postura muda com a arma equipada.** Quem segura uma arma de duas mãos para, anda e corre de outro jeito. O jogo estudado tem cerca de 55 famílias de arma, cada uma com postura, golpes por estilo e bloqueio.
- Se uma animação falta, vale a padrão. **Parado, andar, correr e virar nunca podem ficar vazios.**

### A3. Como escolher a animação de movimento a cada quadro
1. **Direção relativa:** o ângulo entre para onde o corpo aponta e para onde o passo vai.
   - Até 45°: andar para frente.
   - De 45° a 135°: andar de lado.
   - Mais que isso: andar para trás.

   Assim, quem ataca andando (olhando o alvo) anda de lado ou de costas, em vez de girar o corpo.
2. **Velocidade visual depende de quantos passos faltam:**
   - 1 passo: normal.
   - 3 passos: mais rápido.
   - 4 ou mais: bem mais rápido.

   O boneco alcança o servidor sem pular. Se a velocidade dobra, a animação vira a de correr. Se cai pela metade, vira a lenta.
3. **Na curva, mais devagar:** enquanto o corpo ainda não chegou na direção do passo, a velocidade cai.
4. **Longe demais** (mais de 2 tiles): teleporta, sem andar e sem animação de andar.
5. **Virar parado:** se o corpo está girando e o movimento é "parado", toca a animação de virar, para o lado certo.
6. **O giro tem velocidade máxima** (perto de 280° por segundo): o corpo nunca vira de uma vez, exceto quando o servidor pede para olhar algo "na hora".

### A4. Regras de uma animação de ação
Cada ação tem:
- **Prioridade de interrupção:** uma ação nova só substitui a atual se tiver prioridade igual ou maior.
- **O que acontece se o jogador andar:** cancela (cortar árvore), pausa até parar, ou continua (comer).
- **O que acontece se for pedida de novo enquanto toca:** recomeça do zero, só reinicia a contagem de repetições, ou ignora. Isso evita o golpe "gaguejar" quando o servidor manda a mesma ação em ticks seguidos.
- **Repetição:** número máximo de voltas e de qual quadro recomeçar.
- **Atraso em ticks** antes de começar.
- **Duração própria por quadro:** o ritmo não é uniforme. Há preparação lenta, impacto rápido e volta, e é isso que dá peso ao golpe.
- **Sons presos a quadros:** passo, golpe na madeira, pedra. O som cai no quadro do impacto, não no tick.
- **Item na mão só durante a ação:** a ferramenta aparece na mão só enquanto o gesto toca, sem trocar o equipamento.

### A5. Outras peças do sistema
- **Movimento forçado:** o servidor põe o jogador no destino na hora, e o cliente desenha o trajeto em N ticks com uma animação especial. Serve para pular vala, atravessar tronco, ser empurrado ou dar um salto.
- **Efeitos no corpo:** brilho de subir de nível, faísca de feitiço, atordoado. Cada efeito tem altura e atraso.
- **Objetos animados:** roda de fiar girando, porta abrindo, tronco virando toco. Uma árvore esgotada é **trocada** por um toco e volta depois de um tempo aleatório dentro de uma faixa.
- **Projéteis**, com tempo de voo calculado pela distância.
- **Bloqueio:** só toca se nenhuma outra ação está tocando, para não cortar o próprio golpe.
- **Morte:** segura o último quadro até o corpo sumir. Sem isso, o boneco "levanta" por um instante.
- **Ferramenta melhor = animação e ritmo próprios:** cada tier de machado ou picareta tem o seu gesto. Na mineração, o tier também muda quantos ticks dura cada golpe.
- **NPCs** usam o mesmo esquema com um pacote menor: parado, andar, atacar, defender, morrer. Há um conjunto padrão por tipo de corpo para quem não tem o próprio.
- **Rosto no diálogo:** expressões (feliz, triste, bravo, pensativo) e boca falando.

## Parte B — Catálogo: tudo o que um MMO clássico anima

As categorias são universais. **Os gestos e nomes do Ravenscape são nossos.**

| Categoria | O que existe | Quando entra no Ravenscape |
|---|---|---|
| Locomoção base | parado (respirando), virar, andar e correr nas 4 direções, lento | **Boneco v2 (agora)** |
| Coleta | cortar e minerar (cada tier com gesto e ritmo), acender fogo; depois pescar (rede, vara, arpão, armadilha), colher, tosquiar | cortar/minerar/fogo **agora**; o resto no Patch 6 |
| Itens e mundo | pegar do chão, pegar de uma mesa, abrir porta, puxar alavanca, usar banco | Patch 3 |
| Consumo | comer, beber, enterrar ossos, espalhar cinzas | Patch 3 e 4 |
| Combate corpo a corpo | postura por família de arma, golpe por estilo (3 ou 4), bloqueio, morte, especial | Patch 4 |
| Distância e magia | disparar (arco, besta, arremesso), conjurar com e sem cajado, projétil, impacto, falha | Patch 5 |
| Produção | cozinhar (fogo, fogão), fundir, forjar na bigorna, entalhar, curtir, fiar (o objeto gira), artesanato | Patch 6 |
| Deslocamento e obstáculos | subir e descer escada, escalar muro, pular vala, atravessar tronco, pular pedras, corda, passagem estreita | Patch 7 e 8 (atalhos de agilidade são proposta à parte) |
| NPCs | parado, andar, atacar, defender, morrer, com padrão por tipo de corpo | Patch 4 e 7 |
| Diálogo | rosto com expressões e fala | Patch 7 |
| Feedback | efeito de subir de nível, hit splat, barra de vida, texto sobre a cabeça | parte já existe; o resto nos Patches 3 e 4 |
| Viagem | teleporte em fases, com efeito | depois do Patch 10 (proposta) |
| Social | emotes (o jogo estudado tem 56, alguns em loop, alguns liberados por conquista) | conquistas ficam depois do Patch 10; uma lista própria pequena pode vir como proposta |

## Parte C — Lições do histórico (bugs que eles tiveram e nós evitamos de saída)

| O que aconteceu lá | Nossa regra |
|---|---|
| Boneco em pose de manequim enquanto a animação carregava | O boneco sempre começa na pose "parado", e há teste para isso. |
| Morte "levantava" antes do corpo sumir, e animação de morte travava | Ação de uma volta só segura o último quadro até o servidor remover a entidade. |
| NPC andava no mesmo tick em que renascia (teleporte visível) | Ao aparecer, encaixa direto no tile, sem deslizar (já fazemos). |
| Caminho da corrida reconstruído errado | Já mandamos o tile do meio (`RunVia`). |
| Sons tocando duas vezes | Um evento de som por quadro de impacto, disparado uma vez. |
| Comida comida que continuava no inventário | Inventário só muda pelo serviço central, nunca mexendo no objeto direto (Patch 3). |
| Troca perdendo item | Conferir o espaço antes e restaurar tudo se falhar (Patch 3 e 9, junto com o escrow). |
| NPC virado para o lado errado; ângulo de interação errado | Teste de direção para as 8 direções. |
| Personagem afundando no terreno em ladeira | A altura vem do triângulo do tile, não de média (quando houver relevo). |

## Parte D — Sistemas do mundo (árvore até quest)

Visto em 2026-11-30 e confirmado agora:
- **Coleta:**
  - o teste de sucesso acontece a cada N ticks;
  - a ferramenta dá precisão e ritmo;
  - a árvore esgota com 1 chance em N e vira toco;
  - o retorno é aleatório dentro de uma faixa;
  - o ponto de pesca muda de lugar sozinho;
  - roubar pode atordoar.
- **Objetos:**
  - porta fecha sozinha depois de um tempo;
  - escadas, alçapões e passagens ficam em tabelas de dados (origem, destino, ação, se anima).
- **Ações:**
  - fila com grupos e espera;
  - a interação com objeto acontece no tick seguinte;
  - a ação é interrompida ao andar, conforme a regra dela.
- **Combate** em uns 11 módulos: alvo, alcance, ataque, acerto, dano adiado, revide, consumíveis, movimento. Mais detalhes na `REFERENCIA_COMBATE.md`.
- **Morte** por fases de tick, com foto do estado no instante da morte; o loot vai para quem deu mais dano.
- **Loja:** estoque que volta com o tempo. **Drop:** tabelas sempre / principal / extra.
- **Banco:** abas e marcadores de espaço.
- **Quest:**
  - estágio numérico;
  - diário reescrito por estágio;
  - requisitos;
  - recompensa em pergaminho.
- **Extras:** registro de coleções, mascotes, música por região, plugins de conforto (marcar tile, itens no chão por valor).
- **Pontos fracos deles (não copiar):**
  - dados fixos no código;
  - sorteio sem semente;
  - arquivos de 1.500+ linhas;
  - testes soltos.

## Parte E — O que o Boneco v2 implementa agora

- **Esqueleto:**
  - quadril, tronco e cabeça;
  - ombro → cotovelo → mão;
  - quadril → joelho → pé.

  Peças rígidas numa malha só, com 1 draw call por personagem.
- **Duas camadas:** o movimento comanda as pernas e o balanço; a ação comanda braços e tronco quando está ativa. Toda troca de animação é suavizada.
- **Movimento:**
  - parado (respiração e peso);
  - virar no lugar;
  - andar e correr com pose própria;
  - andar de lado e de costas.

  A direção relativa segue a A3, com giro limitado.
- **Pés plantados** (o que o sistema clássico não tinha, porque as animações eram gravadas à mão):
  - o pé de apoio fica fixo no chão e a perna o alcança por cinemática inversa;
  - o calcanhar toca primeiro, o pé sai pela ponta, e o quadril desce só o necessário;
  - de lado, é passo-junta, sem cruzar as pernas;
  - numa curva, o quadril vira primeiro (até 45°) e o tronco acompanha;
  - a corrida é decidida pelo servidor, não pela velocidade de recuperação;
  - os pés seguem a direção real do movimento, inclusive em diagonal.
- **Andar contínuo:**
  - o boneco percorre a fila de tiles mirando chegar 1,1 tick depois, então nunca para entre dois passos;
  - uma pausa curta não vira "parado".
- **Ações:**
  - cortar, minerar e acender fogo (ajoelhado);
  - cada quadro com seu ritmo, e o som no quadro do impacto;
  - ferramenta na mão só durante a ação;
  - interrompida ao andar.
- **Lógica em `src/Shared/Animation/`**, sem Godot e com testes. O cliente só desenha a pose. A folha `--anim-sheet` mostra cada animação lado a lado.

**Fica para depois:**
- posturas por arma, golpes, bloqueio e morte (Patch 4);
- movimento forçado e obstáculos (Patch 7 e 8);
- rosto no diálogo (Patch 7);
- emotes (proposta).
