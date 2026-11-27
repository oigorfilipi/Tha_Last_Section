# Pistas e dicas da Sala 2

A v1.107 revisa a sexta fase. A ficha de Helena registra o intervalo entre a entrega e a saída de Inês e identifica o tipo de lente usado na conferência. No Presente, as tabelas do console traduzem as pistas em ajustes.

A v1.121 sincroniza a abertura com os três resultados. A tela acende depois que o obturador libera a objetiva. [Revisão do obturador](VALIDACAO_9_OBTURADOR_SALA2.md)

## Da ficha à projeção

| Fonte | Informação |
|---|---|
| Ficha de Helena no Passado | A entrega aconteceu dois minutos antes da saída lateral registrada às 22h19. Helena usou a lente de conferência. |
| Tabela de lentes no Presente | Relaciona os três nomes das lentes aos valores em milímetros. |
| Índice do rolo no Presente | Relaciona três horários aos números dos fotogramas. |

Leia a ficha na bancada à direita da entrada. **J** consulta a ficha já lida. No Presente, use os seletores do console e o botão central **Projetar**. Um trecho incorreto mostra o corredor vazio. Com o trecho correto e outra lente, a entrega aparece desfocada. O HUD indica a meta de comparar a projeção com a ficha. A área marcada na passadeira permite observar a tela inteira.

Com os dois ajustes corretos, os rolos giram e o obturador abre durante a revelação. Ao término, o registro fica disponível à direita da tela. A leitura salva o fotograma ilustrado em **Memórias** e dá acesso ao Saguão.

## Ajuda opcional

**H** abre o primeiro nível da meta atual. O segundo aponta a fonte ou a ação, e o terceiro dá orientação direta. Use **H** novamente ou o botão **Revelar próxima dica**. A seta esquerda seleciona o botão de ajuda, a direita volta a **Continuar** e **Enter** aciona a seleção. **Esc** preserva o nível durante a pausa. Reabrir a ajuda na mesma meta retoma o nível revelado naquela tentativa.

`CasoSala2.asset` contém a ficha, a solução, as texturas e três dicas para cada uma das cinco metas em que a ajuda fica disponível. Durante a revelação, o HUD indica a espera. As duas tabelas são instâncias editáveis de **Placa de orientação**, filhas de **Console de projeção** na cena **Sala2**.

## Verificações na Unity

- O ensaio de circulação conferiu as duas épocas e o enquadramento das quatro quinas da tela em três pontos da área de observação. As duas tabelas ficaram legíveis diante do console.
- Duas partidas chegaram ao Saguão. Uma usou ajuda, leu a ficha e testou as oito combinações incorretas antes do acerto. A outra traduziu a ficha pelas duas tabelas e resolveu a projeção sem pedir ajuda. O teste confirmou que a projeção exige a leitura da ficha.
- O teclado virtual e o evento do botão conferiram os três níveis, a navegação, a pausa, o limite da ajuda e a consulta com **J**. Os retornos de corredor vazio e imagem desfocada receberam orientações distintas sob demanda.
- A pausa congelou a revelação. Os dois rolos e o obturador se moveram, e o registro apareceu após **54 quadros simulados a 60 FPS**. O fotograma apareceu também em Econômica com os efeitos opcionais desligados. A troca de época preservou o resultado e a nova visita repôs os seletores e a ficha, com a memória gravada.
- A cena reduzida às mudanças desta etapa produziu a mesma serialização nativa após ser regravada. O indexador do Editor registrou uma exceção durante o ensaio. [Ficha](Dicas_Sala2_Ficha.png) · [Tabelas](Dicas_Sala2_Tabelas.png) · [Ajuda](Dicas_Sala2_Ajuda.png) · [Fotograma recuperado](Dicas_Sala2_Fotograma.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **126.460.400 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. As verificações geraram `SALA2_DICAS_WINDOWS_OK` e `SALA2_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **Sala2**, troque para o Passado e leia a ficha na bancada de Helena.
2. No Presente, consulte a ficha com **J** e compare o horário e a lente com as duas tabelas. Teste a projeção com **E**. Use **H** se quiser conferir a ajuda em cada meta.
3. Compare o corredor vazio, o desfoque e a imagem recuperada a partir da marca na passadeira. Leia o registro quando a revelação terminar.
4. Abra o Saguão pelo resultado, confira a imagem em **Memórias** e volte à Sala 2 para verificar o estado inicial.

O percurso completo no executável com teclado e mouse, a leitura em movimento e a escuta do projetor seguem para conferência manual.
