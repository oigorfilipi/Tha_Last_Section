# Validação do mapa do Corredor de Serviço

## Resultado na v1.59

O piso e a placa **Posto de vigia** destacam a bancada na chegada. No Passado, a placa **Lanterna** indica onde pegar o equipamento. No Presente, a faixa no chão vira à direita na **Curva de serviço**. A porta no fim do corredor principal recebe a placa **Interditado**. A faixa recomeça além da grade de **Saída lateral** e termina perto do **Registro** das 22h19.

As seis placas usam o prefab **Placa de orientação**. As quatro malhas de piso são editáveis na cena `CorredorServico`. O feixe, as marcas, os colliders, o Animator da grade e a progressão mantêm a configuração da v1.58.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena e referências | 552 objetos serializados com IDs únicos. A comparação com a v1.58 encontrou quatro malhas, seis placas e novos vínculos de filhos. As malhas estão acima do piso original e os objetos novos ficam fora dos testes de colisão e interação. |
| Circulação | Os mesmos pontos ficaram alcançáveis na comparação em grade de 5 cm no Passado, no Presente com a grade fechada e no Presente com a grade aberta. No último keyframe da folha, a abertura útil tem 2,48 m de altura. |
| Alcance | Pontos alcançáveis apresentaram linhas de mira livres para projetor, lanterna, três marcas e registro nos estados esperados. A distância ao centro das marcas variou de 1,97 m a 2,09 m nos pontos avaliados. |
| Placas | As seis têm visadas livres de pontos da rota. A medição com a fonte do prefab encontrou até 319 px de texto num espaço de 392 px. A leitura em movimento precisa ser conferida no jogo. |
| Compilação e ensaios | Os 93 scripts compilaram nos perfis Player e Editor com referências locais da Unity. Passaram os 29 casos do Corredor e as 53.367 asserções da campanha, com substitutos das APIs da Unity. |
| Editor | A Unity 6000.6.6f1 encerrou a tentativa em lote com falha de WMI e código 1 durante a inicialização. Importação e Play Mode seguem pendentes. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity` e selecione **Corredor de Serviço** com a etiqueta do Depósito salva. A cena `CorredorServico.unity` permite uma checagem direta do mapa. Use o menu para testar desbloqueio, avanço e salvamento.

| Passo | Comportamento esperado |
|---|---|
| Encontrar a lanterna | Use **WASD** e o mouse para chegar ao projetor e **E** para alternar. No Passado, a passagem principal permanece bloqueada. Pouco antes dela, o posto de vigia fica à esquerda. Mire na lanterna da bancada e pressione **E**. |
| Seguir a curva no Presente | Volte ao projetor e troque de época. A faixa faz a curva à direita rumo à saída lateral. Siga reto para conferir a indicação de porta interditada e retorne à curva. |
| Registrar as três marcas | Aponte a lanterna para o rodapé esquerdo após o posto, para o direito antes da curva e para o esquerdo após virar. Use **E** com cada marca iluminada e siga o contador de **0/3** a **3/3**. Com **F** desligando a lanterna, a marca pendente deve ficar oculta. Tente registrar a segunda antes da primeira e verifique se o contador exige a ordem. |
| Atravessar a grade e ler o registro | A grade bloqueia o percurso até a terceira marca. Aguarde a abertura, siga a faixa após a grade e leia o registro com **E**. **Próxima fase** deve abrir a **Sala 2**. Confira o registro das 22h19 em **Memórias**. |
| Repetir com outras configurações | Confira a leitura das placas e a revelação das marcas nas qualidades Padrão e Econômica. Teste **Jogar novamente**. A lanterna volta à bancada, a grade fecha e o contador volta a **0/3**. |

O [roteiro da v1.48](VALIDACAO_2C3_CORREDOR.md) detalha as verificações de obstrução do feixe, alcance e ordem. Observe o Console durante a abertura e o avanço para a Sala 2.

A revisão seguinte está no [roteiro do mapa da Sala 2](VALIDACAO_3F_SALA2.md).

Na v1.97, a nova planta passou na [validação de circulação e progressão em Play Mode](VALIDACAO_7_CORREDOR.md).
