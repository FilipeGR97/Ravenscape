# CLAUDE.md — Ravenscape

Este arquivo é lido automaticamente pelo Claude Code. Siga estas regras em todo o projeto.

## 1. Contexto

**Ravenscape** é um MMORPG 3D medieval de mundo aberto, sem classes (o personagem é definido pelas habilidades que treina), com combate em ticks, economia dos jogadores e PvP só na terra selvagem. Projeto **solo**, feito em **patches pequenos e testados**.

Leia antes de qualquer tarefa:
- `docs/PLANO_DO_PROJETO.md` (decisões, arquitetura, roadmap por patch)
- `README.md` (visão geral)
- `docs/HABILIDADES.md` (catálogo aprovado de habilidades e combate; **fonte de verdade** para habilidades, fórmulas e Nível de Combate)
- `docs/REFERENCIA_COMBATE.md` (estudo + proposta de combate, morte, PvP, hub, coleta Clássica/Ativa e minérios; números são valores iniciais para `data/`; a camada dinâmica e o Modo Ativo entram **atrás de chave**)
- `docs/REFERENCIA_ANIMACAO.md` (estudo de animação e sistemas de um MMO clássico: duas camadas, catálogo do que animar por patch, lições de bugs; só técnica, nada de conteúdo de terceiros)
- `docs/art/ART_BIBLE.md`, `ART_PIPELINE.md` e `ART_ROADMAP.md` (direção de arte, produção de arte e arte por patch)
- `docs/spec-completo.md` (spec longa, referência de longo prazo; **não** implementar tudo de uma vez). *Ainda não está no repositório.*

Idioma: conversar e escrever textos de jogo, documentação e commits em **português do Brasil**. Código, nomes de classes, variáveis e comentários técnicos em **inglês**.

## 2. Stack

- Cliente: **Godot 4** com **C#**, em `src/Client/`
- Servidor (simulação do jogo): **.NET 10 (LTS)**, **autoritativo**, em `src/Server/`. **Na fase offline roda embutido no jogo, sem rede.**
- Regras e protocolo compartilhados: `src/Shared/`
- Salvamento: **SQLite** (arquivo local). PostgreSQL só se/quando houver fase online.
- Dados do jogo: **JSON** em `data/`
- Pathfinding: **A\* próprio em grade de tiles**, o mesmo no cliente e no servidor (não usar NavMesh para validação)
- Tick do servidor: **600 ms**

Comandos oficiais (rodar na raiz do repositório):
```
build:    dotnet build Ravenscape.slnx
testes:   dotnet test --solution Ravenscape.slnx --results-directory tests/TestResults
servidor: não existe processo separado na fase offline; a simulação roda embutida no cliente
cliente:  abrir src/Client/project.godot no Godot 4.7.2 .NET e apertar F5
          (linha de comando: <Godot_v4.7.2-stable_mono_win64.exe> --path src/Client)
dados:    dotnet run --project tools/DataValidator   (rodar antes de commitar mudanças em data/)
```
- Atalhos de clique duplo para o dono do projeto: `tools/testar.cmd`, `tools/jogar.cmd`, `tools/abrir-editor.cmd`, `tools/validar-dados.cmd` (Godot em `%USERPROFILE%\Godot\...` ou na variável `RAVENSCAPE_GODOT`).
- SDK fixado em `global.json` (.NET 10, runner de testes Microsoft.Testing.Platform).
- `Ravenscape.slnx` (raiz) tem todos os projetos. `src/Client/Ravenscape.Client.sln` existe só para o editor do Godot.
- Save local do jogo: `%APPDATA%\Ravenscape\saves\ravenscape.db`.

## 3. Regras de ouro

1. **Poucos bugs vale mais que muitas features.** Bug P0 ou P1 aberto bloqueia feature nova.
2. **Servidor decide tudo.** Posição, combate, XP, inventário, drops, trade, economia. O cliente nunca decide resultado de jogo, só exibe e envia pedidos.
3. **Orientado a dados.** Itens, monstros, NPCs, quests, habilidades e loot ficam em `data/`. Nunca colocar esses valores fixos no código.
4. **Código limpo e modular.** Um sistema por pasta. Arquivo com mais de ~300 linhas pede divisão. Nada de "script gigante". Módulos conversam por interfaces, sem depender do interior uns dos outros.
5. **Regras de jogo ficam em `Shared`** (fórmulas de combate, tabela de XP, regras de requisitos). Fonte única da verdade, fácil de testar sem abrir a engine.
6. **Todo sistema novo vem com testes.** Sem teste passando, a tarefa não está pronta.
7. **Identidade própria.** É proibido usar nomes, mapas, itens, textos, músicas ou arte de RuneScape ou de qualquer jogo existente. Inspiração é a filosofia de design, não o conteúdo.
8. **Pequeno em escala, completo em sistemas.** Preferir um pedaço pequeno e polido a muita coisa pela metade.
9. **Offline primeiro, online muito depois.** O jogo começa **single-player**: só o dono do projeto joga, com NPCs e **bots** (jogadores simulados). Nem alpha existe ainda. **Não implementar rede, login, contas, servidor dedicado nem PostgreSQL** até a fase online. Mas **manter a separação**: o cliente conversa com a simulação por uma interface (ex.: `IGameConnection`), com implementação **local** agora e **de rede** depois. A simulação nunca depende da Godot. Assim o online entra no futuro sem reescrever o jogo.

## 4. Nota de design: não repetir o erro do EoC

O RuneScape perdeu muitos jogadores ao trocar o combate clássico de uma vez (Evolution of Combat, 2012), ignorando o feedback e sem opção de voltar. O Ravenscape mantém a **essência clássica** (clique, ticks, habilidades sem classe, progressão lenta e significativa) e **melhora por cima**.

**Você deve propor inovações**, não só executar o que está escrito. Siga este processo:

1. A ideia **respeita os pilares e a arquitetura**. Se quebra um pilar, não entra.
2. É **aditiva**, nunca substitui o núcleo.
3. Vira um arquivo em `docs/propostas/NNNN-titulo.md` com: problema que resolve, descrição, como respeita os pilares, riscos, como medir se funcionou, como desligar.
4. **Não implementar sem aprovação do dono do projeto.**
5. Quando aprovada, entra **atrás de uma chave de configuração** (feature flag) que permite desligar.
6. Mudanças de gameplay passam por teste com jogadores antes de oficializar.

Regra de bolso: *"isso ainda é o meu jogo, só que melhor"* serve. *"Mudaram tudo"* precisa ser repensado.

**Meta de retenção:** segurar o jogador por horas sem enjoar, com variedade, metas curtas/médias/longas, progressão lenta com sensação constante de avanço e desafios que exigem habilidade, não só tempo. Sem grind artificial.

## 5. Estrutura de pastas

```
CLAUDE.md  README.md
docs/        plano, spec, CHANGELOG, BUGS, decisoes/, propostas/, licencas.md
data/        items/ monsters/ npcs/ skills/ quests/ loot_tables/ world/
src/Shared/  protocolo, regras, fórmulas, modelos
src/Server/  Core/ World/ Players/ Skills/ Inventory/ Combat/ Npcs/ Quests/ Economy/ Persistence/
src/Client/  projeto Godot (scenes/, scripts/, assets/, ui/)
tests/       Shared.Tests/ Server.Tests/ Integration.Tests/
tools/       scripts de apoio
```

Coloque cada coisa na pasta do seu sistema. Se não houver pasta adequada, pergunte antes de criar uma nova.

## 6. Convenções de código

- C#: `PascalCase` para tipos e métodos, `_camelCase` para campos privados, `camelCase` para variáveis locais. Um tipo público por arquivo.
- Nomes claros em inglês. Sem abreviações obscuras.
- Funções curtas e com uma responsabilidade. Evitar estado global.
- Sem números mágicos: valores de balanceamento vão para `data/` ou constantes nomeadas em `Shared`.
- O nome do jogo fica em **uma única constante** (para troca fácil se houver conflito de marca).
- Tratar erros de forma explícita. Nunca engolir exceção em silêncio. Logar com contexto.
- Comentários explicam o **porquê**, não o óbvio.

## 7. Servidor, rede e segurança

- Mesmo offline, a validação acontece na simulação, do mesmo jeito que seria com rede (assim nada precisa ser reescrito depois).
- Validar **toda** ação recebida do cliente: alcance, requisitos, posse de item, cooldown/ticks, rate limit.
- Ordem fixa de processamento por tick, documentada e testada: entradas → movimento → NPCs → combate → habilidades → saves → envio de estado.
- Operações de **inventário, banco, trade e loot** rodam em **transações** e com proteção contra duplicação.
- **Logs** de economia, trade e combate desde o Patch 3.
- Salvar periodicamente e ao desconectar. Falha de save nunca perde progresso em silêncio.
- Nada importante depende só do cliente.

## 8. Dados e conteúdo

- Todo item, monstro, NPC, quest e habilidade tem `id` estável (string, minúsculo, com underscore). **Nunca reutilizar ou renomear ids já existentes** sem migração.
- Existe validação de dados em `tools/` (ids únicos, referências existentes, campos obrigatórios). Rodar antes de commitar mudanças em `data/`.
- Textos de jogo (diálogos, "Examinar", quests) em português do Brasil, em arquivos de dados.
- Tiers de equipamento precisam de **identidade própria**, não só números maiores.

## 9. Política de bugs

| Prioridade | Exemplo | Regra |
|---|---|---|
| P0 | Duplicação/perda de item ou dinheiro, crash do servidor, save corrompido | Para tudo e corrige primeiro |
| P1 | Sistema principal quebrado (combate, banco, trade) | Bloqueia feature nova |
| P2 | Bug visível, mas contornável | Corrigir no patch atual ou no seguinte |
| P3 | Detalhe visual ou de texto | Fila de polimento |

- Todo bug corrigido ganha um **teste de regressão**.
- Registrar em `docs/BUGS.md` (id, prioridade, descrição, como reproduzir, status).

## 10. Fluxo de trabalho

1. Identifique o **patch atual** no plano. **Não implemente nada fora dele.**
2. Faça um **plano curto** antes de codar e apresente ao dono do projeto quando houver decisão relevante.
3. Uma branch por patch (`patch/pN-nome`). Commits pequenos, com mensagens em português no imperativo (ex.: `Adiciona A* em grade de tiles`).
4. Implemente em passos pequenos. **Rode os testes a cada passo.**
5. Peça revisão ao subagente **revisor** antes de finalizar.
6. Atualize `docs/CHANGELOG.md` e `docs/BUGS.md`.
7. Entregue um resumo curto: o que mudou, como testar manualmente, o que ficou pendente.

### Subagentes sugeridos
- **revisor:** lê o diff e procura bugs, brechas de segurança e quebra de arquitetura.
- **qa:** escreve e roda testes e tenta quebrar o sistema (duplicar item, flood de pacotes, desconexão no meio do trade).
- **balanceador:** confere XP, drops, preços e números de combate contra a economia.
- **conteudo:** escreve falas de NPC, descrições de "Examinar" e quests em português.

## 11. Definição de pronto (para qualquer tarefa)

- [ ] Funciona de ponta a ponta no jogo, validado pelo servidor.
- [ ] Testes automáticos escritos e passando.
- [ ] Sem regressão nos testes existentes.
- [ ] Dados em `data/`, sem valores fixos no código.
- [ ] Feedback visual e sonoro quando for ação do jogador (animação, som, XP, item).
- [ ] CHANGELOG e BUGS atualizados.
- [ ] Nenhum asset de origem desconhecida (licença registrada em `docs/licencas.md`).

## 12. O que NÃO fazer

- Não implementar tudo da spec de uma vez.
- Não colocar lógica de jogo no cliente.
- Não criar um arquivo gigante com vários sistemas.
- Não implementar rede, login, contas ou PostgreSQL antes da fase online.
- Não mudar o núcleo do jogo (combate por ticks, habilidades sem classe, progressão lenta) sem proposta aprovada.
- Não copiar conteúdo de RuneScape ou de outros jogos.
- Não adicionar dependência nova sem justificar e registrar em `docs/decisoes/`.
- Não implementar casas, clãs, leilão, conquistas, clima ou eventos de mundo antes do Patch 10 (ver "Fora do escopo agora" no plano).
- Na dúvida entre duas abordagens relevantes, **pergunte** em vez de assumir.

## 13. Patch atual

> **Patch 2.5 — Look-dev da Região 1 (portão de qualidade).** Transformar o protótipo em algo bonito e coerente e **travar o estilo** antes de produzir arte em volume: Style Lock Sheet e Prompt Base, perfis de atmosfera, vegetação e água, tochas e fogueiras, terreno com camadas, UI skin v1 e "tiro de herói" (sem ciclo de dia e noite: a luz muda pelo lugar) (ver `docs/art/ART_ROADMAP.md`). **Pronto quando:** o dono aprova as 3 capturas (cidade, floresta, selvagem) e o desempenho fica dentro do orçamento nos 3 presets.

**Status (2026-11-30):** todas as entregas prontas e medidas. Falta só a aprovação do dono das capturas em `docs/art/STYLE_LOCK.md`.

Patches concluídos: **Patch 0 — Fundação**, **Patch 1 — Mundo e movimento**, **Patch 2 — Habilidades e coleta** (todos em 2026-11-28).

Atualize esta seção a cada patch concluído.

## 14. Arte e desempenho

Fonte: `docs/art/`. Decisões do dono do projeto, **não mudar sem pedir**:

- **Estilo:** low-poly estilizado com aparência pintada à mão, medieval com **toque arcano discreto** (nunca sci-fi). Atlas de paleta + gradientes, **sem PBR pesado nem normal maps complexos**.
- **Regra do Brilho:** nada que o jogador usa (armas, armaduras, ferramentas, joias) emite luz em repouso. Runas existem "apagadas" (máscara emissiva em 0) e acendem só ao usar poder, ataque especial ou feitiço, na `power_color` do item. Exceções: só fontes de luz do mundo (tochas, fogueiras, cristais de ambiente).
- **Cartão de identidade:** todo item relevante tem, em `data/items/`, família/silhueta, material, 3 cores, detalhe assinatura, cor de poder e região. Item sem cartão não entra. Tiers se distinguem por silhueta + material, não só por cor.
- **Orçamentos:** `docs/art/ART_BIBLE.md`, seção 12 (meta: 60 FPS numa GTX 1650, 1080p, preset Médio). Medições em `docs/PERFORMANCE.md`. Se um orçamento parecer irrealista, **não ajustar sozinho**: criar proposta em `docs/propostas/`.
- **Técnicas obrigatórias:** MultiMesh/instancing para o que se repete, LOD, atlas de material, culling, pool de objetos, shaders simples, presets Baixo/Médio/Alto.
- **Pipeline de arte com IA** (`docs/art/ART_PIPELINE.md`): cartão → conceito aprovado pelo dono → 3D → limpeza por script em `tools/art/` → validação automática (`tools/art/validate_assets`) → registro em `assets/manifest.json` e `docs/licencas.md`. **Asset que falha na validação não entra.**
- **Nenhuma arte em volume antes do portão de qualidade do Patch 2.5.**
- **Imagens e vídeo de referência** (`docs/art/references/`, ver `REFERENCES.md` e `VIDEO_REFERENCIA.md`): capturas de outros jogos, **só uso interno**. **Proibido** usá-las como textura, modelo, ícone, fundo de UI ou **entrada de ferramenta de IA**. Ficam fora do git (o repositório é público).
- Antes de usar qualquer ferramenta de IA, registrar em `docs/licencas.md` os termos de uso comercial, a propriedade dos resultados e a data da verificação.
- Escala: 1 unidade = 1 m; personagem ≈ 1,8 m. Nomes de asset `tipo_nome_variante_lodN` em `src/Client/assets/{props,items,characters,monsters,ui,vfx}/`.
