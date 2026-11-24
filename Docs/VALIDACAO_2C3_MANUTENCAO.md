# Validação da campanha 2C.3 · Manutenção

## Resultado na v1.46

A versão anterior mostrava o registro no início da abertura e aceitava a leitura no mesmo momento. A instrução também continuava pedindo o módulo e o diagrama após obter um deles.

O HUD passa a indicar o que falta. O teste correto energiza o quadro e inicia a tampa. O quadro 35 do clipe chama **RevealContents**, que ativa o registro. A leitura e o salvamento exigem a ativação. O tempo do evento permanece editável no clipe do Animator.

| Verificação | Resultado |
|---|---|
| Compilação | Os 93 scripts passaram para Player e Editor. |
| Lógica da Manutenção | 28 verificações com os scripts reais e APIs substitutas. Incluíram as duas ordens de descoberta, transporte e instalação, teste sem pista, ligação errada, evento de abertura, leitura, gravação, repetição e avanço. |
| Regressão | Os testes isolados da Cabine e da Bilheteria passaram. O evento anterior da Cabine continua ligado ao mesmo método público. Também passaram as 1.024 combinações de progresso de campanha. |
| Cena e recursos | 440 objetos lidos, com vínculos das sete interações, dos grupos de época, da solução e dos botões de resultado. O Animator conserva seu estado ao sair do Presente. No quadro 35, a borda da tampa está cerca de 0,57 m acima do topo do collider do registro na geometria serializada. |
| Unity 6000.6.6f1 | O Editor foi iniciado em uma cópia isolada. O canal de licenciamento esgotou o tempo de espera aos 60 s e o log registrou falha de inicialização após cerca de 75 s. O Editor foi encerrado aos 98 s sem executar o teste em Play Mode. |

Os ensaios de lógica chamaram o evento explicitamente. A execução automática do evento pelo Animator, a passagem entre épocas, o alcance da mira, a gravação nativa e a transição real para o Depósito ainda precisam de Play Mode.

## Validação em jogo

Abra **MenuPrincipal** na versão 6000.6.6f1. Avance da Bilheteria ou selecione a **Manutenção** já desbloqueada. Para testar com progresso vazio, use uma cópia com outro **Product Name**.

| Caso | Procedimento e resultado esperado |
|---|---|
| Entrada e itens | Feche a abertura. No Passado, pegue o módulo à esquerda. O HUD passa a pedir só o diagrama. Em outra tentativa, leia primeiro o diagrama à direita e confira que a instrução pede só o módulo. |
| Transporte e instalação | Volte ao Presente com o módulo. Confira a peça em mãos e use E no encaixe. A representação em mãos some e o módulo aparece no quadro. Sem ler o diagrama, testar ainda mantém o quadro desligado. |
| Rejeição e correção | Leia o diagrama e volte ao Presente. Consulte com J e feche. Teste com a combinação inicial e confirme a rejeição. Ajuste **Cabine → Corredor** e teste novamente. A luz acende e o HUD pede para aguardar a tampa. |
| Registro e época | Observe a tampa à direita. O registro aparece só após a abertura liberar espaço. Antes da leitura, troque para o Passado e volte. Confira que a tampa e o registro permanecem disponíveis no Presente. |
| Conclusão e reinício | Leia o registro das 22h17. **Próxima fase** deve abrir **Depósito**. Depois de fechar e reabrir o jogo, confirme a descoberta em **Memórias**. Em outra conclusão, **Jogar novamente** reabre com o módulo na bancada e o quadro desligado. |

Os casos pendentes anteriores estão nos roteiros da [Cabine](VALIDACAO_2C3_CABINE.md) e da [Bilheteria](VALIDACAO_2C3_BILHETERIA.md). A [revisão do Depósito](VALIDACAO_2C3_DEPOSITO.md) foi autorizada e concluída em código e configuração. Os casos da Manutenção ainda aguardam Play Mode.

Na v1.95, a execução do evento pelo Animator, as duas épocas e a transição ao Depósito passaram no [ensaio em Play Mode da Manutenção ampliada](VALIDACAO_7_MANUTENCAO.md).
