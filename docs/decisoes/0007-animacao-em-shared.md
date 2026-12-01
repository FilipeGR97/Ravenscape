# 0007 — Lógica de animação em `src/Shared/Animation`

- **Data:** 2026-12-01
- **Status:** aceita (o dono aprovou criar a pasta)
- **Patch:** 2.5 (Boneco v2)

## Contexto

O Boneco v2 precisa de regras que dá para errar e que precisam de teste:
- o pé plantado não pode escorregar;
- os pés não podem se cruzar;
- o golpe soa uma vez por ciclo;
- o boneco não pode parar entre dois ticks.

O cliente Godot não tem projeto de testes, e testar dentro da engine é lento e frágil. O CLAUDE.md pede perguntar antes de criar pasta nova.

## Decisão

1. **A matemática da animação fica em `src/Shared/Animation/`, em C# puro, sem Godot:**
   - o seletor de movimento;
   - os passos com cinemática inversa;
   - as ações;
   - o animador de duas camadas;
   - o trilho de movimento entre ticks.
2. **O cliente só desenha:** `CharacterModel.ApplyPose` põe a pose no esqueleto, e `EntityView` passa a velocidade, a direção e o giro.
3. **Os testes ficam em `tests/Shared.Tests/Animation/`.**
4. **O servidor não usa essa pasta.** Nada dela decide resultado de jogo: é apresentação. A regra de ouro 2 continua: quem decide é a simulação.

## Consequências

- A animação ganha testes rápidos, sem abrir a engine.
- O `Shared` passa a ter código que só o cliente usa, separado por pasta. Se um dia pesar, a pasta pode virar um projeto próprio (`Ravenscape.Animation`) sem mudar o código.
- Ângulos usam uma única convenção, documentada em `Angles`: yaw positivo vira para a esquerda, e +X é a esquerda de quem olha para +Z. O cliente converte para a Godot num só lugar (`CharacterModel`).
