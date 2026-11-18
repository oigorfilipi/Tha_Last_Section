# Validação da campanha 2C.3 · Saguão

## Resultado na v1.50

A comparação abria com o foco vazio. As três respostas e **Voltar** tinham a navegação desativada. Agora a primeira resposta recebe foco e ganha destaque. As setas verticais percorrem as opções e **Enter** confirma. O jogador pode continuar usando o mouse.

O foco é recuperado se for perdido no painel e respeita a pausa. O resultado seleciona **Próxima fase** quando o avanço está disponível. Se estiver bloqueado, seleciona **Jogar novamente**.

| Verificação | Resultado |
|---|---|
| Compilação | Os 93 scripts passaram para Player e Editor. |
| Lógica do Saguão | 29 verificações com os scripts reais e APIs substitutas. Cobriram as fontes por época, o fotograma, a comparação, as duas respostas erradas, o retorno, a pausa, a recuperação de foco, a resposta correta, o save, o reinício e a solicitação de Administração. |
| Regressão | Passaram os ensaios isolados das seis fases anteriores e as 1.024 combinações de progresso da campanha. |
| Cena e recursos | 509 objetos lidos. Conferidos os quatro botões de comparação, os links verticais, as cores de foco, a associação da foto à Sala 2 e a ordem das cenas. A estimativa do texto de comparação foi de 156 px para 176 px de altura disponível. |
| Teclado | A cena usa o módulo de UI do Input System. A configuração padrão do pacote liga **Navigate** às setas. A entrega de teclas aos botões e a aparência da seleção aguardam o Editor. |
| Unity | A tentativa anterior de Play Mode, durante a revisão da Sala 2, ficou bloqueada no licenciamento. O teclado real, a pausa, a renderização e a transição em jogo permanecem pendentes. |

Os ensaios isolados verificaram o foco e as ações por chamadas de teste. A execução física das teclas e o comportamento nativo da interface precisam ser confirmados em jogo.

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Entre no **Saguão** pelo resultado da Sala 2 ou selecione a fase já desbloqueada.

| Caso | Procedimento e resultado esperado |
|---|---|
| Fontes e fotograma | Feche a abertura. Abra o fotograma com J e confirme a foto da testemunha. Tente usar a mesa sem ambas as fontes. Leia o relatório no Presente e converse com Marta no Passado. A mesa só libera a comparação depois das duas leituras. |
| Navegação e volta | Use E na mesa. A primeira resposta já aparece destacada. Pressione ↓ até **Voltar**, use ↑ para retornar a uma resposta e chegue novamente a **Voltar**. Pressione Enter. O movimento volta e as fontes permanecem consultadas. |
| Respostas erradas | Reabra a mesa e confirme as duas primeiras respostas. O aviso pede que você confira o depoimento de Marta. As fontes continuam visíveis e nenhuma conclusão é salva. |
| Foco e pausa | Durante a comparação, clique fora dos botões. Confira que as setas voltam a funcionar. Pause com Esc e use as setas no menu de pausa. Retome a partida e confirme o foco na comparação. |
| Resposta e avanço | Selecione **Outro filme entrou no lugar dos depoimentos**. O resultado mostra o depoimento e destaca **Próxima fase**. Enter deve abrir **Administração**. Em outra tentativa, use ← ou → para acessar Repetir ou Voltar ao menu. Confirme a memória após reabrir o jogo. |
| Mouse | Reabra a comparação e confirme que as três respostas e **Voltar** aceitam clique. |

A [revisão da Administração](VALIDACAO_2C3_ADMINISTRACAO.md) foi autorizada e concluída em código e configuração. Os casos do Saguão ainda aguardam Play Mode.
