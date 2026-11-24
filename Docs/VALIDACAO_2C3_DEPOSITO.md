# Validação da campanha 2C.3 · Depósito

## Resultado na v1.47

O encaixe anterior verificava o centro da caixa na vaga e movia a caixa para a posição final mesmo se outro colisor sólido ocupasse parte desse espaço. O caso foi reproduzido com as dimensões da cena. No eixo da profundidade, as caixas tinham 1,40 m entre os centros antes do encaixe. A mudança reduziria a distância para 0,81 m, com caixas de 0,92 m nessa direção.

Agora o encaixe confere o espaço final. Quando a posição está ocupada, a caixa fica móvel e a contraparte no Presente só muda quando o encaixe for aceito. O HUD mostra como desobstruir a vaga ou usar a reposição. Após o primeiro encaixe, o objetivo indica apenas o símbolo restante.

| Verificação | Resultado |
|---|---|
| Compilação | Os 93 scripts passaram para Player e Editor. |
| Lógica do Depósito | 28 verificações com o código real e APIs substitutas. Incluíram caixa incorreta, centro fora da vaga, encaixe ocupado, retirada do aviso, reposição, as duas ordens de encaixe, leitura no Presente, reinício, salvamento sem duplicação e o destino Corredor de Serviço. |
| Regressão | Passaram os testes isolados da Cabine, da Bilheteria, da Manutenção e as 1.024 combinações de progresso da campanha. |
| Cena e recursos | 499 objetos lidos. Conferidos os colliders das caixas, as posições alvo, a passagem liberada pelas contrapartes, os símbolos, o mapa, o botão de reposição, a etiqueta e a navegação do resultado. |
| Unity | A última tentativa de Play Mode ficou bloqueada no licenciamento durante a revisão da Manutenção. A física, o contato da cápsula, a alternância de época e o carregamento real continuam pendentes. |

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Entre no **Depósito** pelo resultado da Manutenção ou selecione a fase desbloqueada. Use uma cópia com outro **Product Name** se for testar a partir de um save novo.

| Caso | Procedimento e resultado esperado |
|---|---|
| Mapa e caixa incorreta | No Passado, leia o mapa e reabra com J. Empurre a caixa com círculo até a vaga com quadrado. A vaga continua vazia e o contador fica em 0/2. |
| Espaço ocupado | Na vaga com quadrado, posicione a caixa com círculo aproximadamente em x −2,83 e z 3,55. Leve a caixa com quadrado de frente para x −2,83 e z 2,15, usando as posições do Inspector como referência. O encaixe aguarda a desobstrução, a caixa continua móvel e o HUD informa a reposição. Remova a caixa que obstrui o espaço e confirme que o encaixe é aceito. |
| Encaixe e reposição | Encaixe o quadrado primeiro. Confira 1/2 e a indicação do círculo. Use o comando de reposição à esquerda da entrada. Confira 0/2, caixas móveis no início e aviso limpo. Repita com o círculo primeiro e depois com as duas caixas encaixadas. |
| Passagem nas duas épocas | Com uma caixa encaixada, volte ao Presente e confira que a passagem continua bloqueada. Com 2/2, troque perto do projetor e confirme que as duas contrapartes liberaram o corredor. |
| Etiqueta e avanço | No Presente, leia a etiqueta das 22h17. **Próxima fase** deve abrir o **Corredor de Serviço**. Ao repetir pelo resultado, as caixas devem voltar às posições iniciais. Confira a etiqueta em **Memórias** após fechar e reabrir. |

A [revisão do Corredor de Serviço](VALIDACAO_2C3_CORREDOR.md) foi autorizada e concluída em código e configuração. Os casos do Depósito ainda aguardam Play Mode.

Na v1.96, o [ensaio em Play Mode do Depósito ampliado](VALIDACAO_7_DEPOSITO.md) confirmou os casos de caixa incorreta, espaço ocupado, reposição e passagem. Use as posições das vagas da cena atual para repetir a obstrução.
