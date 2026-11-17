# Validação da campanha 2C.3 · Cabine

## Resultado na v1.44

**Falha reproduzida.** Mesmo depois de coletar a chave, o texto do objetivo no Passado continuava pedindo a chave e o fragmento. O comando de interação com E lê o programa. Chave e fragmentos são coletados ao encostar neles.

**Correção.** O objetivo menciona o contato e passa a indicar somente o item que ainda falta. As duas ordens de coleta conduzem à mesma instrução de retorno ao projetor. O objetivo para o fragmento final também indica o contato, depois de a tampa abrir.

| Verificação | Resultado |
|---|---|
| Compilação com referências Unity | 93 scripts compilados para Player e Editor. |
| Regressão do objetivo | O teste reproduziu a mensagem antiga após pegar a chave. Depois da correção, verificou a coleta nas duas ordens e a orientação para o fragmento final. |
| Lógica da tentativa | 36 verificações usando os scripts reais e APIs substitutas. Incluem abertura, pista opcional, restrições da porta e da placa, contagem e pausa, erro e acerto de sequência, liberação do conteúdo, vitória, derrota com vitória prévia salva, estado inicial de uma nova tentativa e destinos de avanço/reinício. |
| Cena e recursos | 542 objetos da cena lidos. Conferidos relógio de 180 s, referências aos itens e à placa, triggers da chave e dos fragmentos, símbolos do programa contra a configuração do painel, evento do clipe e botões de resultado. |
| Editor | Tentativa em cópia com nome de produto separado. O canal de licenciamento esgotou o tempo de espera aos 60 s e a inicialização falhou após cerca de 75 s. O Editor foi encerrado aos 95 s sem chegar ao Play Mode. |

As verificações de lógica acionaram os callbacks diretamente. O movimento, os contatos de física, a execução real do clipe, a navegação do HUD e a gravação nativa ficam pendentes.

## Validação em jogo

Use Unity 6000.6.6f1. Abra MenuPrincipal e selecione Cabine. Para conferir o desbloqueio desde o zero, use uma cópia com Product Name distinto. Use estes casos em conjunto com T-03 de [AUDITORIA](AUDITORIA.md) e, se necessário, os roteiros de [física](VALIDACAO_2A.md) e [avanço](VALIDACAO_2C2.md).

| Caso | Ação e critério de aceitação |
|---|---|
| Entrada | Leia o ingresso e pressione Enter. WASD move, Shift esquerdo corre, Espaço pula e C agacha. A contagem fica em 03:00 até ativar a placa. |
| Pista e coleta | Use E no projetor e depois no programa. Encoste primeiro na chave. O HUD pede só o fragmento. Repita em outra tentativa com o fragmento primeiro e confira a orientação inversa. Após pegar os dois, o objetivo aponta o projetor. |
| Porta e placa | Volte ao Presente e use E na porta técnica. Passe à direita do carrinho e empurre-o com W na direção da placa. Quando o carrinho entrar, a grade sobe, o HUD atualiza e a contagem começa. |
| Painel | Passe sob a grade. Pressione J e confira que a contagem para durante a leitura. Encerre a leitura, tente uma ordem errada e confirme 0/3. Use Estrela → Círculo → Lua. |
| Fragmento e vitória | Aguarde a tampa terminar de subir. Encoste pela frente do compartimento, confira 2/2 e atravesse a saída verde. Na vitória, Próxima fase abre a Bilheteria. Confira o registro da Cabine em Memórias após sair e reabrir. |
| Derrota e repetição | Em nova tentativa com memória já salva, ative a placa e deixe o tempo chegar a zero. Próxima fase fica oculto. Tentar novamente restaura a abertura, 0/2, 03:00 parado, a pista pendente e os mecanismos fechados. |

A [revisão da Bilheteria](VALIDACAO_2C3_BILHETERIA.md) foi autorizada e concluída em código e configuração. Estes casos da Cabine ainda aguardam Play Mode.
