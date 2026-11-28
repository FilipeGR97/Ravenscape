# LEIA PRIMEIRO — Instruções para o Claude Code (Direção de Arte)

Você está no **Patch 1 — Mundo e movimento** do Ravenscape. **Continue o Patch 1.** Este pacote adiciona a **direção de arte** e a **trilha de arte** ao projeto. Ele **não** muda o escopo do Patch 1, exceto pelos itens da seção 3.

---

## 1. O que ler (nesta ordem)

1. `docs/art/ART_BIBLE.md` — direção visual, regras e orçamentos de desempenho.
2. `docs/art/ART_PIPELINE.md` — como a arte é produzida (IA + limpeza + validação).
3. `docs/art/ART_ROADMAP.md` — arte por patch, incluindo o novo **Patch 2.5 (Look-dev)**.
4. `docs/art/references/REFERENCES.md` — **e abra cada imagem** em `docs/art/references/` para vê-las. Elas são só **referência de direção**.

Depois, releia `CLAUDE.md`, `README.md` e `docs/PLANO_DO_PROJETO.md` e identifique conflitos com o que acabou de ler.

---

## 2. Decisões do dono do projeto (não mude sem pedir)

1. **Medieval com toque futurista discreto** (arcano-tecnológico), sem perder a essência clássica.
2. **Brilho e energia só em uso.** Nada brilha em repouso (armas, armaduras, ferramentas). Só acende ao usar **poder, ataque especial ou feitiço**.
3. **Cada item, tier e região tem identidade e cores próprias** (cartão de identidade).
4. **Desempenho vale mais do que gráfico de ponta.**
5. Arte **feita com IA**, em pipeline com portões de aprovação do dono.
6. Referências são **base, não réplica**. **Proibido** usá-las como asset ou como entrada de IA.
7. Tom por região: acolhedor nas cidades, **sombrio** na terra selvagem, cavernas e dungeons.
8. O jogo é **single-player offline primeiro** (já está no plano). Nada de rede.

---

## 3. O que fazer agora (ordem)

### A. Documentação (não mexe no código do jogo)
1. **Atualizar `README.md`:** adicionar uma seção curta **"Direção de arte"** (resumo das decisões acima, com link para `docs/art/`). Não reescrever o resto.
2. **Atualizar `docs/PLANO_DO_PROJETO.md`:**
   - Adicionar a **trilha de arte** (resumo de `ART_ROADMAP.md`) e o **Patch 2.5 — Look-dev da Região 1** entre os patches 2 e 3, com "pronto quando" (portão de qualidade aprovado pelo dono + desempenho dentro do orçamento).
   - Em cada patch, acrescentar a linha **"Entrega de arte"** correspondente.
   - Atualizar a seção 11 (Gráficos e performance): **estilizado, sem PBR pesado**, conforme `ART_BIBLE.md`.
3. **Atualizar `CLAUDE.md`:** adicionar uma seção **"Arte e desempenho"** com as regras (Regra do Brilho, orçamentos, pipeline, proibição de usar referências como asset/entrada de IA, validação de assets, cartão de identidade). Manter o arquivo organizado.
4. **Criar `docs/PERFORMANCE.md`** com os orçamentos da `ART_BIBLE.md` (seção 12) e espaço para registrar medições.
5. **Criar `docs/licencas.md`** (se não existir) com a estrutura para registrar ferramentas, termos de uso comercial, assets de terceiros e data de verificação.
6. Registrar em `docs/CHANGELOG.md` a inclusão da direção de arte.

### B. Código (somente o que cabe no Patch 1)
Implementar **apenas**:
1. **Overlay de debug de desempenho** (FPS, draw calls, triângulos, memória de vídeo), alternável por tecla.
2. **Greybox em escala real** (1 tile = 1 m, personagem placeholder ≈ 1,8 m).
3. **Luz direcional com sombra em cascata + névoa básica**, para medir custo.
4. **Medir o baseline** e registrar em `docs/PERFORMANCE.md`, comparando com os orçamentos.

**Não faça** modelagem, texturas, ícones, interface final, vegetação, água ou perfis de atmosfera agora. Isso é do Patch 2 e do 2.5.

Se algum orçamento da `ART_BIBLE.md` parecer irrealista para o engine, **não ajuste sozinho**: crie `docs/propostas/NNNN-ajuste-de-orcamento.md` e espere aprovação.

---

## 4. Regras que continuam valendo

- **Servidor autoritativo, offline primeiro** (interface `IGameConnection`), sem rede nem PostgreSQL.
- Um patch por vez, testes a cada passo, CHANGELOG e BUGS atualizados.
- **Inovações só por proposta** (`docs/propostas/`) e atrás de chave.
- Se algo neste pacote **conflitar** com o que já foi feito no Patch 1, **pare e pergunte**, listando o conflito.

---

## 5. Ao terminar, responda com

1. O que foi criado/atualizado (lista curta).
2. O **baseline de desempenho** medido (FPS, draw calls, triângulos, máquina usada).
3. **Conflitos ou dúvidas** encontrados entre a documentação nova e o código/plano existentes.
4. O próximo passo recomendado (retomar o Patch 1 onde parou).
