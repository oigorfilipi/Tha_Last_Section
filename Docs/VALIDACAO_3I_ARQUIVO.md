# Validação do mapa do Arquivo Fechado

## Resultado na v1.63

A faixa do **Catálogo** aponta para a ficha de Helena no Passado. As estantes laterais distinguem **Matrizes** e **Cópias**. Nos dois armários, as placas **Posição 1**, **Posição 2** e **Posição 3** ficam abaixo dos porta-rolos correspondentes. Os números ficam fixos quando os símbolos trocam de lugar.

No Presente, a faixa da esquerda indica o **Leitor**. Quando o compartimento libera a lata, a faixa da direita e a placa **Rolo B** aparecem junto com ela. A sinalização fica sob o objeto ativado por `RevealContents`. As sete malhas e as treze instâncias de **Placa de orientação** são editáveis na cena `ArquivoFechado` e ficam fora da física.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena | 719 objetos serializados com IDs únicos. A comparação com v1.62 confirmou que os objetos originais receberam somente vínculos de filhos. As posições numeradas coincidem nas duas épocas. |
| Circulação | A inspeção em grade de 5 cm comparou o Passado, o Presente com a tampa fechada, o quadro de revelação e o último quadro do clipe. Os pontos acessíveis permanecem iguais aos da v1.62 em cada estado. |
| Mira | A análise confirmou visadas para o projetor, a ficha, os três porta-rolos, o leitor e a lata nos estados correspondentes. |
| Tampa | No quadro 35, o colisor da tampa fica 32 cm acima do topo do colisor do rolo. A geometria deixou linhas de mira livres ao revelar e ao completar a abertura. |
| Placas | Montagens e linhas de visão conferidas. A medição com a fonte do prefab registrou até 233 px de texto num espaço de 392 px. |
| Compilação e campanha | Os 93 scripts compilaram para Player e Editor com referências locais da Unity. Passaram os 33 ensaios do Arquivo Fechado e as 53.367 asserções de regressão com substitutos das APIs da Unity. |
| Editor | A consulta a WMI retornou erro de acesso a CIM nesta sessão. A última tentativa em lote da Unity encerrou durante a inicialização com erro de WMI. Importação e Play Mode seguem pendentes. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity` e selecione **Arquivo Fechado** com o protocolo da Administração salvo, ou avance pelo resultado daquela fase. Abra `ArquivoFechado.unity` diretamente para uma checagem de circulação e placas.

| Passo | Comportamento esperado |
|---|---|
| Consultar o catálogo | Use **E** no projetor para ir ao Passado. Siga a faixa à esquerda, leia a ficha com **E** e reabra com **J**. |
| Ajustar os porta-rolos | Confira **Posição 1**, **2** e **3**. Pressione **E** duas vezes no mesmo porta-rolos para cancelar. Depois selecione dois distintos e confira a troca. Os números ficam no lugar e os símbolos correspondem ao Presente. |
| Conferir no leitor | No Presente, siga a faixa da esquerda e use **E** no leitor. Uma disposição incorreta mantém a tampa, a faixa direita e o rolo no estado inicial. |
| Recolher o rolo B | Monte **Triângulo**, **Círculo** e **Barra**. Use o leitor e aguarde a tampa subir. A placa e a faixa da direita aparecem junto com a lata. Aproxime-se pela faixa, mire no rolo e use **E**. |
| Avançar e repetir | Confira a nota de Helena em **Memórias**. **Próxima fase** abre **A Última Sessão**. **Jogar novamente** restaura a ficha pendente, a ordem inicial e a sinalização oculta do compartimento. |

O [roteiro da v1.52](VALIDACAO_2C3_ARQUIVO.md) detalha o cancelamento, a pausa e a troca de época durante a abertura.

A revisão seguinte está no [roteiro do mapa de A Última Sessão](VALIDACAO_3J_ULTIMA_SESSAO.md).

A ampliação da v1.100 e o ensaio nativo da coleta e da progressão estão no [roteiro atual do Arquivo Fechado](VALIDACAO_7_ARQUIVO.md).
