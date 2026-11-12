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

Na `v0.3`, a cabine do passado contém a chave e o primeiro fragmento. A chave permanece com o jogador ao voltar ao presente e abre o acesso alternativo ao corredor. O carrinho e a saída estão no presente. O cronômetro começa em três minutos para acomodar a ida e a volta ao projetor.

## Controles e interface

WASD ou setas movimentam o jogador. O mouse controla a câmera. **E** troca o rolo quando a mira está sobre o projetor ou usa a chave na porta técnica. **Esc** libera o cursor e um clique no jogo volta a capturá-lo.

O HUD da fase exibe época atual, objetivo, mira, ação disponível, pontuação e cronômetro. O menu inicia a partida e as telas de resultado permitem tentar novamente ou voltar ao menu. A interface usa Liberation Sans nos títulos, rótulos e botões.

## Direção de arte e som

Low poly com silhuetas geométricas, materiais de cor sólida e pouca textura. O presente usa tons frios com a tela apagada. O passado usa luz âmbar e uma tela clara. O projetor dourado e o carrinho ciano facilitam identificar onde interagir.

A trilha Sala Vazia acompanha a fase em loop. A troca de rolo reproduz um efeito curto a cada uso. A porta técnica sobe ao usar a chave. A grade sobe quando o carrinho aciona a placa. As duas animações têm início, movimento intermediário e posição aberta definidos por keyframes. Os dois áudios foram sintetizados para o projeto.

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
- 12/11/2026 · `v0.2`. Dois fragmentos, dois minutos e um carrinho que libera a grade animada.
- 12/11/2026 · `v0.3`. Percurso da chave e do carrinho integrado, três minutos por tentativa e clips editáveis para a porta e a grade.
- 12/11/2026 · `v1.0`. Escopo fechado após o retorno positivo sobre a beta. Os dois desafios, a direção low poly e as animações de porta e grade integram a versão oficial.
- [Guia de Desenvolvimento 3D com Unity — UNITRI](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html)
- [Créditos e instruções de execução](../README.md)
