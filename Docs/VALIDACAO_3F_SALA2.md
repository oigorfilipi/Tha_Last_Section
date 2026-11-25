# Validação do mapa da Sala 2

## Resultado na v1.60

No Passado, a faixa à direita da entrada leva à placa **Ficha de Helena**. No Presente, a área do console identifica os três comandos **Lente**, **Projetar** e **Fotograma**. A passadeira se alarga entre as fileiras para quem quiser observar o quadro inteiro. Quando o fotograma termina de aparecer, a faixa e a placa **Registro** surgem juntas à direita da tela.

As seis placas reutilizam o prefab **Placa de orientação**. As oito malhas são editáveis na cena `Sala2` e ficam fora da física. A faixa e a placa finais são filhas do registro que o evento `CompleteReveal` ativa.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Cena e circulação | 539 objetos serializados, com IDs únicos. A comparação em planta, numa grade de 5 cm, manteve os pontos alcançáveis no Passado, no Presente com o registro oculto e no Presente com o registro visível. Incluiu os colliders das 18 poltronas. |
| Enquadramento e interação | O modelo geométrico verificou o centro da tela a partir do console e os quatro cantos do quadro a partir de três pontos da área de observação, com proporção 16:9. A análise também confirmou os pontos de mira para projetor temporal, ficha, três comandos e registro nos estados adequados. |
| Placas | Montagens e linhas de visão conferidas. O texto mais largo ocupa 319 px dos 392 px disponíveis na fonte do prefab. |
| Revelação | O registro e a nova sinalização estão desativados no estado inicial. O quadro 53 chama `CompleteReveal` com cerca de 99,97% de opacidade calculada. O Animator conserva o estado ao alternar de época. |
| Compilação e ensaios | Os 93 scripts passaram nos perfis Player e Editor com as referências locais da Unity. Passaram os 57 ensaios da Sala 2, incluindo as nove combinações, e as 53.367 asserções da campanha com substitutos das APIs da Unity. |
| Editor | O WMI retornou erro de acesso a CIM nesta sessão. Na última tentativa em lote, o Editor encerrou durante a inicialização com erro de WMI. Importação e Play Mode desta revisão seguem pendentes. |

## Roteiro pendente no Play Mode

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity`. Selecione **Sala 2** com o registro do Corredor de Serviço salvo ou avance pelo resultado dessa fase. A cena `Sala2.unity` também permite conferir o mapa diretamente.

| Passo | Comportamento esperado |
|---|---|
| Encontrar a ficha | Use **E** no projetor da entrada para ir ao Passado. Siga a faixa à direita, mire na ficha de Helena e leia com **E**. **J** reabre a ficha. |
| Operar o console | Volte ao Presente e use **E** nos comandos acima das placas **Lente**, **Projetar** e **Fotograma**. De frente para o console, confirme que os rótulos correspondem às ações e que a tela dá retorno às tentativas erradas. |
| Observar a imagem | Caminhe entre as poltronas até o trecho mais largo da passadeira. Em 1920 × 1080, confira se a imagem inteira cabe na câmera. Observe o corredor vazio com fotograma incorreto e o desfoque com a lente incorreta. O registro e sua faixa devem continuar ocultos. |
| Revelar o registro | Ajuste **50 mm** e **fotograma 17**, pressione **E** em **Projetar** e acompanhe a revelação. Confira se a faixa e a placa **Registro** aparecem juntas à direita. Siga a partir do corredor central, diante da última fileira, e leia o registro com **E**. |
| Conferir progresso | **Próxima fase** abre o **Saguão**. O fotograma e o registro ficam em **Memórias**. **Jogar novamente** restaura os ajustes iniciais e oculta o registro e sua sinalização. |

O [roteiro da v1.49](VALIDACAO_2C3_SALA2.md) detalha a ficha obrigatória, a pausa e a mudança de época durante a revelação.

A revisão seguinte está no [roteiro do mapa do Saguão](VALIDACAO_3G_SAGUAO.md).

Na v1.98, a nova planta passou na [validação de circulação, enquadramento e progressão](VALIDACAO_7_SALA2.md).
