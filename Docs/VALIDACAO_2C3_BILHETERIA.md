# Validação da campanha 2C.3 · Bilheteria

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
| Abertura e leitura | Abra a gaveta central. Confira a animação. Apenas a central indica o registro. Mire no registro em frente à gaveta e pressione E. A tela mostra a anotação das 22h17 e os botões de resultado. |
| Avanço, memória e repetição | **Próxima fase** abre a Manutenção. Confirme o registro em **Memórias** após fechar e reabrir. Em outra conclusão, use **Jogar novamente**. A fase reabre com as duas pistas pendentes, as gavetas fechadas e a memória anterior disponível no menu. |

A [revisão da Manutenção](VALIDACAO_2C3_MANUTENCAO.md) foi autorizada e concluída em código e configuração. Os casos da Bilheteria ainda aguardam Play Mode.
