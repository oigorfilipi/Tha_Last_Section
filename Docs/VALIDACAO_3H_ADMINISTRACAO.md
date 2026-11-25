# Validação do mapa da Administração

## Resultado na v1.62

O balcão marca a **Recepção**. No Presente, duas faixas levam ao **Controle da rede**, à esquerda, e ao **Encerramento**, à direita. No Passado, a faixa do escritório leva à ordem de **Recolhimento**. O quadro **Cronologia** fica ao fundo. Ao terminar a abertura da gaveta, a faixa à direita indica onde ler a cópia no armário **Protocolos**.

Nos ângulos avaliados, a frente da gaveta podia encobrir a folha. A cópia e suas linhas agora ficam 7 cm mais altas e 6 cm mais para dentro, sobre uma pilha de processos. A pilha e a faixa são filhas de **Cópia do protocolo**. O colisor de interação, o Animator e os keyframes permanecem na configuração anterior.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena e prefabs | 726 objetos serializados com IDs únicos. A cena reutiliza **Balcão de recepção** e seis instâncias de **Placa de orientação**. As onze novas malhas de sinalização e apoio ficam fora da física. |
| Circulação | A grade de 5 cm conservou os pontos alcançáveis fora do balcão e da folga da cápsula no Passado, no Presente antes da abertura e no Presente com a cópia visível. |
| Interações | A inspeção encontrou visadas para o projetor e as cinco estações nas épocas correspondentes. Cinco pontos de aproximação permitem ver a folha por cima da gaveta aberta e mirar no colisor existente. |
| Gaveta | A folha fica dentro dos limites da bandeja e por trás da frente. A pilha fica sobre o fundo da gaveta no último keyframe. O cabeçalho está acima do percurso da frente nos três keyframes. |
| Placas | A medição com a fonte do prefab encontrou até 329 px num espaço de 392 px. A inspeção conferiu o alcance visual das placas. |
| Compilação e campanha | Os 93 scripts compilaram nos perfis Player e Editor com referências locais da Unity. Passaram os 26 ensaios da Administração e as 53.367 asserções de regressão com substitutos das APIs da Unity. |
| Editor | A consulta a WMI retornou erro de acesso a CIM nesta sessão. A última tentativa em lote da Unity encerrou durante a inicialização com erro de WMI. A importação e o Play Mode desta revisão seguem pendentes. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity`. Selecione **Administração** com o depoimento de Marta salvo ou avance pelo resultado do Saguão. Também é possível abrir a cena `Administracao.unity` diretamente para conferir circulação e placas.

| Passo | Comportamento esperado |
|---|---|
| Entrar e consultar | Passe pela recepção nas duas épocas. No Presente, siga as faixas do controle da rede e do relatório. Use **E** em cada documento. Use **E** no projetor, siga a faixa à direita no Passado e leia a ordem. Consulte as três fontes com **J**. |
| Ordenar no quadro | No Presente, use **E** em **Cronologia**. Confira que o quadro só aceita a ordem de recolhimento, o controle da rede e o relatório de encerramento nessa sequência. Teste **↑**, **↓** e **Enter**, ou o mouse. |
| Acompanhar a gaveta | Conclua a cronologia e caminhe em direção ao armário. Antes do fim da abertura, a folha e a faixa devem ficar ocultas. No fim, devem aparecer juntas. |
| Ler o protocolo | Da faixa à direita do quadro, fique de frente para a gaveta aberta e olhe para baixo, para a folha sobre a pilha. Confira a leitura com **E**. |
| Avançar e repetir | Confirme que a cópia entra em **Memórias** e que **Próxima fase** abre **Arquivo Fechado**. Teste **Jogar novamente** para conferir o reset da gaveta e da faixa. |

O [roteiro da v1.51](VALIDACAO_2C3_ADMINISTRACAO.md) cobre o foco no quadro, a pausa durante a abertura e a persistência do protocolo.

A revisão seguinte está no [roteiro do mapa do Arquivo Fechado](VALIDACAO_3I_ARQUIVO.md).

Na v1.99, a nova planta passou na [validação de circulação e leitura em Play Mode](VALIDACAO_7_ADMINISTRACAO.md).
