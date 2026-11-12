# The Last Section

The Last Section é um quebra-cabeça 3D em primeira pessoa. Num cinema abandonado, um projetor alterna a sala entre passado e presente. O jogador usa as diferenças entre as épocas para abrir caminhos e encontrar a saída.

O projeto é desenvolvido para a V2 de Projeto de Jogos Digitais II da UNITRI. O alvo é Windows e a direção visual é low poly.

## Trecho integrado v0.2.1

- Menu principal e fase em duas cenas.
- Dois fragmentos do mesmo prefab. Cada coleta soma um ponto.
- Carrinho empurrável que aciona a placa de pressão e abre a grade animada.
- Música em loop e efeito sonoro a cada troca de rolo.
- HUD com pontuação e tempo. A saída exige os dois fragmentos. O esgotamento do tempo causa derrota.
- Resultado com opção de tentar novamente ou voltar ao menu.

## Instalação e execução

1. Abra a pasta raiz no Unity Hub com **6000.6.6f1**.
2. Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity` e use **Play → Jogar**.
3. Mire no projetor e pressione **E**. Siga pela passagem à direita da tela e recolha o primeiro fragmento dourado.
4. Dê a volta pelo lado direito do carrinho ciano e empurre-o até a placa dourada à esquerda dele.
5. Atravesse a grade, recolha o segundo fragmento e pise na marca verde da saída.
6. Para testar a derrota, deixe o cronômetro chegar a zero. Depois de cada resultado, use **Tentar novamente** e confira se a posição, o carrinho, a época, os fragmentos e o cronômetro voltam ao início.

| Controle | Ação |
|---|---|
| WASD ou setas | Mover e empurrar o carrinho por contato |
| Mouse | Olhar |
| E | Trocar o rolo, com o projetor na mira |
| Esc | Liberar o cursor |
| Clique na aba Game | Capturar o cursor durante a partida |

## Tecnologias e documentos

Unity 6000.6.6f1, C#, URP 17.6.0, Input System 1.20.0 e Unity UI 2.6.0.

- [Game Design Document](Documentacao/GDD.md)
- [Documentação técnica](Documentacao/Tecnica.md)
- [Documento completo e checklist acadêmico](Documentacao/Projeto.md)

## Histórico

| Versão | Entrega |
|---|---|
| `v0.2.1` | Textos do menu e da fase vinculados à fonte incluída no projeto. |
| `v0.2` | Menu, física ligada ao puzzle, pontuação, cronômetro, grade animada, áudio e resultados. |
| `v0.1` | Protótipo da troca de rolos, física inicial e documentação. |

## Créditos

Equipe acadêmica formada por Igor Filipi Teixeira de Oliveira, Heloisa, Isaac e Amanda. As responsabilidades estão no GDD.

- Igor Filipi Teixeira de Oliveira — [@oigorfilipi](https://github.com/oigorfilipi)
- [@heloisl](https://github.com/heloisl)
- [@Gorgommel](https://github.com/Gorgommel)

A cena usa primitivas e componentes do template Universal 3D da Unity. A trilha **Sala Vazia** e o efeito **Troca de Rolo** foram sintetizados para o projeto com ondas senoidais.

A interface usa **Liberation Sans**, distribuída sob a SIL Open Font License 1.1. O texto da licença acompanha a fonte em `Assets/TheLastSection/Fonts`.
