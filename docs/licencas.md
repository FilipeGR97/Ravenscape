# Licenças e origem

Toda biblioteca, ferramenta de IA e asset de terceiros precisa estar registrado aqui **antes** de entrar no projeto. Regras completas em `CLAUDE.md` (seção 14) e `docs/art/ART_PIPELINE.md` (seção 7).

## Bibliotecas

| Nome | Versão | Licença | Uso |
|---|---|---|---|
| Godot Engine (.NET) | 4.7.2 | MIT | Engine do cliente |
| Microsoft.Data.Sqlite | 10.0.15 | MIT | Save local em SQLite |
| SQLitePCLRaw (dependência do anterior) | — | Apache 2.0 | Binário nativo do SQLite |
| SQLite | — | Domínio público | Banco do save |
| xunit.v3 | 4.0.3 | Apache 2.0 | Testes automáticos (só nos projetos de teste) |

## Ferramentas de IA (arte, som, texto)

Registrar **antes do primeiro uso**. Planos gratuitos às vezes proíbem uso comercial; conferir.

| Ferramenta | Versão/modelo | Plano | Uso comercial permitido? | Quem é dono do resultado | Restrições | Link dos termos | Verificado em |
|---|---|---|---|---|---|---|---|
| *(nenhuma ainda)* | | | | | | | |

> A situação legal de arte gerada por IA varia por país e muda com o tempo. **Reverificar antes de qualquer lançamento comercial.** Prompts, seeds e versões de cada asset ficam em `src/Client/assets/manifest.json`.

## Assets (modelos, texturas, sons, música, fontes)

| Asset | Origem (ferramenta ou pacote) | Licença | Data | Onde é usado |
|---|---|---|---|---|
| `src/Client/icon.svg` | Ícone padrão gerado pela Godot | MIT | 2026-11-28 | Ícone provisório do projeto |

## Material que NÃO é asset

| Material | Situação |
|---|---|
| `docs/art/references/*.png` | Capturas de tela de outros jogos. **Só referência interna de direção.** Proibido usar como asset ou entrada de IA. **Fora do git** (`.gitignore`), porque o repositório é público. |
