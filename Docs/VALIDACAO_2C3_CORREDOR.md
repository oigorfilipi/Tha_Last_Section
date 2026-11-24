# Validação da campanha 2C.3 · Corredor de Serviço

## Resultado na v1.48

A lanterna revela as faixas. O progresso exige mirar na marca iluminada e pressionar **E**. Antes, o objetivo só indicava onde procurar e o comando aparecia ao mirar diretamente no alvo iluminado. Agora o objetivo combina a localização da próxima marca com **Mire e use [E]**. Os três textos foram ajustados ao rótulo existente.

| Verificação | Resultado |
|---|---|
| Compilação | Os 93 scripts passaram para Player e Editor. |
| Lógica do Corredor | 29 verificações com código real e APIs substitutas. Incluíram coleta, lanterna desligada, alvo fora do alcance ou do cone, primeiro colisor obstruindo o feixe, marca fora de ordem, confirmação única, abertura da grade, registro, reinício e solicitação de Sala 2. |
| Regressão | Passaram os ensaios isolados da Cabine, da Bilheteria, da Manutenção, do Depósito e as 1.024 combinações de progresso da campanha. |
| Cena e recursos | 524 objetos lidos. Conferidos a ordem, os grupos de época, a grade, o registro e o destino. Para cada marca, pelo menos um ponto de observação apresentou linha de visão livre e distância menor que 3 m no cálculo geométrico. |
| Texto do objetivo | A medição com Liberation Sans a 18 px ficou entre 367 e 503 px para uma largura disponível de 590 px. A posição e a renderização na Unity seguem pendentes. |
| Unity | O licenciamento bloqueou a última tentativa de Play Mode na revisão da Manutenção. O Corredor ainda exige execução para confirmar feixe, alcance na mira, animação, travessia, gravação nativa e transição real. |

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Avance do Depósito ou selecione o **Corredor de Serviço** desbloqueado.

| Caso | Ação e resultado esperado |
|---|---|
| Lanterna e troca de época | Feche a abertura, passe para o Passado e pegue a lanterna na bancada à esquerda com E. Volte ao Presente e confirme o modelo em mãos e o estado da luz. |
| Luz desligada e feixe fora do alvo | Pressione F para desligar. Uma marca pendente fica oculta. Ligue a luz e desvie o feixe ou mire por trás de um obstáculo. Uma faixa só deve aparecer com feixe livre dentro do alcance e do cone. |
| Ordem das marcas | Comece pelo rodapé esquerdo após o posto, vá ao lado direito antes da curva e depois ao rodapé esquerdo após a curva, antes da grade. Tente o segundo par antes do primeiro. A marca fora de ordem pode aparecer sob o feixe, mas só a marca indicada acrescenta uma confirmação com E. |
| Grade e registro | Com 3/3, aguarde a grade subir. Atravesse e leia o registro das 22h19. **Próxima fase** deve abrir a **Sala 2**. **Jogar novamente** deve restaurar a lanterna à bancada, o contador a 0/3 e a grade fechada. Confira o registro em **Memórias** após reabrir o jogo. |
| Qualidade visual | Repita a revelação das marcas nos modos Padrão e Econômico, com efeitos ativados e desativados. Confira a leitura das faixas baixas e do objetivo. |

A [revisão da Sala 2](VALIDACAO_2C3_SALA2.md) foi autorizada e concluída em código e configuração. Os casos do Corredor de Serviço ainda aguardam Play Mode.

Na v1.97, o [ensaio no Corredor de Serviço ampliado](VALIDACAO_7_CORREDOR.md) confirmou a revelação e o registro em ordem, a grade e a transição à Sala 2. O feixe e a mira passaram a filtrar os colisores do próprio jogador.
