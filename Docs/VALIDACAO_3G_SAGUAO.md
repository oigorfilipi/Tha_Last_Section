# Validação do mapa do Saguão

## Resultado na v1.61

O balcão à esquerda identifica a **Recepção**. A passadeira se ramifica. No Presente, a faixa à direita leva ao **Relatório**. No Passado, a faixa à esquerda leva à **Espera**, onde Marta pode ser reconhecida pelo casaco claro do fotograma. A mesa de **Comparação** fica diante da porta marcada **Administração** e **Acesso restrito**. A passagem para a fase seguinte ocorre pelo botão **Próxima fase** no resultado da investigação.

O prefab **Balcão de recepção** tem Box Colliders no corpo e no tampo. Os pisos, cabeçalhos e elementos da porta podem ser editados na cena `Saguao`. As seis placas são instâncias do prefab **Placa de orientação**.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena e prefab | 565 objetos serializados com IDs únicos na cena. As adições são dez malhas, seis placas, um grupo de acesso e uma instância do balcão. Os objetos originais ganharam apenas vínculos de filhos. |
| Circulação | A comparação em grade de 5 cm conservou os pontos alcançáveis nas duas épocas fora da área ocupada pelo balcão e pela folga da cápsula. Há acesso aos dois lados da mesa, aos bancos, ao mural e ao fundo administrativo. |
| Alcance | A inspeção confirmou visadas para o projetor, o mural, Marta e a mesa nas épocas e nos pontos de aproximação adequados. |
| Placas | As seis montagens têm visada livre a partir de pontos da rota. O texto mais largo ocupa cerca de 305 px de 392 px disponíveis. |
| Campanha | 93 scripts compilados nos perfis Player e Editor com referências locais da Unity. Passaram 29 ensaios isolados do Saguão e 53.367 asserções da campanha com substitutos das APIs da Unity. A cena conserva os vínculos de navegação por teclado e o avanço para Administração. |
| Editor | A verificação de WMI retornou erro de acesso a CIM nesta sessão. A última tentativa em lote encerrou com falha de WMI. Importação e Play Mode da v1.61 seguem pendentes. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity`. Entre no **Saguão** após salvar o registro da Sala 2, ou avance pelo resultado daquela fase. A cena `Saguao.unity` permite conferir o percurso diretamente.

| Passo | Comportamento esperado |
|---|---|
| Entrar na recepção | Use **WASD** e o mouse. Passe pela frente do balcão nas duas épocas e confira a colisão no corpo e no tampo. Retorne ao projetor sem ficar preso entre ele, os bancos e a mesa. |
| Consultar o mural | No Presente, siga pela direita, mire no relatório e pressione **E**. Use **J** para consultar o fotograma da Sala 2, que mostra a testemunha. |
| Encontrar Marta | Use **E** no projetor para ir ao Passado. Siga a faixa à esquerda, encontre a testemunha de casaco claro junto à espera e pressione **E**. Confira o gesto e o depoimento. |
| Comparar fontes | Volte ao Presente e use **E** na mesa ao fundo. Confirme que a comparação exige as duas fontes. Use **↑**, **↓** e **Enter**, ou o mouse. Selecione **Voltar** uma vez e confira que as fontes continuam consultadas. |
| Avançar | Conclua que outro filme entrou no lugar dos depoimentos. Confira que **Próxima fase** abre **Administração** e que o depoimento aparece em **Memórias**. |

O [roteiro da v1.50](VALIDACAO_2C3_SAGUAO.md) detalha respostas erradas, recuperação de foco, pausa e reinício.

A revisão seguinte está no [roteiro do mapa da Administração](VALIDACAO_3H_ADMINISTRACAO.md).
