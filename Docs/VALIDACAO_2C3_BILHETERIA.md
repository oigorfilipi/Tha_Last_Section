# Validação da campanha 2C.3 · Bilheteria

## Sincronização da gaveta na v1.85

O ensaio da v1.82 reproduziu leitura e gravação com o Animator ainda no início da abertura. Nesta entrega, a gaveta selecionada aguarda o estado **Abrir** chegar ao fim. Durante o movimento, o HUD pede para aguardar e a mira na gaveta indica **Gaveta abrindo…**. O registro fica oculto e a tentativa de leitura é recusada. Quando o movimento termina, o registro aparece e a leitura conclui a fase uma vez.

O clip compartilhado de **0,55 s** e o prefab da gaveta permaneceram iguais. O prefab conserva o estado do Animator quando sai da época. O código usa o progresso do Animator para acompanhar o tempo efetivo do clip. [Inventário de animações](ANIMACOES.md)

Passaram 12 verificações específicas do tempo da gaveta e 44 da Bilheteria, com a abertura em 0%, 50% e 99%, seleção incorreta, conclusão, repetição e avanço. Também passaram 36 verificações da Cabine e 53.367 asserções de regressão com APIs substitutas. A compilação dos 95 scripts de gameplay passou para Player e Editor. O jogador confirmou que o teste funcionou na Unity. O log da sessão registra entrada na Bilheteria, Play Mode e retorno ao menu. O destino Manutenção passou no ensaio isolado.

## Resultado na v1.45

O teste reproduziu dois avisos incorretos. A mira mostrava **[E]** para gavetas que ainda exigiam as pistas. Após abrir a gaveta correta, as três anunciavam que o registro estava disponível.

Agora a mira explica que é preciso ler as duas pistas. Depois disso, oferece a ação **[E]** nas três gavetas. Após a abertura, o aviso de registro aparece só na gaveta aberta. Uma escolha errada mantém a gaveta fechada e aponta a consulta das pistas com **J**. A conclusão ocorre ao ler o registro revelado.

| Verificação | Resultado |
|---|---|
| Compilação | Os 93 scripts próprios passaram nas configurações Player e Editor. |
| Lógica da Bilheteria | 44 verificações com os scripts reais e APIs substitutas. Abertura, pistas nas duas ordens, consulta com J, tentativa errada, Animator solicitado uma vez, leitura de conclusão, reinício, progresso sem duplicação e destino Manutenção. |
| Regressão da campanha | As 36 verificações isoladas da Cabine passaram. O teste de progressão conferiu novamente 1.024 combinações de save. |
| Cena e recursos | 476 objetos lidos. Conferidos os grupos de época, as posições das gavetas, a solução do assento 04 no asset CasoBilheteria, o clipe AbrirGaveta, o collider do registro e os botões de resultado. |
| Editor | O licenciamento já impediu o Play Mode na tentativa anterior com Unity 6000.6.6f1. Alcance da mira, visual da animação, leitura do resultado, PlayerPrefs nativo e carregamento efetivo aguardam execução. |

## Validação em jogo

Abra **MenuPrincipal** no Unity 6000.6.6f1. Para usar uma campanha vazia sem substituir o save pessoal, rode uma cópia com outro **Product Name**. Conclua a Cabine ou selecione a **Bilheteria** se ela já estiver liberada.

| Caso | Procedimento e resultado esperado |
|---|---|
| Entrada e gavetas sem pistas | Feche a abertura com Enter. Mire nas três gavetas. O aviso pede as duas pistas. Pressionar E não abre nenhuma. |
| Pistas nas duas épocas | No Presente, leia o canhoto à esquerda. Troque de época no projetor e leia o mapa à direita. Use J com apenas uma pista e depois com as duas. Em outra tentativa, leia primeiro o mapa. As duas ordens permitem prosseguir. |
| Escolha errada | Volte ao Presente e tente as gavetas laterais. Elas continuam fechadas e o HUD sugere consultar as pistas com J. O registro fica oculto. |
| Abertura e leitura | Abra a gaveta central. Durante a abertura, o HUD pede para aguardar. Mire na frente da gaveta e tente E antes de ela terminar. Aguarde o fim da animação e pressione E no registro. A tela mostra a anotação das 22h17 e os botões de resultado. |
| Pausa e época | Pause no início da abertura e retome. Confira que o registro só aparece depois de a gaveta terminar. Se retornar ao Passado e depois ao Presente, confira o estado da gaveta e a disponibilidade do registro. |
| Avanço, memória e repetição | **Próxima fase** abre a Manutenção. Confirme o registro em **Memórias** após fechar e reabrir. Em outra conclusão, use **Jogar novamente**. A fase reabre com as duas pistas pendentes, as gavetas fechadas e a memória anterior disponível no menu. |

O percurso anterior da campanha abriu a Bilheteria e avançou até o final. O jogador confirmou a correção da gaveta da v1.85 em Play Mode. [Validação da campanha v1.76.1](VALIDACAO_CAMPANHA_V1_76.md)
