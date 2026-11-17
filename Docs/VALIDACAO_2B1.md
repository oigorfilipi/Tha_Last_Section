# Segurança temporal — etapa 2B.1

Em 17/11/2026, a inspeção das dez cenas identificou cinco com sobreposição entre a cápsula do jogador e obstáculos exclusivos da época de destino. As posições abaixo ficam a alcance de interação do projetor (raio de 3 m). O levantamento usa posição, escala e rotação serializadas dos BoxColliders, incluindo os prefabs usados nas cenas. Os pisos principais das dez fases ficam nos grupos compartilhados, fora dos grupos de época.

| Cena | Época de origem → destino | Posição de referência do jogador (X, Y, Z) | Obstáculo no destino |
|---|---|---|---|
| Depósito | Presente → Passado | (-3.10, 0.03, -2.60) | Mapa de armazenamento, à altura do tronco |
| Corredor de Serviço | Presente → Passado | (0.90, 0.03, -1.00) | Porta fechada do passado |
| Arquivo Fechado | Presente → Passado | (-2.20, 0.03, -1.40) | Bancada da ficha |
| Sala 2 | Passado → Presente | (0.90, 0.03, -0.80) | Base do console |
| A Última Sessão | Presente → Passado | (2.30, 0.03, -1.60) | Tampo de uma bancada |
| A Última Sessão | Passado → Presente | (0.90, 0.03, -0.90) | Encaixe do rolo B |

Cabine, Bilheteria, Manutenção, Saguão e Administração não apresentaram sobreposição com os volumes fixos amostrados a partir de posições alcançáveis no chão. O levantamento não abrange todos os estados móveis, ângulos da mira e alturas de salto.

Ao pressionar E, o projetor compara a cápsula atual do jogador com os BoxColliders sólidos da época de destino, inclusive a posição atual do carrinho e das caixas. O cálculo usa geometria dos componentes, pois o grupo de destino ainda está inativo. Se houver sobreposição, o jogador permanece na época atual e recebe a mensagem **“Sem espaço na outra época. Afaste-se e tente novamente.”** A troca bem-sucedida continua acionando o evento que atualiza som, animação, HUD e atmosfera.

## Testes executados

- Conferência de conteúdo de 33 cenas, prefabs e configurações de referência contra os hashes da auditoria. Os arquivos de geometria coincidiram.
- Busca espacial em planta com passos de 0,10 m, verificando acesso a partir da entrada, distância e linha de visão até o projetor. Os volumes fixos produziram os casos da tabela.
- Compilação isolada de 92 scripts, com 349 referências, para Editor e Player.
- Treze testes do cálculo de sobreposição com os vetores da Unity. Cobertura de posições da tabela, entrada livre, jogador agachado, caixa deslocada, contato sem invasão, canto da cápsula e segmentos em ângulo. Todos passaram fora do Play Mode.
- Inspeção dos recursos confirmou o uso de BoxCollider nos sólidos das épocas. Se outra forma de collider for introduzida, a prévia de colisão precisa passar a reconhecê-la.

Os testes em jogo continuam pendentes. A sessão anterior de linha de comando encontrou falha de inicialização do serviço de licenciamento e esta entrega não executou Play Mode. A física de empurrão, a reposição e os resultados da Cabine da etapa 2A continuam no [roteiro 2A](VALIDACAO_2A.md).

## Como validar em Play Mode

1. Abra `Assets/TheLastSection/Scenes` no projeto. Inicie pela Cabine e pelo Depósito. Feche a leitura inicial, capture o mouse na aba Game e mire no projetor a partir da entrada. Pressione E para alternar nos dois sentidos. Confira título, som, rolos e HUD.
2. Nas seis posições da tabela, use a época de origem, fique no ponto indicado e mire na carcaça do projetor. Para ajustar a coordenada exata, edite o Transform de Jogador no Inspector durante o Play Mode. Pressione E e confira que a época, posição do jogador e estado dos mecanismos continuam iguais. O aviso deve aparecer por cerca de dois segundos enquanto a mira está no projetor.
3. Após o aviso, afaste-se do obstáculo, mantenha o projetor na mira e pressione E de novo. Confira a troca bem-sucedida e que a próxima interação já funciona. Teste saindo da pausa e ao alternar repetidamente.
4. No Depósito, repita o caso do mapa em pé e agachado. Com C segurado e a câmera baixada, a troca pode ocorrer se não houver outro obstáculo. Mantenha o agachamento e saia de baixo do mapa antes de levantar.
5. No Passado do Depósito, mova uma caixa para perto do projetor. Alterne para o Presente a partir de espaço livre. Aproxime-se da posição vazia que a caixa ocupa no Passado e tente voltar a essa época. Confira a recusa e que a caixa continua onde foi deixada. Afaste-se, volte ao Passado e confira a reposição. Na Cabine, faça a verificação equivalente com o carrinho, usando uma cópia de teste se precisar posicioná-lo pelo Inspector.
6. Na Bilheteria, Manutenção, Saguão e Administração, faça a alternância nas duas direções e confira caminho, estado das pistas e chão. Nos casos que gravam conclusão, mantenha o save pessoal fora do teste.

Registre cena, posição, época, resultado e qualquer mensagem do Console. O critério de aceitação é alternar normalmente em espaço livre, manter o estado quando recusado e completar o percurso sem sobreposição, queda involuntária ou perda de progresso.
