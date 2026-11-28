# 0005 — Look-dev da Região 1 com arte procedural

- **Data:** 2026-11-28
- **Status:** aceita (decisão do dono do projeto)
- **Patch:** 2.5 — Look-dev da Região 1

## Contexto

O pipeline de arte (`docs/art/ART_PIPELINE.md`) prevê arte feita com IA e portões de aprovação do dono. O Claude Code, que implementa o projeto, **não gera imagens nem modelos 3D por IA**. O Patch 2.5 precisa travar o estilo visual antes da produção em volume.

## Decisão

1. **A arte do look-dev é procedural, feita em código:** terreno, vegetação, árvores, rochas, casas modulares, água, céu, névoa, luz por região e a moldura da interface. **Sem ciclo de dia e noite** (decisão do dono): a luz muda pelo lugar. O alvo é o clima e a leitura das referências (`docs/art/references/`), nunca a cópia delas.
2. **O Style Lock Sheet sai de capturas da nossa própria arte procedural**, aprovadas pelo dono, mais as paletas por região.
3. **IA entra depois**, só para peças de destaque, seguindo o pipeline (ferramenta registrada em `docs/licencas.md`, conceito aprovado antes de modelar).
4. **O mundo único cresce para a Região 1** (256×256 tiles): cidade no centro, floresta ao norte, mineração a leste, rio ao sul e terra selvagem marcada depois do rio.

## Consequências

- Nenhum asset de terceiros e nenhuma licença pendente no 2.5.
- Estilo coeso por construção (tudo sai do mesmo gerador), e cada peça nasce dentro do orçamento de desempenho.
- O limite de qualidade é o que dá para fazer com formas simples, cor e luz. É exatamente a direção "low-poly estilizado, atmosfera antes de geometria" da bíblia de arte.
