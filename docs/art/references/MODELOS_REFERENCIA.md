# Modelos 3D de referência

Modelos baixados pelo dono do projeto em 2026-11-28 como **referência de estilo** para a arte que fazemos (procedural agora, modelos próprios depois). Ficam em `docs/art/references/modelos/` e **fora do git**.

## Regras

- **Só uso interno.** Nenhum desses arquivos entra no jogo, no repositório, em textura ou como entrada de ferramenta de IA.
- **Licença não verificada:** os zips não trazem arquivo de licença. Para usar qualquer um como asset, primeiro registrar a página de origem e a licença em `docs/licencas.md`, e passar pelo pipeline (`ART_PIPELINE.md`).
- Tiramos deles **proporção, silhueta, paleta e organização**, nunca a forma exata.

## O que cada um ensina

| Arquivo | O que é | O que levamos | Patch |
|---|---|---|---|
| `modular-lowpoly-medieval-environment.zip` | Kit modular de vila medieval pintado à mão (FBX + 4 texturas) | **Alvo principal das casas.** Ver a seção abaixo. | 2.5 (casas procedurais), 3 (vila) |
| `medieval-town.zip` | Cidade murada inteira (COLLADA, ~281 mil triângulos) | Organização urbana: muralha, rio contornando a cidade, pontes, rua principal até a praça e a igreja, casas enfileiradas com quintais nos fundos | 3 e crescimento do mapa |
| `guerreironordico.zip` | Guerreiro com machado barbado, escudo redondo e capa de pele | **Silhueta lida de longe:** escudo grande + arma longa + volume nos ombros. Bom exemplo de tier pela silhueta | 4 e 5 |
| `amazon-warrior.zip` | Guerreira com couro, saia de palha e caneleiras | Paleta quente de couro e palha; armadura leve que ainda mostra o corpo | 5 |
| `guerreo.zip` (VikingoLo) | Guerreiro em low-poly, pronto para jogo | **O mais perto do nosso orçamento.** Proporção realista (~7,5 cabeças), ombreiras e saiote em placas simples | 4 |
| `arquero-1.zip` | Arqueiro esculpido (~152 mil triângulos, OBJ) | Pose e equipamento de arqueiro; alto demais para jogo | 5 |
| `epic-miniature-cazador-de-dragones.zip` | Miniatura para impressão 3D (~1,5 milhão de triângulos, STL) | Só silhueta: capa e lança longa. Inútil como malha de jogo | 5 |
| `demon.zip` | Demônio (RAR, não aberto) | Fica para os monstros, quando tivermos extrator de RAR | 4+ |

## Casas: o que o kit modular mostra

É exatamente a direção da bíblia de arte (low-poly com aparência pintada à mão):

- **Parede:** reboco creme com **vigas de madeira escura** (enxaimel), em X e na vertical.
- **Base de pedra** cinza no térreo; o andar de cima um pouco **mais largo** que o de baixo.
- **Telhado íngreme** (45° a 55°), com **beiral** e acabamento de madeira na borda.
- **Telhas em fileiras visíveis**, em **laranja-terracota** ou **azul**. A cor do telhado ajuda a reconhecer cada casa de longe.
- **Chaminé de tijolo**, janelas pequenas com **moldura verde**, porta de madeira escura.
- **Torres** com telhado cônico; chão com grama e flores pequenas.

Aplicação no Patch 2.5 (etapa 3): os 3 estilos procedurais (`timber_house`, `stone_house`, `thatched_cottage`) seguem essas regras, com nossa própria paleta e proporções.
