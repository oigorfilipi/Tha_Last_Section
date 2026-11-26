# Progressão dos puzzles da Cabine ao epílogo

A entrega documental **v1.112** registra dois percursos automatizados em Play Mode na Unity 6000.6.6f1, sobre a versão jogável **1.111.0** e o commit **6548b49**. Um percurso resolveu os puzzles sem abrir a ajuda e o outro consultou as dicas nas dez fases. Os dois começaram em **Novo Jogo** e chegaram ao menu pelo epílogo.

O ensaio usou um perfil isolado, teclado virtual, eventos dos botões e interações dos objetos das cenas. Alguns deslocamentos posicionaram o jogador nos pontos de teste. A cápsula e os corpos rígidos simularam os empurrões do carrinho e das caixas. As fases registraram as conclusões na ordem da campanha.

## Passagem pelas dez fases

| Fase | Decisão do jogador | Resposta exercitada no ensaio |
|---|---|---|
| Cabine | Traduzir as partes da sessão em símbolos usando o programa e a placa. | A sequência errada volta a 0 acertos. O relógio começa com a placa de pressão, espera durante a ajuda e permite reiniciar após a derrota. |
| Bilheteria | Passar do assento do canhoto para a série do mapa e localizar a gaveta. | Só a gaveta correspondente revela o registro. O movimento precisa terminar antes da leitura. |
| Manutenção | Usar o horário do registro anterior para localizar a ligação e traduzir os códigos dos dois seletores. | O módulo alimenta o quadro. Uma ligação incorreta permite ajustar os seletores e repetir o teste. |
| Depósito | Relacionar os símbolos das caixas aos códigos das vagas e liberar a passagem na outra época. | O encaixe recusa uma caixa incompatível. As duas ordens de encaixe liberam a passagem. |
| Corredor de Serviço | Ler a ficha de ronda, revelar os símbolos com a lanterna e percorrê-los na ordem indicada. | Uma marca fora de ordem recebe aviso. As três marcas liberam a grade, e a lanterna segue no inventário. |
| Sala 2 | Deduzir a lente e o fotograma com a ficha de Helena e as duas tabelas do console. | O fotograma incorreto mostra o corredor vazio, e outra lente desfoca a entrega no trecho correto. |
| Saguão | Associar o depoimento de Marta ao filme descrito no programa e confrontar o relatório. | A mesa exige três fontes e permite revisar a hipótese sem reler os documentos. |
| Administração | Ordenar os fatos, distinguir a medição da impressão e identificar a conclusão sustentada. | Uma ordem incorreta reinicia a cronologia. Uma hipótese incorreta preserva a cronologia já concluída. |
| Arquivo Fechado | Cruzar as relações entre os símbolos com a sequência em que o leitor percorre as posições. | Uma disposição incorreta mantém a tampa fechada. A correta libera a coleta do Rolo B após a abertura. |
| A Última Sessão | Combinar a máscara no Passado, o formato no Presente e a ordem A → B. | Duas máscaras são recusadas com os rolos montados. A correta inicia os quatro depoimentos e o epílogo. |

## Curva de dificuldade

A Cabine introduz o cruzamento de duas pistas, com pressão de tempo após acionar a placa. Da Bilheteria à Sala 2, a campanha aumenta a quantidade de relações a interpretar e combina dedução com preparação de equipamento, manipulação ou iluminação. O Saguão e a Administração exigem comparar fontes e sustentar uma conclusão. A Administração tem o maior encadeamento de decisões documentais, com cronologia e hipótese em duas etapas. O Arquivo muda o desafio para um arranjo espacial, e a sala final reúne uma escolha entre épocas e a ordem de montagem aprendida com a investigação.

Os percursos confirmaram que o caminho sem ajuda é viável e que pedir dicas preserva a solução em andamento. A avaliação da dificuldade percebida segue no teste manual da campanha. Para comparar as fases com jogadores, registre onde houve a primeira tentativa incorreta, qual pista foi relida, em que momento houve pedido de ajuda e qual nível resolveu a dúvida. O cronômetro da Cabine deve ser avaliado separadamente da carga de interpretação.

## Menu e persistência

- **Novo Jogo** abriu a confirmação com foco em **Cancelar**. Cancelar preservou o progresso. Confirmar depois de uma campanha concluída reiniciou as dez fases e o inventário do perfil isolado.
- A derrota na Cabine levou a **00:00**. **Tentar novamente** devolveu o relógio a **03:00**, os fragmentos a **0/2** e o carrinho ao ponto de partida.
- Depois da vitória da Cabine, voltar ao menu mostrou **Memórias 1/1**. **Continuar** abriu a Bilheteria do início. O outro percurso avançou pelo botão **Próxima fase**.
- Cada fase iniciou de mãos vazias. A lanterna foi coletada no Corredor e esteve disponível nas fases seguintes. A coleta no Arquivo forneceu o Rolo B ao final.
- Os dois percursos registraram **Campanha concluída** e **Memórias 10/10**. As ilustrações da Sala 2 e de Helena foram conferidas na paginação do menu.
- Ao abrir o mesmo perfil em outro processo da Unity, o menu manteve a campanha concluída, Memórias 10/10 e as dez fases liberadas. Os registros foram **CAMPANHA_SAVE_OK** e **CAMPANHA_REABERTA_OK**.

Os registros da passagem são **CAMPANHA_PERCURSO_OK** e **CAMPANHA_CONTINUA_OK**. O indexador de busca do Unity Editor registrou uma exceção durante as inicializações. Os percursos chegaram ao fim.

A partida humana com teclado e mouse no executável ainda precisa conferir ritmo, leitura, circulação e áudio. Os [roteiros das fases](VALIDACAO_8_DICAS_CABINE.md#curva-proposta-para-a-campanha) indicam as pistas e as interações a observar.
