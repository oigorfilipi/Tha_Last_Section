# A Última Sessão ampliada do Cine Aurora

A v1.101 amplia a décima fase em `Assets/TheLastSection/Scenes/UltimaSessao.unity`. A planta passou de **13,10 × 15,42 m** para **20,80 × 29,40 m**, de cerca de **202 m² a 612 m²**, com **6,68 m** de pé-direito.

Para a máscara de projeção e a ajuda introduzidas na v1.111, consulte o [roteiro atualizado](VALIDACAO_8_DICAS_ULTIMA_SESSAO.md).

## Percurso

| Área | Referência no jogo |
|---|---|
| Vestíbulo | O projetor temporal fica antes do pórtico **Sala Principal**. O cartaz e duas arandelas marcam a entrada. |
| Praça de preparação | No Passado, o alinhamento fica à esquerda e a bancada do rolo A à direita. No Presente, a mesa central identifica os encaixes e o botão **Exibir**. |
| Auditório | **40 poltronas** em cinco fileiras, corredor central de **3,32 m** e dois corredores laterais marcados por balizadores. |
| Palco | Estrado de **48 cm**, degraus laterais, cortinas pregueadas e letreiro **Cine Aurora** acima da tela de **9,60 × 5,40 m**. |

## Recursos editáveis

A [fonte Blender](../Arte/UltimaSessao/Ultima_Sessao_Aurora.blend) tem poltrona, balizador, cortina lateral, moldura do palco, mesa de montagem e bancada de preparação. O Blender 5.2.2 reabriu os seis módulos e conferiu as UVs das **93 malhas**. Os FBX estão em `Assets/TheLastSection/Arte/UltimaSessao` e os prefabs em `Assets/TheLastSection/Prefabs/UltimaSessao`. [Modelos no Blender](Modelos_UltimaSessao_Blender.png)

Na Hierarchy, **Sala principal do Cine Aurora** agrupa o vestíbulo, as fileiras, a praça, os corredores e o palco. **Versões da sala principal** contém os mecanismos de cada época. A **Câmera da exibição** está centralizada diante da tela. **CasoUltimaSessao** guarda os quatro fotogramas e as legendas.

## Circulação e exibição

- Na Unity 6000.6.6f1, a cápsula percorreu oito trechos simulados em cada época, com amostras de 5 cm. Em Play Mode, a cápsula passou pela entrada até a mesa, e o raycast do jogador alcançou o projetor e as cinco estações. As visadas da câmera da exibição confirmaram os quatro cantos da tela e do letreiro em **16:9 e 16:10**.
- Em um perfil isolado, o teste confirmou que a montagem exige o rolo B registrado no Arquivo Fechado e que o encaixe de B depende de A. Depois de registrar B no perfil de teste, **J** reabriu a anotação de Helena. O alinhamento feito no Passado foi preservado no Presente. A exibição exigiu as três condições e acionou a câmera, o obturador, o fotograma e as legendas.
- Os quatro depoimentos passaram na ordem **Orlando → Marta → Inês → Helena**, totalizando **23 s**. O teclado virtual pausou e retomou cada depoimento. O teste conferiu a imagem, a legenda e a posição no tempo antes e depois da pausa.
- No epílogo, **Encerrar campanha** recebeu o foco. As setas moveram a seleção entre os dois botões e **Enter** encerrou a campanha. O menu exibiu **Campanha concluída**, e **Memórias 10/10** mostrou Helena. A nova visita reiniciou a preparação e manteve as memórias gravadas.

O indexador de busca da Unity registrou uma exceção durante a execução isolada. O teste concluiu o fluxo e registrou `SESSAO_PLAY_OK`.

## Conferência do layout atual

Em 03/12/2026, a inspeção abriu o layout local com 1.293 objetos e nenhum script ou prefab desvinculado. O grupo **Interface** estava inativo na cena salva. A introdução bloqueava a movimentação, mas a interface que recebe Enter e fecha o painel estava desativada. A revisão reativou o grupo da cena e conferiu a abertura em Play Mode.

O ensaio percorreu o vestíbulo, o corredor central e o lateral. A anotação de Helena, consultada pelo atalho J, exigiu o registro do rolo B no Arquivo Fechado. A mesa bloqueou os encaixes prematuros, exigiu A antes de B e recusou a máscara incorreta. A coleta do rolo A e o ajuste da máscara foram feitos no Passado. Os dois rolos continuaram montados ao voltar ao Presente.

A exibição acionou o obturador, a câmera e a tela. Conferiu os fotogramas e as legendas de Orlando, Marta, Inês e Helena. Os quatro cantos da tela ficaram no quadro durante a sequência. A amostragem de 1.414 quadros mediu margem mínima de 7,4% em 16:9 e 6,6% em 16:10. Esc pausou a sequência e retomou do mesmo depoimento. O epílogo registrou a conclusão. **Jogar novamente** reiniciou a montagem e preservou a memória. Na segunda passagem, **Pular exibição** levou ao mesmo epílogo. **Encerrar campanha** voltou ao menu com **Campanha concluída** e **Memórias 10/10**.

O **Programa da sala principal** abriu no Presente. **Ensaios do Aurora** abriu no Passado e entrou na coleção.

## Capturas

O Direct3D 11 registrou o Presente em cor e o Passado monocromático. O contraste aparece em **Padrão** e em **Econômica** com os efeitos opcionais desligados. [Vestíbulo](UltimaSessao_Entrada.png) · [Auditório](UltimaSessao_Auditorio.png) · [Corredor lateral](UltimaSessao_Corredor.png) · [Preparação no Passado](UltimaSessao_Preparacao_Passado.png) · [Mesa de montagem](UltimaSessao_Montagem.png) · [Econômica no Presente](UltimaSessao_Economica_Presente.png) · [Econômica no Passado](UltimaSessao_Economica_Passado.png)

Captação da câmera da exibição durante os depoimentos. As legendas do HUD foram verificadas em Play Mode. [Orlando](UltimaSessao_Orlando.png) · [Marta](UltimaSessao_Marta.png) · [Inês](UltimaSessao_Ines.png) · [Helena](UltimaSessao_Helena.png)

## Build Windows

A build Windows x64 empacotou as **11 cenas** com **zero erros** e gerou 126.426.842 bytes. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. Os registros foram `SESSAO_WINDOWS_OK` e `SESSAO_PLAYER_BOOT_OK`.

## Roteiro manual

1. Entre em **A Última Sessão** pelo resultado do Arquivo Fechado. Contorne o projetor, passe pelo pórtico e percorra os corredores do auditório.
2. No **Passado**, recolha o rolo A à direita e alinhe a projeção à esquerda. Consulte a anotação com **J**.
3. No **Presente**, tente operar **Exibir** antes de montar os dois rolos. Encaixe **A** à esquerda e **B** à direita. Acione **Exibir**. Pause e retome ao menos uma vez e confira o enquadramento, as legendas e a escuta.
4. No epílogo, confira o foco, a navegação e os dois botões. Verifique **Memórias 10/10** após voltar ao menu e depois de reabrir o executável. Confira o reinício da preparação com **Jogar novamente**.

O percurso completo no executável com teclado e mouse, a legibilidade dos subtítulos nas resoluções-alvo e a escuta em jogo seguem para conferência manual.
