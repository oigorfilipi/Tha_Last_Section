# Depósito ampliado do Cine Aurora

A v1.96 amplia a quarta fase da campanha em `Assets/TheLastSection/Scenes/Deposito.unity`. A planta passou de **13,42 × 13,34 m** para **18,40 × 20,00 m**, de aproximadamente **179 m² a 368 m²**, com **4,65 m** de pé-direito.

A v1.105 atualiza a sinalização, o mapa e a ajuda. Para jogar a revisão atual, use o [roteiro de pistas e dicas do Depósito](VALIDACAO_8_DICAS_DEPOSITO.md).

## Circulação e investigação

| Área | Função |
|---|---|
| Triagem e recebimento | A mesa de conferência e o quadro de inventário identificam a triagem a oeste. A leste, um carro de transporte e um estrado com caixas demarcam o recebimento. No Passado, procure o mapa e o comando de reposição junto à mesa. |
| Corredores de estoque | As estantes numeradas têm latas de película e caixas de inventário. Os corredores laterais permitem contornar a área de manobra. A reserva no fundo muda de posição entre as épocas. |
| Manobra no Passado | Os centros de partida das caixas estão a **3,20 m** das vagas correspondentes. Empurre o **quadrado** para a esquerda e o **círculo** para a direita. As figuras aparecem nas frentes, nos tampos e nas vagas. |
| Transferência no Presente | O pórtico marca a passagem de **2 m de largura**. Uma caixa continua bloqueando a rota após o primeiro encaixe. Com as duas nas vagas, percorra o corredor até a etiqueta das **22h17**. |

## Recursos editáveis

O [arquivo-fonte Blender](../Arte/Deposito/Deposito_Aurora.blend) reúne a **estante de películas**, a **mesa de triagem**, o **carro de transporte**, o **estrado com caixas** e o **quadro de inventário**. O Blender 5.2.2 reabriu a fonte e conferiu as UVs das 155 malhas. Há cinco FBX em `Assets/TheLastSection/Arte/Deposito` e cinco prefabs correspondentes em `Assets/TheLastSection/Prefabs/Deposito`. [Modelos no Blender](Modelos_Deposito_Blender.png)

Na Hierarchy de **Deposito**, a arquitetura compartilhada fica sob **Estrutura do depósito**. As caixas, vagas, o mapa e a reposição ficam nos grupos de **Versões do depósito**, junto do corredor de transferência no Presente. As duas caixas móveis conservam seus **Rigidbody** e **BoxCollider**. Cada vaga referencia a caixa móvel, a contraparte no Presente e o indicador de ocupação. Os textos de pista estão no asset **CasoDeposito**.

## Verificações executadas

- Na Unity 6000.6.6f1, a cápsula do jogador foi conferida em passos de 5 cm. Passaram oito cenários de circulação, correspondentes aos quatro estados de encaixe em cada época. A trajetória de cada caixa até a vaga também foi verificada com o seu colisor.
- Em Play Mode, o controlador e a física do jogo empurraram as caixas nas ordens **quadrado → círculo** e **círculo → quadrado**. Os testes usaram posições controladas para conferir a caixa de símbolo errado e uma vaga ocupada. O encaixe aguardou a desobstrução e a contraparte permaneceu na origem até o encaixe aceito.
- A reposição devolveu ambas as caixas e suas contrapartes à origem após **1/2** e **2/2**. A travessia do Presente permaneceu bloqueada com **0/2** e **1/2** e passou com **2/2**. A etiqueta gravou a memória, **Próxima fase** abriu o **Corredor de Serviço** e a reabertura reiniciou o puzzle com a memória gravada. O Editor registrou `DEPOSITO_LAYOUT_OK`, `DEPOSITO_PROGRESSAO_OK` e `DEPOSITO_PLAY_OK`.
- As capturas em Direct3D 11 mostraram o Presente em cor e o Passado monocromático em PC e Mobile. As placas passaram a encarar a chegada, e a marca das caixas foi posicionada à frente da faixa colorida para ficar visível nas duas épocas. [Presente](Deposito_Presente.png) · [Passado](Deposito_Passado.png) · [Triagem](Deposito_Triagem.png) · [Recebimento](Deposito_Recebimento.png) · [Estantes](Deposito_Estantes.png) · [Manobra](Deposito_Manobra.png) · [Passagem liberada](Deposito_Passagem.png)

- A build Windows x64 empacotou as 11 cenas com zero erros. O executável carregou a primeira cena em Direct3D 11 no perfil isolado. Os registros foram `DEPOSITO_WINDOWS_OK` e `DEPOSITO_PLAYER_BOOT_OK`.

O indexador de busca do Unity Editor registrou uma exceção na cópia de teste. O ensaio terminou com sucesso.

## Conferência do layout atual

As placas da área de manobra dizem **Vaga 1** e **Vaga 2**. O mapa, as dicas relacionadas à escolha e os nomes na Hierarchy acompanham essa numeração. O quadrado corresponde à Vaga 1 e o círculo à Vaga 2. As instruções apontam o mapa à esquerda, depois do projetor, e a Reposição no posto ao lado da área de manobra.

Na Hierarchy, em **Exploração opcional → Segredos - Depósito**, os grupos oferecem acesso ao **Caderno de remessas** e ao **Compartimento de remessas** fora do Play Mode. Em jogo, o caderno é lido no Presente. O compartimento fica no Passado e só libera a **Placa de inventário** após a combinação e a abertura da tampa.

No teste isolado em Play Mode, a cápsula alcançou as pistas, as rodas e as caixas. O compartimento recusou a combinação incorreta e registrou a placa na Coleção após a abertura. O armário de triagem abriu e fechou. A vaga recusou a caixa errada, a Reposição devolveu as duas caixas às posições iniciais e as duas ordens de encaixe funcionaram com a física. A passagem bloqueou com **0/2** e **1/2**, abriu com **2/2**, e a leitura da etiqueta permitiu avançar ao **Corredor de Serviço**. As placas das vagas foram conferidas nas capturas em preto e branco.

Em 03/12/2026, o cofre na parede do fundo passou no ensaio com um perfil isolado. A combinação incorreta manteve a tampa fechada. A combinação correta revelou a placa no Passado. Ir ao Presente e voltar preservou a abertura e permitiu a coleta. Ao recarregar a fase, a placa permaneceu na Coleção e o cofre pôde ser aberto novamente, vazio.

## Roteiro manual

1. Abra **Deposito**, feche a introdução e confira a triagem, o recebimento e as estantes. No Presente, vá até o pórtico e observe as caixas fechando a passagem.
2. Volte ao projetor e troque para o Passado. Leia o mapa na triagem e consulte novamente com **J**. Confira a leitura dos símbolos nas frentes, nos tampos e no piso.
3. Empurre uma caixa para a vaga correta e retorne ao Presente para conferir o bloqueio restante. Volte ao Passado e teste **Reposição**. Depois, encaixe as duas caixas.
4. No Presente, siga pela passagem até a etiqueta e leia com **E**. Use **Próxima fase** e confira **Corredor de Serviço**. Ao repetir, observe o retorno a **0/2** e a descoberta em **Memórias**.

O percurso completo com teclado e mouse e a escuta em jogo seguem para validação manual.
