# Pistas e dicas do Arquivo Fechado

A v1.110 revisa a nona fase. O jogador cruza a ficha de Helena com a sequência de leitura da estação de conservação. As posições numeradas aparecem acima dos três porta-rolos nas duas épocas.

A v1.122 revisa o alojamento, o curso e os colisores da tampa. A lata e a faixa aparecem quando a tampa para. [Revisão da tampa do rolo B](VALIDACAO_9_TAMPA_ROLO_B.md)

## Pistas e comandos

| Fonte | O que permite deduzir |
|---|---|
| Ficha de Helena no Passado | A barra fica entre as duas marcas na sequência de leitura, e o círculo vem antes do triângulo. |
| Placa do leitor no Presente | O aparelho percorre as posições na sequência 2 → 3 → 1. |
| Placas dos porta-rolos nas duas épocas | A posição física de cada marca pode ser conferida depois de uma troca. |

Selecione dois porta-rolos com **E** no Passado para trocá-los. Interaja de novo com o mesmo porta-rolo para cancelar a seleção. A disposição e a seleção são preservadas ao trocar de época. Use **J** para consultar a ficha depois da leitura inicial. Use **H** para abrir a ajuda e solicite cada nível adicional com **H** ou pelo botão na janela. A ficha e a ajuda preservam o estado da tentativa. **Esc** pausa a partida.

Em **CasoArquivo**, os campos **First Position**, **Second Position** e **Third Position** alimentam a placa e a lógica de verificação. Os campos **First Marker**, **Second Marker** e **Third Marker** definem os símbolos esperados nessa ordem. O asset também reúne três dicas para cada um dos cinco objetivos com ajuda. O leitor fornece feedback para a disposição incorreta, e a coleta fica disponível ao terminar a abertura da tampa.

## Verificações na Unity

- O Editor conferiu oito trechos de circulação por época, com amostras a cada 5 cm, e capturou o mapa nas qualidades Padrão e Econômica.
- O ensaio usou a mira e as interações da cena. O leitor exigiu a ficha, recusou a disposição inicial e aceitou uma única disposição entre seis permutações. O teste obteve a solução cruzando as relações da ficha com a sequência da placa.
- Duas partidas usaram trocas distintas. Uma começou pela posição 1 e abriu as dicas, e a outra começou pela posição 3 e seguiu pelas pistas do cenário. Foram conferidos **J**, **H**, **Esc**, os botões da ajuda e o cancelamento de seleção.
- Nas duas partidas, o **Rolo B** ficou protegido durante os **89 cm** de movimento da tampa e chegou a **A Última Sessão** pelo fluxo da campanha. Uma nova visita restaurou a disposição, a ficha pendente e a tampa fechada, com as memórias preservadas.
- A cena regravada no Editor produziu a mesma versão nativa usada no ensaio. O indexador de busca do Editor registrou uma exceção durante a execução. [Ficha](Dicas_Arquivo_Ficha.png) · [Posições](Dicas_Arquivo_Posicoes.png) · [Placa do leitor](Dicas_Arquivo_Leitor.png) · [Ajuda](Dicas_Arquivo_Ajuda.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **126.481.746 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. As verificações geraram os registros `ARQUIVO_DICAS_WINDOWS_OK` e `ARQUIVO_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra a cena **ArquivoFechado**. Na época do Passado, leia a ficha de Helena no catálogo. Volte ao Presente e aproxime-se do leitor para conferir a sequência na placa.
2. Acione o leitor com a disposição inicial para ver a recusa. Abra a ficha com **J** para comparar as pistas. Se quiser ajuda, abra **H** e revele as dicas uma por vez.
3. No Passado, troque os porta-rolos. No Presente, acione o leitor e aguarde o movimento completo da tampa antes de recolher o rolo.
4. Siga para **A Última Sessão**. Em nova visita ao Arquivo Fechado, confira o estado inicial dos porta-rolos e o registro conservado em **Memórias**.

O percurso completo com teclado e mouse no executável, a leitura em movimento e a escuta do leitor e da tampa seguem para conferência manual.
