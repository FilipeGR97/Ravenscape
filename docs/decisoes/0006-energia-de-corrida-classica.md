# 0006 — Energia de corrida clássica

- **Data:** 2026-11-28
- **Status:** aceita (pedido do dono do projeto)
- **Patch:** 2.5, etapa 4 (junto com o minimapa e os orbes)
- **Resolve:** conflito 9 do plano (`PLANO_DO_PROJETO.md`, seção 17)

## Contexto

O plano (seção 6) previa "correr/andar com gasto de energia". O estudo de combate (`REFERENCIA_COMBATE.md`, B3) propunha andar e correr grátis, com estamina só para Esquiva e Corrida Rápida. O dono escolheu o modelo clássico.

## Decisão

1. **Orbe de corrida** colado ao minimapa, com a porcentagem de energia. Clicar liga e desliga a corrida.
2. **Andar:** 1 tile por tick, grátis. **Correr:** 2 tiles por tick, gasta energia por tile corrido.
3. **A energia recupera** sempre que o personagem não está correndo (andando, parado ou coletando), mais rápido parado.
4. **Ao chegar a zero, a corrida desliga sozinha** e o personagem segue andando. Para voltar a correr, o jogador liga de novo (precisa de energia acima de zero).
5. **Todos os números ficam em `data/`** (`data/world/run_energy.json`): energia máxima, gasto por tile, recuperação por tick.
6. A simulação decide tudo (energia, velocidade, desligar no zero). O cliente só mostra o orbe e envia o pedido de ligar ou desligar.
7. **Peso do equipamento e Agilidade** ainda não existem. Quando existirem, entram como modificadores do gasto e da recuperação, nos dados.
8. A **estamina de combate** (Esquiva, Corrida Rápida, B3) continua sendo uma barra separada, atrás de chave, se for aprovada no Patch 5.

## Consequências

- O movimento ganha uma escolha constante (correr agora ou guardar fôlego), como no estilo clássico.
- O save passa a guardar a energia e o estado da corrida (migração do schema).
- Bots continuam andando; correr para bots fica para quando houver comportamento de bot mais rico.
