# Validação da campanha 2C.3 · Sala 2

## Resultado na v1.49

A combinação correta ativava o registro no mesmo instante em que a tela começava transparente. O teste que chamou a interação de leitura diretamente reproduziu a conclusão e o save antes de o fotograma aparecer.

A combinação correta passa pelo estado **Revelando**. O objetivo orienta a esperar e o console conserva o ajuste. O evento do clipe chama **CompleteReveal** no quadro 53 e ativa o registro. A leitura continua sendo a ação que salva o fotograma e libera o avanço.

| Verificação | Resultado |
|---|---|
| Compilação | Os 93 scripts passaram para Player e Editor. |
| Lógica da Sala 2 | 57 verificações com os scripts reais e APIs substitutas. As nove combinações foram exercitadas. Os testes incluíram ficha obrigatória, projeções de diagnóstico, ajustes após erro, tentativa de registro precoce, ação repetida durante a revelação, evento, save, resultado ilustrado, repetição e destino Saguão. |
| Regressão | Passaram os ensaios isolados da Cabine, da Bilheteria, da Manutenção, do Depósito, do Corredor de Serviço e as 1.024 combinações de progresso da campanha. |
| Cena e recursos | 495 objetos lidos. Conferidos os cinco pontos de interação, as três texturas, o vínculo do componente ao Animator e o destino da progressão. No evento do quadro 53, a opacidade calculada a partir das curvas do clipe é de aproximadamente 99,97%. O Animator conserva o estado quando o Presente é desativado. |
| Unity 6000.6.6f1 | O Editor iniciou em uma cópia isolada. O canal de licenciamento excedeu 60 s e o log registrou falha de inicialização após cerca de 75 s. O processo de teste foi encerrado aos 98 s sem alcançar Play Mode. |

O teste isolado chamou o evento explicitamente. A execução pelo Animator, a projeção visível, a pausa, a troca de época e a transição efetiva precisam ser confirmadas no jogo.

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Avance pelo resultado do Corredor de Serviço ou selecione a **Sala 2** desbloqueada.

| Caso | Procedimento e resultado esperado |
|---|---|
| Ficha obrigatória | Antes de visitar o Passado, ajuste a lente para 50 mm e o fotograma para 17. Pressione E no disparador. O console orienta a consultar a ficha e a tela permanece sem nova projeção. Leia a ficha de Helena no Passado e reabra com J. |
| Tentativas erradas | No Presente, projete um fotograma diferente de 17. A imagem deve mostrar o corredor vazio. Projete 17 com uma lente diferente de 50 mm. A imagem deve ficar desfocada. O registro permanece oculto e os seletores aceitam ajustes. |
| Revelação | Projete 17 com 50 mm. Observe o obturador e o aparecimento gradual da imagem. Pressione E novamente no console. O aviso pede para aguardar e a revelação continua. O registro aparece à direita da tela perto do fim. |
| Pausa e época | Pause logo após iniciar a solução correta e retome. Confira que o fotograma termina de aparecer e que o registro fica disponível uma vez. Troque de época antes da leitura e confirme que o fotograma e o registro permanecem disponíveis ao regressar ao Presente. |
| Registro e avanço | Leia o registro e confirme o fotograma de Helena e Inês no resultado. **Próxima fase** abre o **Saguão**. Confira o item ilustrado em **Memórias** depois de reabrir o jogo. **Jogar novamente** restaura 35 mm, fotograma 12, ficha pendente e registro oculto. |

A [revisão do Saguão](VALIDACAO_2C3_SAGUAO.md) foi autorizada e concluída em código e configuração. Os casos da Sala 2 ainda aguardam Play Mode.

Na v1.98, o [ensaio em Play Mode da Sala 2 ampliada](VALIDACAO_7_SALA2.md) confirmou a ficha obrigatória, as nove combinações, a pausa, a troca de época, a liberação pelo Animator e a progressão ao Saguão.
