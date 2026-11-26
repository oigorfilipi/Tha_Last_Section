# Pistas e dicas de A Última Sessão

A v1.111 revisa a décima fase. A preparação exige escolher uma máscara no Passado. O teste da projeção acontece no Presente, depois da montagem dos dois rolos.

| Fonte | Informação |
|---|---|
| Anotação de Helena | A primeira metade vem antes da segunda. A mesa de exibição indica o formato usado para enquadrar as entrevistas. |
| Placa Exibir no Presente | Indica o formato dos depoimentos. |
| Placa Máscaras no Passado | Relaciona três formatos às posições do seletor. |

Use **J** para consultar a anotação depois de recuperar o rolo B. Com **E**, o seletor percorre as máscaras no Passado e o HUD mostra a posição atual. No Presente, monte os rolos seguindo a anotação e teste **Exibir**. Uma tentativa com a máscara incorreta mantém os rolos na mesa. Volte ao seletor e ajuste a posição. **H** abre a ajuda do objetivo atual. Revele cada dica adicional com **H** ou pelo botão. **Esc** preserva a dica ao pausar.

Em **CasoUltimaSessao**, o campo **Screening Mask** alimenta a placa Exibir, o teste da montagem e o número indicado no terceiro nível da ajuda. **Guidance** reúne as metas e os três textos de cada uma. As placas são instâncias editáveis na cena. O formato de tela da projeção atual é **16:9**.

## Verificações na Unity

- A cápsula percorreu oito trechos por época, com amostras de 5 cm. A Unity conferiu a tela e o letreiro da câmera de exibição em 16:9 e 16:10. As duas placas ficaram legíveis nas capturas. [Máscaras](Dicas_Ultima_Sessao_Mascaras.png) · [Mesa de exibição](Dicas_Ultima_Sessao_Montagem.png)
- O ensaio de Play Mode conferiu que **J** exige o registro do rolo B, que o encaixe B depende do A e que a mesa exige os dois rolos. O teste encontrou uma única máscara com o formato indicado na mesa. O equipamento recusou as duas outras e conservou os rolos montados durante a correção no Passado. [Anotação](Dicas_Ultima_Sessao_Anotacao.png)
- Passaram os três níveis de ajuda, a navegação com setas e Enter, os cliques e o bloqueio de novas dicas durante a pausa. A ajuda conservou o nível ao reabrir e respeitou a consulta, a projeção e o epílogo. [Ajuda](Dicas_Ultima_Sessao_Ajuda.png)
- A sequência manteve Orlando, Marta, Inês e Helena durante 23 s. Cada depoimento foi pausado e retomado. O teste encerrou a campanha pelo epílogo, conferiu **Memórias 10/10** no menu e reabriu a fase com a montagem reiniciada. [Depoimento de Helena](Dicas_Ultima_Sessao_Exibicao.png)
- A Unity regravou a cena reduzida e produziu a mesma serialização da cena nativa. O indexador de busca do Editor registrou uma exceção durante o ensaio, que chegou ao fim.

## Build Windows

A build Windows x64 incluiu **11 cenas**, registrou **zero erros** e gerou **126.487.880 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Roteiro manual

1. Entre em **A Última Sessão** pelo Arquivo Fechado com o rolo B registrado. Leia a anotação com **J** e consulte a placa da mesa do Presente.
2. No Passado, recolha o rolo A. Compare a placa de máscaras com o formato da mesa e ajuste o seletor.
3. No Presente, instale os rolos e use **Exibir**. Em outra visita, teste uma máscara incorreta. Use **H** se precisar e confira se os dois rolos continuam montados depois de corrigir a máscara.
4. Pause durante um depoimento e retome. Ao final, confira a volta ao menu e **Memórias 10/10**. Ainda falta percorrer a fase inteira com teclado e mouse no executável e conferir as legendas e a escuta.
