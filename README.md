# The Last Section

The Last Section é um jogo de quebra-cabeças 3D em primeira pessoa. Num cinema abandonado, um projetor troca a versão do cenário entre o presente e o passado. O jogador usa as diferenças entre as duas épocas para abrir caminhos.

O projeto é desenvolvido para a V2 de Projeto de Jogos Digitais II da UNITRI. O alvo é Windows e a direção visual é low poly.

## Protótipo v0.1

- Cena editável com uma sala de cinema, um corredor e uma cabine.
- Movimentação em primeira pessoa e interação com o projetor.
- Cenário com dois conjuntos de materiais, luzes e obstáculos para as duas épocas.
- Uma passagem bloqueada no presente e aberta no passado.
- Carrinho de rolos empurrável com física 3D e zona de chegada que confirma a entrada na cabine.
- Prefabs reutilizáveis do jogador, projetor, carrinho e poltrona.

## Instalação e execução

1. Abra a pasta raiz do projeto pelo Unity Hub com o editor **6000.6.6f1**.
2. Abra `Assets/TheLastSection/Scenes/CinemaPrototipo.unity`.
3. Clique em **Play** e, se necessário, clique na aba **Game** para capturar o mouse.
4. Mire no projetor à frente e pressione **E**. No passado, siga pelo corredor à direita da tela até o marcador na cabine. O objetivo deve mudar para **Cabine alcançada**.
5. Encoste andando no carrinho ciano junto ao corredor. Ele deve deslizar e desacelerar sobre o piso.

| Controle | Ação |
|---|---|
| WASD ou setas | Mover |
| Mouse | Olhar |
| E | Trocar o rolo, com o projetor na mira |
| Esc | Liberar o cursor |
| Clique na aba Game | Capturar o cursor novamente |

## Tecnologias e documentos

Unity 6000.6.6f1, C#, Universal Render Pipeline 17.6.0, Input System 1.20.0 e Unity UI 2.6.0.

- [Game Design Document](Documentacao/GDD.md)
- [Documentação técnica](Documentacao/Tecnica.md)
- [Documento completo e checklist acadêmico](Documentacao/Projeto.md)

## Histórico

| Versão | Entrega |
|---|---|
| `v0.1` | Base Unity versionada, protótipo da troca de rolos, física inicial, interface de teste e documentação. |

## Créditos

Equipe acadêmica formada por Igor Filipi Teixeira de Oliveira, Heloisa, Isaac e Amanda. As responsabilidades estão no GDD.

- Igor Filipi Teixeira de Oliveira — [@oigorfilipi](https://github.com/oigorfilipi)
- [@heloisl](https://github.com/heloisl)
- [@Gorgommel](https://github.com/Gorgommel)

O protótipo usa primitivas e componentes do template Universal 3D da Unity. A geometria do cinema foi montada para este projeto com esses recursos.
