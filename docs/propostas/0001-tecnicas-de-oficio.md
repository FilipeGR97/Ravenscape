# Proposta 0001 — Técnicas de Ofício (um único modo de coleta, com poderes por nível)

- **Status:** ❌ **recusada pelo dono do projeto em 2026-11-28.**
  > Decisão: habilidades que não são de combate são **point-and-click puro**. Um clique e o personagem trabalha sozinho; quando o recurso esgota, **continua sozinho** no próximo recurso igual por perto. **Botões e poderes ficam só no combate** (magias e ataques especiais liberados por nível). A ideia de barra de 9 atalhos e de técnicas por nível migra para o combate (Patches 4 e 5).
- **Data:** 2026-11-28
- **Patch:** 2 (Lenharia, Mineração e fogueira); depois se estende a Pesca, Cozinha, Forja e Sobrevivência
- **Chave:** `gatheringTechniques` em `data/config/features.json` (ligada por padrão)

## Problema

Coleta clássica é "clicar e esperar". É relaxante, mas vira massante em sessões longas e não pede habilidade do jogador, o que vai contra a meta de retenção do plano. A `REFERENCIA_COMBATE.md` (parte C) propõe dois modos, Clássico e Ativo. **O dono do projeto não quer dois modos:** quer um só, em que o jogador **aperta botões para soltar poderes** que ficam disponíveis conforme o nível.

## Descrição

**Um único modo.** Ele tem duas camadas, e a de baixo funciona sozinha:

1. **Base (sempre igual):** clicar no recurso e o personagem trabalha sozinho, uma tentativa a cada N ticks. A chance de sucesso depende do nível e da ferramenta. Quem não apertar nenhum botão progride normalmente.
2. **Técnicas (por cima):** cada habilidade de coleta tem **técnicas** liberadas em certos níveis. Elas ficam na **barra de 9 atalhos** (teclas 1–9) e são usadas durante a coleta.

### Foco: o recurso das técnicas
- Cada coleta bem-sucedida enche a barra de **Foco** (0–100).
- Cada técnica gasta Foco. Não existe recarga escondida: o ritmo vem de coletar, juntar Foco e gastar na hora certa.
- O Foco zera quando você para de coletar por um tempo (valor em JSON), então ele não serve para "guardar" entre atividades.

### Ponto fraco: o momento certo
- Durante a coleta, às vezes aparece um **ponto fraco** no recurso (um veio na rocha, uma rachadura no tronco). Ele fica visível por **2 ticks**.
- Usar certas técnicas **dentro dessa janela** dá um bônus maior. Fora dela, a técnica ainda funciona, só que no efeito básico.
- Pela **Regra do Brilho**, o ponto fraco só aparece durante a ação e some ao terminar.

### Técnicas propostas para o Patch 2 (nomes provisórios)

| Habilidade | Nível | Técnica | Foco | Efeito |
|---|---|---|---|---|
| Lenharia | 1 | **Golpe Firme** | 25 | A próxima tentativa acerta com certeza |
| Lenharia | 15 | **Corte no Veio** | 40 | No ponto fraco: +1 tora e XP em dobro nessa tora. Fora dele: igual ao Golpe Firme |
| Lenharia | 30 | **Ritmo de Lenhador** | 60 | Por 10 ticks, tentativas 1 tick mais rápidas |
| Mineração | 1 | **Pancada Certeira** | 25 | A próxima tentativa acerta com certeza |
| Mineração | 15 | **Abrir a Fissura** | 40 | No ponto fraco: +1 minério. Fora dele: igual à Pancada Certeira |
| Mineração | 30 | **Ler a Pedra** | 60 | Por 20 ticks, a rocha não se esgota na próxima extração |
| Sobrevivência | 1 | **Soprar as Brasas** | 20 | A fogueira acende na primeira tentativa |

As técnicas de níveis mais altos (variantes "Pura" e "Reta", veios ricos) entram em patches seguintes, na mesma estrutura.

## Como respeita os pilares

- **Aditiva:** o núcleo (clique, ticks, chance por nível e ferramenta) não muda. Sem apertar nada, o jogo é o clássico.
- **Habilidade do jogador, não só tempo:** ler o ponto fraco e gastar Foco na hora certa é uma decisão ativa.
- **Desbloqueios frequentes:** cada técnica nova é um marco de nível, como pede o catálogo ("algo novo a cada poucos níveis").
- **Servidor decide tudo:** o cliente só envia "usar técnica X". A simulação confere nível, Foco, alvo e janela do ponto fraco, e só ela sorteia o resultado.
- **Dados, não código:** técnicas, custos, níveis e efeitos ficam em `data/skills/techniques/*.json`.
- **Mesma barra do combate:** a barra de 9 atalhos é a mesma que o combate vai usar (`REFERENCIA_COMBATE.md`, B3).

## Riscos

| Risco | Mitigação |
|---|---|
| Virar obrigatório (quem não usa fica muito atrás) | Teto de ganho: com uso ótimo, no máximo **+20% de XP/h** sobre a base. Medido por simulação |
| Spam de teclas cansativo | O custo em Foco limita o uso a uma técnica a cada ~8–15 ticks |
| Ficar parecido demais com o "EoC" | Nada de habilidades em recarga girando sozinhas; o núcleo continua sendo tick + clique |
| Exploit (usar técnica sem coletar) | Técnica só vale com uma ação de coleta em andamento no mesmo alvo (validado no servidor) |

## Como medir se funcionou

- **Simulação** (teste automático): 10 000 horas simuladas comparando base pura com uso ótimo de técnicas. O ganho tem que ficar entre **+10% e +20%** de XP/h.
- **Playtest do dono:** sessões de 1 h coletando. Ficou menos massante? As técnicas são usadas sem esforço?
- **Telemetria local** (log): quantas técnicas por hora e taxa de acerto no ponto fraco.

## Como desligar

`"gatheringTechniques": false` em `data/config/features.json`. A barra de técnicas some e a coleta volta a ser 100% clássica. O resto do jogo não depende dela.
