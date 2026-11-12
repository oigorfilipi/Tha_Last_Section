# Game Design Document

## Identidade

**The Last Section** é um quebra-cabeça de exploração 3D em primeira pessoa para Windows. Destina-se a jogadores que gostam de mistério ambiental e de puzzles resolvidos observando mudanças no espaço. A sessão planejada tem uma fase curta.

## Premissa e cenário

Um visitante entra num cinema fechado e encontra um projetor capaz de trazer de volta a sala de uma sessão antiga. Ao trocar os rolos, ele percorre o mesmo cinema em duas épocas e recupera os fragmentos necessários para sair. A história é contada pelo cenário, pela iluminação e pelos objetos da sala.

O jogador é o visitante. O projetor, a chave da cabine, o carrinho de rolos e os fragmentos de filme orientam a exploração.

## Jogabilidade

O jogador explora a sala, identifica um caminho bloqueado, volta ao projetor, muda de época e usa o caminho disponível. O projetor é compartilhado entre os cenários. Cada estado do cinema pode mudar o que o jogador vê e por onde passa.

| Desafio | Ações planejadas |
|---|---|
| Cabine | Trocar para o passado, buscar a chave e o primeiro fragmento e usar a chave no presente para abrir o corredor técnico. |
| Corredor técnico | Empurrar o carrinho até uma placa de pressão, passar pela grade, recolher o segundo fragmento e alcançar a saída. |

A pontuação planejada sobe uma vez por fragmento. Com os dois, a saída libera a vitória. O esgotamento do tempo causa derrota. Uma nova tentativa começa no presente, com posição, objetos, pontuação e tempo restaurados.

O protótipo `v0.1` usa uma cabine acessível no passado para demonstrar o primeiro uso do projetor. O marcador de chegada confirma a travessia. O carrinho disponível no corredor permite testar a física.

## Controles e interface

WASD ou setas movimentam o jogador. O mouse controla a câmera. **E** troca o rolo quando a mira está sobre o projetor. **Esc** libera o cursor e um clique no jogo volta a capturá-lo.

O protótipo exibe época atual, objetivo, mira e ação disponível. A versão integrada terá menu, HUD com pontuação e cronômetro, resultados e opção de reiniciar.

## Direção de arte e som

Low poly com silhuetas geométricas, materiais de cor sólida e pouca textura. O presente usa tons frios com a tela apagada. O passado usa luz âmbar e uma tela clara. O projetor dourado e o carrinho ciano facilitam identificar onde interagir.

A trilha planejada será discreta. A troca de rolo terá um efeito curto e repetível. A porta terá movimento visível. Créditos e condições de uso serão registrados conforme os assets externos entrarem no projeto.

## Equipe

| Integrante | Responsabilidades |
|---|---|
| Igor Filipi Teixeira de Oliveira | Game design, arte 3D, animação, level design e áudio |
| Heloisa | Áudio, QA e programação |
| Isaac | QA e programação |
| Amanda | Produção |

## Referências e decisões

- Base técnica e visual do protótipo: template Universal 3D da Unity. A adaptação do projeto é a troca de época que muda a passagem disponível dentro de uma mesma fase.
- 12/11/2026 · `v0.1`. Primeira pessoa, duas épocas e uma sala de cinema para validar a mecânica. Direção low poly definida.
- [Guia de Desenvolvimento 3D com Unity — UNITRI](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html)
- [Créditos e instruções de execução](../README.md)
