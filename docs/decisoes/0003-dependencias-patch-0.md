# 0003 — Dependências do Patch 0

- **Data:** 2026-11-28
- **Status:** aceita
- **Patch:** 0 — Fundação

## Microsoft.Data.Sqlite 10.0.15

- **Por quê:** o plano define SQLite como save. É o provedor oficial da Microsoft, leve (ADO.NET puro, sem ORM) e traz o binário nativo do SQLite pronto para Windows x64.
- **Alternativas descartadas:** Entity Framework Core (pesado demais para um save simples e esconde as transações); `System.Data.SQLite` (menos alinhado ao .NET moderno).
- **Validado:** o binário nativo carrega dentro do Godot 4.7.2 .NET (testado rodando o jogo).
- **Atenção futura:** conferir de novo no primeiro export do jogo (Patch 10), porque exportar pode mudar onde as DLLs nativas ficam.

## xunit.v3 4.0.3 (só nos projetos de teste)

- **Por quê:** framework de testes mais usado em .NET, com suporte nativo ao Microsoft.Testing.Platform, que é o runner padrão do `dotnet test` no .NET 10.
- `global.json` ativa esse runner (`"test": { "runner": "Microsoft.Testing.Platform" }`).

## Godot.NET.Sdk 4.7.2

- SDK do próprio Godot para o projeto C# do cliente. Versão igual à do editor.
