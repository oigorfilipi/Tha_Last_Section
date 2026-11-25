# Validação da campanha 2C.3 · Administração

## Resultado na v1.51

O quadro abria sem seleção e com navegação por teclado desativada. Agora o primeiro documento exibido recebe destaque. As setas verticais percorrem as escolhas e **Voltar**, e **Enter** confirma. O foco volta para um botão disponível quando a opção selecionada é usada ou o painel fica sem seleção. O resultado seleciona **Próxima fase**, ou **Jogar novamente** se o avanço estiver bloqueado.

O protocolo ficava disponível assim que a gaveta começava a abrir. Agora o quadro fecha ao completar a cronologia e o objetivo orienta a espera. O protocolo só aparece no Presente, quando o Animator termina a abertura.

| Verificação | Resultado |
|---|---|
| Compilação | 93 scripts compilados nas configurações Player e Editor com as referências instaladas da Unity. |
| Lógica da Administração | 26 verificações com os scripts reais e APIs substitutas. Cobriram três documentos, duas épocas, diário, ordem incorreta, foco, pausa, retorno, final da animação, save único, repetição e solicitação do Arquivo Fechado. |
| Regressão | Passaram os testes isolados das sete fases anteriores e as 1.024 combinações de progresso da campanha. |
| Cena e recursos | 666 objetos da cena lidos. Conferidos os quatro botões do quadro, os cliques existentes, os botões do resultado, as cinco estações de interação, o documento inicial inativo, o vínculo com o Animator, os keyframes e a ordem das cenas no build. |
| Unity 6000.6.6f1 | A tentativa em cópia isolada falhou na inicialização do serviço de licença antes do Play Mode. O teclado real, a animação, a linha de visão até o protocolo e a persistência no Editor seguem pendentes. |

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Entre na Administração pelo resultado do Saguão ou pelo seletor de fases, se ela já tiver sido desbloqueada. Para verificar a primeira gravação, use um perfil de teste sem o protocolo salvo.

| Caso | Como testar e o que esperar |
|---|---|
| Pistas nas duas épocas | No Presente, leia com **E** o controle da rede à esquerda e o relatório à direita. O quadro ao fundo pede as três pistas. Use **E** no projetor para ir ao Passado e leia a ordem de recolhimento no escritório. Com **J**, confira os horários 21h40, 22h17–22h19 e 22h26. Reler um documento mantém a contagem. |
| Quadro pelo teclado | Volte ao Presente e use **E** no quadro ao fundo. O relatório começa em destaque. Use **↑**, **↓** e **Enter**. Confirme que Voltar fecha o quadro e que **J** continua consultando as pistas. Teste pelo mouse também. |
| Erro, correção e pausa | Escolha o relatório primeiro. A contagem do quadro volta a zero e os documentos permanecem no diário. Escolha a ordem de recolhimento. Confirme que ela fica desativada e que o teclado ainda chega ao controle da rede, ao relatório e a Voltar. Pause e retome para conferir a seleção. |
| Abertura | Escolha **Ordem de recolhimento → Controle da rede → Relatório de encerramento**. O quadro fecha. Aproxime-se do armário à direita e mire na gaveta. O protocolo só deve aparecer no fim da abertura. Confira se o documento pode ser alcançado pela frente do armário. Se possível, pause durante o movimento e retome para conferir que o registro aparece após a animação. |
| Registro e avanço | Após a abertura, mire na cópia e use **E**. O resultado destaca **Próxima fase** e **Enter** carrega **Arquivo Fechado**. Confira a cópia em **Memórias** depois de reabrir o jogo. **Jogar novamente** inicia uma nova tentativa com contagem zero e gaveta fechada. |

A [revisão do Arquivo Fechado](VALIDACAO_2C3_ARQUIVO.md) foi autorizada e concluída em código e configuração. Os casos da Administração ainda aguardam Play Mode.

Na v1.99, o [ensaio em Play Mode da Administração ampliada](VALIDACAO_7_ADMINISTRACAO.md) confirmou os controles do quadro pelo teclado virtual, a pausa, a abertura da gaveta, a leitura e a progressão ao Arquivo Fechado.
