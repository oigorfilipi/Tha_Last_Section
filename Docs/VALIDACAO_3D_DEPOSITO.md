# Validação do mapa do Depósito

## Resultado na v1.58

A placa **Triagem** e o piso destacado delimitam o espaço à esquerda da entrada. No Passado, os cabeçalhos identificam o mapa e o comando de reposição. Duas faixas ligam as caixas às vagas, com placas elevadas nas estantes. No Presente, a faixa e a verga indicam a **Passagem**. As duas marcas de Inês antecedem a placa **Transferência** e a etiqueta das 22h17.

Os sete elementos gráficos ficam na Hierarchy da cena `Deposito`. As oito placas são instâncias de **Placa de orientação**. Os novos elementos estão fora da física, e o texto das placas fica fora da seleção por raycast.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena e referências | 543 objetos serializados com IDs únicos. As adições são sete malhas e oito instâncias de placa. A comparação com a v1.57 encontrou apenas novos vínculos de filhos nos objetos existentes. |
| Navegação em planta | Oito cenários, correspondentes a quatro estados de encaixe em cada época, mantiveram as áreas alcançáveis numa grade de 5 cm. A trajetória lateral de cada caixa foi conferida em 232 amostras no total. |
| Passagem e alcance | A entrada do corredor tem 2 m entre as paredes. O modelo estático só alcançou o fim da passagem com as duas caixas encaixadas. As linhas de mira confirmaram projetor, mapa, reposição e etiqueta nos estados apropriados. |
| Largura das placas | A medição com a fonte do prefab encontrou até 283 px de texto num espaço de 392 px. A leitura em movimento precisa ser conferida no jogo. |
| Compilação | Os 93 scripts compilaram nos perfis Player e Editor com as referências locais da Unity. |
| Ensaios isolados | Passaram os 28 casos do Depósito e as 53.367 asserções da campanha com substitutos das APIs da Unity. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity`. Pressione Play e selecione **Depósito** com o registro da Manutenção salvo. Para uma checagem rápida de navegação, abra `Deposito.unity` diretamente. Use o menu para conferir o avanço entre fases e o registro em Memórias.

| Passo | Comportamento esperado |
|---|---|
| Refazer a entrada nas duas épocas | Use **WASD** e o mouse para chegar ao projetor. Use **E** para trocar de época. Confira se a **Triagem** fica visível perto da entrada, se a **Manobra** aparece no Passado e se **Passagem** e **Transferência** aparecem no Presente. |
| Consultar mapa e reposição | No Passado, vá à esquerda da entrada e mire diretamente no mapa. Leia com **E** e reabra com **J**. Verifique se as placas são legíveis e se o piso e os cabeçalhos deixam os dois objetos fáceis de achar. |
| Manobrar as caixas nas duas ordens | Empurre o quadrado a partir de seu lado direito e o círculo a partir de seu lado esquerdo. Confirme que a faixa leva à vaga correta, que a caixa se desloca normalmente e que o HUD mostra **1/2** e depois **2/2**. Repita começando pela outra caixa. |
| Repor antes da travessia | Use **E** no comando de reposição após encaixar uma caixa. Repita com a outra caixa e com as duas encaixadas. Em cada caso, o HUD retorna a **0/2** e as contrapartes voltam às posições de origem no Presente. |
| Conferir a passagem a cada encaixe | Troque de época perto do projetor com zero, uma e duas caixas encaixadas. A passagem fica bloqueada nos dois primeiros estados e pode ser atravessada com **2/2**. Confira também a leitura das placas a partir da altura normal da câmera. |
| Concluir e avançar | Siga as duas marcas de Inês até a etiqueta das **22h17** e leia com **E**. A etiqueta entra em **Memórias** e **Próxima fase** abre o **Corredor de Serviço**. |

Se uma caixa travar ou a troca impedir o avanço, anote a época, a ordem de encaixe e o estado do HUD. Confira o Console e use o [roteiro de encaixe e reposição](VALIDACAO_2C3_DEPOSITO.md) para os casos de vaga obstruída. O Play Mode, a renderização, o comportamento físico durante a manobra e o avanço via menu permanecem pendentes.

A revisão seguinte está no [roteiro do mapa do Corredor de Serviço](VALIDACAO_3E_CORREDOR.md).

Na v1.96, a nova planta passou na [validação de circulação e manobra em Play Mode](VALIDACAO_7_DEPOSITO.md).
