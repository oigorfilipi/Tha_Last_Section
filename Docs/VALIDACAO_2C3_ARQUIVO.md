# Validação da campanha 2C.3 · Arquivo Fechado

## Resultado na v1.52

O porta-rolos selecionado agora exibe **Cancelar seleção**. As demais posições continuam mostrando **Escolher destino**. Depois que o leitor aceita a ordem, o objetivo indica a espera e as interações deixam a disposição fixa.

O rolo B antes era ativado assim que a tampa começava a subir. O evento **RevealContents** no quadro 35 do clipe agora ativa o rolo quando a abertura está livre. A coleta apresenta a anotação de Helena e seleciona **Próxima fase**, com **Jogar novamente** como alternativa quando o avanço está indisponível.

| Verificação | Resultado |
|---|---|
| Compilação | 93 scripts compilados para Player e Editor com as referências instaladas da Unity. |
| Lógica do Arquivo Fechado | 33 verificações isoladas passaram. Cobriram a ficha por época, as seis disposições, cancelamento, estados de abertura e coleta, foco, pausa, gravação única, repetição e A Última Sessão. |
| Regressão | Passaram os testes isolados das oito fases anteriores e das 1.024 combinações de progresso da campanha. |
| Cena e animação | 665 objetos serializados lidos. Conferidos os seis pontos de interação, as referências dos porta-rolos nas duas épocas, a ficha, a ligação do evento ao componente e o avanço no resultado. A altura prevista no quadro 35 deixa cerca de 32 cm entre a borda inferior do collider da tampa e o topo do collider do rolo. |
| Unity 6000.6.6f1 | A tentativa em cópia isolada ficou bloqueada na inicialização do licenciamento. A abertura real, a mira, o teclado e a persistência na Unity seguem pendentes. |

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Entre no Arquivo Fechado pelo resultado da Administração ou pelo seletor de fases, se já estiver desbloqueado. Use dados de teste sem o rolo B salvo para confirmar o desbloqueio.

| Caso | Como testar e o que esperar |
|---|---|
| Ficha e cancelamento | No Presente, use **E** no leitor à esquerda do armário. Ele deve pedir a ficha. Vá ao Passado e leia a ficha na bancada à esquerda. Confira a consulta com **J**. Selecione um porta-rolos e mire nele novamente. **E** cancela a seleção e apaga a luz indicadora. |
| Troca e leitura incorreta | Confira a ordem inicial Círculo, Barra, Triângulo no leitor. Ele deve recusar. Selecione uma posição no Passado, visite o Presente e retorne. A seleção pendente deve continuar indicada. Confira se duas posições escolhidas trocam os símbolos nas duas épocas. |
| Ordem correta e abertura | Monte **Triângulo → Círculo → Barra**. No Presente, pressione **E** no leitor. A tampa sobe e o objetivo orienta a espera. Verifique que usar o leitor outra vez não reinicia a abertura e que o rolo só fica acessível quando a tampa libera a frente. |
| Pausa e retomada | Pause durante a abertura se possível e confira que o movimento retoma ao despausar. Para testar a troca durante a subida, aproxime o projetor do leitor em uma cópia de teste da cena e acione os dois em sequência. Ao retornar ao Presente, confira que a animação termina e libera o rolo. |
| Conclusão | Mire no rolo B e pressione **E**. O resultado deve destacar **Próxima fase**, e **Enter** deve carregar **A Última Sessão**. Confira **Memórias** depois de reabrir o jogo. Em outra tentativa, use **Jogar novamente** e confirme que a ficha e os símbolos voltam ao estado inicial. |

A [revisão de A Última Sessão](VALIDACAO_2C3_ULTIMA_SESSAO.md) foi concluída em código e configuração. Os casos do Arquivo Fechado ainda aguardam Play Mode.

A ampliação da v1.100 e o ensaio nativo da coleta e da progressão estão no [roteiro atual do Arquivo Fechado](VALIDACAO_7_ARQUIVO.md).
