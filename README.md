# Ravenscape

> Um MMORPG 3D medieval de mundo aberto. Sem classes. Você é o que você treina.

**Status:** em planejamento. Nenhum patch jogável ainda. **Primeira fase: single-player offline, com NPCs e bots.** O online fica para muito depois, sem rede, login ou servidor dedicado por enquanto. Veja o roadmap em [`docs/PLANO_DO_PROJETO.md`](docs/PLANO_DO_PROJETO.md).

---

## Nota de design: evoluir sem repetir o erro do EoC

No fim de 2012, o RuneScape trocou o combate clássico pelo *Evolution of Combat*. Muitos jogadores não gostaram, houve petições e protestos, e uma parte grande da comunidade saiu. O erro não foi mudar, foi **trocar o coração do jogo de uma vez, ignorando o feedback e sem opção de voltar**.

O Ravenscape mantém a **essência** do combate e da progressão clássicos e **melhora por cima**, sem substituir o núcleo.

- O Claude e qualquer agente do projeto **devem propor inovações**, desde que respeitem os pilares e a arquitetura.
- Toda inovação é **aditiva**, entra **por proposta** (`docs/propostas/`), **atrás de uma chave** que permite desligar, e é **testada com jogadores** antes de oficializar.
- A meta é **segurar o jogador por horas sem enjoar**: variedade, metas curtas, médias e longas, progressão lenta com sensação de avanço e desafios que exigem habilidade, não só tempo.

Detalhes completos na seção 0 de [`docs/PLANO_DO_PROJETO.md`](docs/PLANO_DO_PROJETO.md).

---

## O que é o Ravenscape

Ravenscape é um MMORPG de fantasia medieval com a alma dos MMORPGs clássicos: um mundo grande e contínuo, onde o jogador faz o que quiser e cada ação alimenta a evolução do personagem.

Não existe escolha de classe. Quem quer ser guerreiro treina Força e Defesa e equipa armadura. Cansou? Compra um arco, treina Distância e vira arqueiro, sem criar outro personagem. **A identidade do personagem vem das habilidades que ele desenvolve.**

O jogo tem identidade própria: nome, lore, mapa, personagens, itens, arte e música originais. A inspiração é a **filosofia de design** dos MMORPGs clássicos, não o conteúdo de nenhum deles.

---

## Pilares do jogo

1. **Liberdade total.** Mineração, pesca, combate, quests, comércio ou tudo ao mesmo tempo. Nenhum caminho é "o certo".
2. **Progressão com significado.** Evolução lenta e recompensadora. Itens raros são raros de verdade. Nível alto representa dedicação.
3. **Mundo vivo e clicável.** Quase tudo pode ser examinado ou usado: árvores, rochas, portas, baús, NPCs. Cidades têm gente com nome, rotina e diálogo.
4. **Economia dos jogadores.** Quem minera, quem forja e quem luta dependem uns dos outros. Trade seguro, lojas e ralos de moeda mantêm a economia saudável.
5. **Risco e recompensa.** Cidades são seguras. A terra selvagem, as cavernas e as dungeons não são.
6. **Combate simples de aprender e tático de dominar.** Baseado em ticks, com estilos, equipamento, comida, ataques especiais e bosses com mecânicas.

---

## Tom e atmosfera

O clima muda conforme o lugar:

- **Cidades, vilas e estradas:** vivas e acolhedoras, com cores quentes e música calma.
- **Florestas:** misteriosas, com neblina e corvos ao fundo.
- **Terra selvagem (PvP), cavernas, dungeons e covis de boss:** sombrias, com pouca luz, música pesada e sensação de risco.

O **corvo** (*raven*) é o símbolo do mundo e aparece na lore, na heráldica e nos detalhes do ambiente.

---

## Como o jogo funciona

### Habilidades (sem classes)
Cada habilidade vai do nível 1 ao 99, com XP próprio. Catálogo completo em [`docs/HABILIDADES.md`](docs/HABILIDADES.md).

- **Combate:** Força, Defesa, Vida, Distância, Magia. Juntas definem o **Nível de Combate**.
- **Coleta:** Lenharia, Mineração, Pesca.
- **Produção:** Cozinha, Forja.
- **Vida no mundo:** Sobrevivência (fogueiras, acampamentos, rastros e armadilhas).
- **Depois da 1.0, uma por vez:** Artesanato, Herbalismo, Exploração, Agilidade, Runaria, Roubo. Mais tarde, a habilidade-assinatura **Corvaria** (corvos companheiros).

### Combate
- Clique em um inimigo e o personagem passa a atacar por **ticks** (a cada 600 ms).
- Triângulo de estilos: corpo a corpo, distância e magia, cada um forte contra um e fraco contra outro.
- Trocar equipamento durante a luta é uma decisão tática.
- Armas rápidas dão menos dano e mais frequência. Armas lentas, o contrário.
- Ataque especial com barra de energia.
- Posicionamento importa: linha de visão, distância, obstáculos.
- Bosses têm padrões, fases e ataques marcados no chão. Preparar comida, poções e equipamento é obrigatório.
- Números sobre a cabeça (*hit splats*) mostram dano, cura e bloqueios.

### Economia
- Inventário em slots, equipamento por categoria e banco persistente nas cidades.
- Trade direto entre jogadores com **dupla confirmação**.
- Lojas de NPC com estoque limitado.
- Cadeias de produção: minério → barra → equipamento, e peixe → comida.
- Registro (log) de toda movimentação de itens e dinheiro.

### PvP
Só existe na **terra selvagem**, uma zona claramente marcada, com regras próprias de risco e perda de itens. Nas outras áreas, não há PvP involuntário. Na fase offline, o PvP é contra jogadores simulados (bots).

### Mundo
Um único mapa contínuo, sem telas de loading entre regiões. A primeira versão tem uma região pequena e completa. O mapa cresce em patches, adicionando novas regiões sem mexer nas anteriores.

### Primeira região (versão inicial)
- Centro: cidade inicial com banco, loja, taverna, ferreiro e NPCs.
- Norte: floresta.
- Leste: área de mineração.
- Sul: rio e pesca.
- Oeste: monstros de nível baixo.
- Mais distante: pequena dungeon com boss.

---

## Visual e performance

- Fantasia 3D **estilizada** (low-poly com polimento moderno), nada de hiper-realismo.
- Câmera orbital em terceira pessoa, sempre centrada no jogador. Gira com o botão direito do mouse ou o teclado; zoom com a roda ou W/S. Movimento por clique.
- Iluminação por região (sem ciclo de dia e noite): clara nas vilas, escura na terra selvagem e em cavernas. Névoa, água, partículas e sombras.
- Meta: **60 FPS em PC modesto** (GTX 1650, 1080p, preset Médio), com presets Baixo, Médio e Alto. Medições em [`docs/PERFORMANCE.md`](docs/PERFORMANCE.md).

## Direção de arte

Detalhes em [`docs/art/`](docs/art/) (bíblia de arte, pipeline e roadmap de arte).

- **Medieval com toque futurista discreto** (arcano, nunca sci-fi), sem perder a essência clássica.
- **Regra do Brilho:** nada que o jogador usa brilha em repouso. Só acende ao usar poder, ataque especial ou feitiço.
- **Cada item, tier e região tem identidade e cores próprias** (cartão de identidade).
- **Desempenho vale mais do que gráfico de ponta.**
- Arte **feita com IA**, em pipeline com portões de aprovação do dono do projeto.
- Imagens de referência são **base, não réplica**: nunca viram asset nem entrada de IA, e ficam fora do repositório.
- Tom por região: acolhedor nas cidades, sombrio na terra selvagem, cavernas e dungeons.

---

## Tecnologia

| Área | Escolha |
|---|---|
| Cliente | Godot 4 (C#) |
| Servidor (simulação) | .NET 10 (LTS), autoritativo. Embutido no jogo na fase offline; processo separado só na fase online |
| Código compartilhado | Biblioteca `Shared` (regras, fórmulas, protocolo) |
| Salvamento | SQLite (arquivo local) |
| Dados do jogo | JSON em `data/` |
| Rede | Só na fase online (depois do Patch 10) |
| Plataforma inicial | PC (Windows) |

O servidor decide tudo: posição, combate, inventário, XP, drops e trades. O cliente só mostra o resultado e envia pedidos.

---

## Estrutura do repositório

```
ravenscape/
├── CLAUDE.md          # regras para o Claude Code
├── README.md          # este arquivo
├── docs/              # plano, spec completa, changelog, bugs, decisões
├── data/              # itens, monstros, NPCs, quests, habilidades, mundo (JSON)
├── src/
│   ├── Shared/        # regras e protocolo
│   ├── Server/        # servidor do jogo
│   └── Client/        # projeto Godot
├── tests/             # testes automáticos
└── tools/             # scripts de apoio
```

---

## Como rodar

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (versão fixada em `global.json`)
- [Godot 4.7.2 **.NET**](https://godotengine.org/download) (a versão com C#, não a padrão)

### Jeito fácil (clique duplo na pasta `tools/`)

| Arquivo | O que faz |
|---|---|
| `tools/testar.cmd` | Roda todos os testes e diz se passou |
| `tools/jogar.cmd` | Compila e abre o jogo |
| `tools/abrir-editor.cmd` | Abre o projeto no editor do Godot |
| `tools/validar-dados.cmd` | Confere os arquivos de `data/` (mapas etc.) |

### Controles
- **Clique esquerdo:** andar, abrir/fechar porta, cortar árvore ou minerar rocha (o personagem trabalha sozinho até o recurso acabar)
- **Clique numa tora do inventário:** acender uma fogueira
- **Shift+clique:** examinar (no mundo ou no inventário)
- **Ctrl+clique num item:** largar (por enquanto o item some)
- **Orbe de corrida** (ao lado do minimapa): liga ou desliga a corrida; a energia gasta correndo e volta andando ou parado
- **Clique no minimapa:** andar até lá; **roda do mouse sobre o minimapa:** zoom do minimapa
- **Clique na bússola:** virar a câmera para o norte
- **Botão direito segurado + mover o mouse:** girar a câmera em qualquer direção (o botão do meio também serve)
- **Setas ou A/D:** girar a câmera (setas para cima/baixo inclinam)
- **Roda do mouse ou W/S:** zoom
- **F3:** mostrar/esconder o painel de desempenho

### Comandos (na raiz do repositório)

```bash
dotnet build Ravenscape.slnx                # compila tudo
dotnet test --solution Ravenscape.slnx --results-directory tests/TestResults      # roda todos os testes
```

### Jogar
Abra `src/Client/project.godot` no Godot .NET e aperte **F5**. Na fase offline a simulação do jogo roda dentro do próprio cliente; não há servidor para iniciar.

O save fica em `%APPDATA%\Ravenscape\saves\ravenscape.db`.

---

## Roadmap resumido

| Patch | Foco |
|---|---|
| 0 | Fundação: estrutura, testes, cliente ligado à simulação embutida, save mínimo |
| 1 | Mundo e movimento: câmera, clique para andar, colisão |
| 2 | Habilidades, XP, inventário, Lenharia, Mineração e fogueira |
| 2.5 | Look-dev da Região 1: portão de qualidade da arte |
| 3 | Itens, banco, loja e persistência |
| 4 | Combate base, loot e morte |
| 5 | Distância, magia e combate dinâmico |
| 6 | Produção: pesca, cozinha, fundição e forja |
| 7 | NPCs, diálogos e primeira quest |
| 8 | Dungeon e boss |
| 9 | Bots, trade e PvP (offline) |
| 10 | Polimento e teste fechado |

Detalhes completos em [`docs/PLANO_DO_PROJETO.md`](docs/PLANO_DO_PROJETO.md).

---

## Princípios de desenvolvimento

- **Poucos bugs vale mais que muitas features.** Bug grave aberto bloqueia feature nova.
- **Código limpo e modular**, com um sistema por pasta e arquivos pequenos.
- **Todo sistema novo vem com testes.**
- **Tudo orientado a dados**: itens, monstros e quests não ficam no código.
- **Um patch por vez**, sempre jogável e testado antes do próximo.
- Cada patch atualiza `docs/CHANGELOG.md` e `docs/BUGS.md`.

---

## Propriedade intelectual

Ravenscape é um projeto original. Não usa nomes, mapas, itens, músicas, arte ou textos de outros jogos. Todo asset de terceiros deve ter licença registrada em `docs/licencas.md`.

---

## Licença

A definir.
