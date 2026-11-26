# Pistas e dicas do Depósito

A v1.105 revisa a quarta fase. O mapa da triagem relaciona os símbolos das caixas aos códigos das placas. As marcas do piso delimitam as vagas com o mesmo acabamento nas duas fileiras.

## Da triagem à passagem

No Passado, o mapa fica no balcão da triagem a oeste. Quadrado e círculo identificam as caixas nas frentes e nos tampos. As placas junto às estantes identificam as vagas pelos códigos do mapa. **J** consulta o mapa depois da primeira leitura.

O HUD informa quantas caixas já encaixaram. Uma caixa na vaga errada gera um aviso de incompatibilidade. Uma caixa correta sem espaço para assentar gera um aviso de obstrução. A **Reposição** da triagem devolve as duas caixas aos pontos de partida nas duas épocas.

O encaixe de uma caixa no Passado muda sua posição no Presente. A passagem de transferência fica livre depois do segundo encaixe. Lia lê a etiqueta das 22h17 ao fundo, salva a memória e pode entrar no Corredor de Serviço.

## Ajuda opcional

**H** abre o primeiro nível da meta atual. Use **H** novamente ou selecione **Revelar próxima dica** para avançar. O segundo nível aponta a pista e o terceiro descreve a ação. Reabrir a ajuda da mesma meta conserva o nível durante a tentativa. **Esc** pausa e preserva a leitura. A seta esquerda chega ao botão de ajuda, a direita volta a **Continuar** e **Enter** aciona o botão em foco.

`CasoDeposito.asset` reúne o mapa, a etiqueta e três textos de ajuda para cada uma das cinco metas. Os rótulos das vagas são instâncias editáveis de **Placa de orientação** na cena **Deposito**. Ao alterar um código no Inspector, atualize também o mapa e as dicas diretas.

## Verificações na Unity

- O ensaio na Unity 6000.6.6f1 conferiu oito configurações de circulação, correspondentes a quatro estados de encaixe em cada época. Os dois trajetos de empurrão mediram **3,20 m**.
- Uma partida usou ajuda e começou pelo quadrado. A outra cruzou as pistas sem solicitar ajuda e começou pelo círculo. Passaram a rejeição da caixa incompatível, a detecção de obstrução, a reposição, o bloqueio com zero ou uma caixa, a abertura após a segunda e a leitura da etiqueta. O resultado abriu o Corredor de Serviço.
- O teclado virtual e o evento do botão conferiram três níveis, navegação, pausa e reabertura da ajuda. O ensaio também verificou que a ajuda aguarda o fechamento da introdução, do mapa e da etiqueta. A nova visita iniciou com as caixas nas origens e a memória gravada.
- As capturas confirmaram a retirada dos símbolos das vagas, a legibilidade dos códigos e o cartão de ajuda. A cena reduzida às alterações desta fase gerou a mesma serialização da cena completa após regravação no Editor. O indexador de busca da Unity registrou uma exceção durante o teste, que concluiu as duas partidas. [Vagas](Dicas_Deposito_Vagas.png) · [Ajuda](Dicas_Deposito_Ajuda.png) · [Mapa com a correspondência](Dicas_Deposito_Mapa.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **126.448.347 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. As verificações geraram `DEPOSITO_DICAS_WINDOWS_OK` e `DEPOSITO_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **Deposito**. Entre no Passado e leia o mapa da **Triagem**. Use **J** para consultá-lo junto às vagas.
2. Observe as placas e empurre as caixas na ordem que preferir. Teste uma caixa na vaga incorreta e a **Reposição**. Abra **H** se quiser conferir a ajuda.
3. Troque para o Presente com uma caixa encaixada e observe o bloqueio. Volte ao Passado, encaixe a segunda caixa e percorra a passagem que se abriu no Presente.
4. Leia a etiqueta e confirme o Corredor de Serviço. Volte ao Depósito e confira o início da nova tentativa e a etiqueta em **Memórias**.

A partida completa no executável com teclado e mouse e a escuta durante as manobras seguem para conferência manual.
