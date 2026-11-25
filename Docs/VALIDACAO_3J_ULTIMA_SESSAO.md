# Validação do mapa de A Última Sessão

## Resultado na v1.64

O pórtico **Sala principal** marca a entrada depois do projetor temporal. No Passado, a faixa à esquerda leva ao **Alinhamento** e a faixa à direita leva ao **Rolo A**. No Presente, a mesa separa os encaixes **Rolo A**, **Rolo B** e o botão **Exibir**. O letreiro **Cine Aurora** fica acima do fotograma.

O pórtico tem três Box Colliders. As demais malhas novas são visuais e as sete placas reutilizam **Placa de orientação**. As oito poltronas das pontas se aproximam do centro. Os corredores laterais ganham espaço junto às colunas e permitem contornar a mesa no Presente. A câmera, as quatro imagens legendadas, as animações e o epílogo mantêm a configuração anterior.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena | 640 objetos serializados com IDs únicos. A comparação com v1.63 confirmou treze malhas, sete instâncias de placa e o grupo do pórtico. Os objetos originais receberam vínculos de filhos, e oito poltronas receberam ajustes de posição. |
| Acesso e circulação | O pórtico tem vão livre de 3,34 m × 3,01 m. A altura supera o alcance nominal do topo da cápsula no salto. A grade de 5 cm incluiu as 24 poltronas e comparou as duas épocas antes e depois da preparação. As poltronas externas foram deslocadas 15 cm para dentro. A folga junto às colunas passou de cerca de 0,70 m para 0,85 m. Na comparação em planta, o Presente passou a ter acesso pelos dois corredores laterais até a frente da sala. |
| Mira | A inspeção conferiu o projetor temporal, o alinhamento, o rolo A guardado, os dois encaixes e o comando de exibição. |
| Enquadramento | Os quatro cantos da imagem e os quatro cantos do letreiro cabem na câmera original em 16:9. As linhas do cálculo geométrico chegam à imagem e ao letreiro sem obstrução. |
| Compilação e campanha | Os 93 scripts compilaram para Player e Editor com referências locais da Unity. Passaram os 57 ensaios de A Última Sessão e as 53.367 asserções de regressão com substitutos das APIs da Unity. A cena conserva os vínculos do epílogo, os Animators e os quatro fotogramas com duração total de 23 s. |
| Editor | A consulta a WMI retornou erro de acesso a CIM nesta sessão. A última tentativa em lote da Unity encerrou durante a inicialização com erro de WMI. Importação e Play Mode seguem pendentes. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity` e entre em **A Última Sessão** com o rolo B salvo no Arquivo Fechado. É possível inspecionar `UltimaSessao.unity` diretamente. Use o fluxo da campanha para validar a exibição e a memória final.

| Passo | Comportamento esperado |
|---|---|
| Entrar na sala | Após fechar a abertura, confira a placa do pórtico. Alterne entre Passado e Presente com **E** no projetor. Caminhe pelo vão do pórtico e teste o salto sob a verga. No Presente, contorne a mesa pelos dois corredores laterais e chegue à frente da sala. |
| Preparar no Passado | Siga a faixa à direita e colete o rolo A com **E**. Siga a faixa esquerda e pressione **E** no alinhamento. Confira o indicador e consulte a anotação de Helena com **J**. |
| Montar no Presente | Teste **Exibir** antes de montar. Tente encaixar B antes de A e confira a orientação do jogo. Instale A à esquerda e B à direita. |
| Exibir os depoimentos | Use **E** em **Exibir**. Na resolução 1920 × 1080, confira o letreiro acima da imagem, os quatro fotogramas completos e as legendas. Pause e retome durante a exibição. |
| Encerrar | Confirme o foco em **Encerrar campanha**, use **Enter** e confira a conclusão no menu e a memória final. Teste **Jogar novamente** para verificar o reinício do alinhamento e da montagem. |

O [roteiro da v1.53](VALIDACAO_2C3_ULTIMA_SESSAO.md) detalha a exibição, a pausa, a navegação no epílogo e a persistência.

A etapa de mapas é seguida pelo [roteiro da prova visual](VALIDACAO_4A_CABINE.md).

A ampliação da v1.101, o ensaio nativo da projeção e a confirmação de Memórias 10/10 estão no [roteiro atual de A Última Sessão](VALIDACAO_7_ULTIMA_SESSAO.md).
