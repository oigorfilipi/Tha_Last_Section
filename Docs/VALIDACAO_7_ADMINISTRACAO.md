# Administração ampliada do Cine Aurora

A v1.99 amplia a oitava fase em `Assets/TheLastSection/Scenes/Administracao.unity`. A planta passou de **11,40 × 13,40 m** para **16,20 × 19,00 m**, de aproximadamente **153 m² a 308 m²**, com **4,65 m** de pé-direito.

Para jogar a v1.109, use o [roteiro atualizado de pistas e dicas da Administração](VALIDACAO_8_DICAS_ADMINISTRACAO.md). A revisão acrescenta a conclusão à cronologia.

## Percurso e investigação

| Área | Função |
|---|---|
| Recepção | O balcão, o livro de visitantes e a campainha ficam à esquerda. Duas poltronas marcam a espera a leste do projetor. |
| Salão de consulta | No Presente, o pupitre a oeste guarda o **controle da rede**. O pupitre a leste apresenta o **relatório de encerramento**. |
| Escritório | No Passado, a **ordem de recolhimento** fica na mesa à direita, junto da rebobinadeira e do abajur. |
| Cronologia e arquivo interno | O quadro fica antes do pórtico. Depois dos três acertos, a gaveta à direita revela a cópia do protocolo e a faixa de leitura. |

A solução usa os horários **21h40 → 22h17–22h19 → 22h26**, da ordem de recolhimento ao relatório. A cópia do protocolo registra a investigação e libera o **Arquivo Fechado**.

## Recursos editáveis

A [fonte Blender](../Arte/Administracao/Administracao_Aurora.blend) contém **balcão de recepção**, **mesa administrativa**, **pupitre de consultas**, **estante de dossiês**, **gabinete de protocolos** e **painel de cronologia**. O Blender 5.2.2 reabriu a fonte e conferiu as UVs das **182 malhas**. São seis FBX sob `Assets/TheLastSection/Arte/Administracao` e seis prefabs sob `Assets/TheLastSection/Prefabs/Administracao`. [Modelos no Blender](Modelos_Administracao_Blender.png)

Na Hierarchy, **Arquitetura da administração** reúne recepção, consulta, escritório e arquivo de protocolos. As fontes e os mecanismos pertencem aos grupos de época. Na v1.119, **AbrirGavetaAdministracao** desloca os quatro colisores e a pilha por **46 cm em 0,80 s**. O fim do curso habilita a leitura e a faixa fixa no piso. [Gaveta do protocolo](VALIDACAO_9_GAVETA_ADMINISTRACAO.md) O conteúdo das três pistas continua no asset **CasoAdministracao**.

## Verificações executadas

- Na Unity 6000.6.6f1, a cápsula do jogador percorreu sete trechos em cada época, com amostras de 5 cm. A consulta geométrica confirmou os **46 cm** e a aproximação ao armário com a gaveta aberta.
- Em Play Mode, o ensaio leu as três fontes, conferiu que reler um documento mantém a contagem e reabriu o diário com **J**. O quadro recusou a ordem incorreta. O teclado virtual do Unity percorreu as opções com as setas e confirmou com **Enter**. A pausa manteve a seleção ao retomar.
- A pausa durante a abertura manteve a folha na mesma posição e o protocolo oculto. A cópia ficou disponível ao fim do movimento e voltou visível depois da troca de época. A mira alcançou a folha por cima da frente da gaveta. Ler o registro gravou a memória e **Próxima fase** abriu **Arquivo Fechado**. Uma nova visita reiniciou a gaveta e a investigação com a memória gravada.
- As capturas em Direct3D 11 mostram o Presente em cor e o escritório do Passado monocromático. O contraste também apareceu em **Econômica** com os efeitos opcionais desligados. [Recepção](Administracao_Recepcao.png) · [Galeria](Administracao_Galeria.png) · [Consulta](Administracao_Consulta.png) · [Escritório no Passado](Administracao_Escritorio_Passado.png) · [Cronologia](Administracao_Cronologia.png) · [Arquivo](Administracao_Arquivo.png) · [Protocolo revelado](Administracao_Protocolo.png) · [Econômica no Presente](Administracao_Economica_Presente.png) · [Econômica no Passado](Administracao_Economica_Passado.png)

A build Windows x64 empacotou as 11 cenas com zero erros. O executável carregou a primeira cena em Direct3D 11 no perfil isolado. Os registros foram `ADMIN_WINDOWS_OK` e `ADMIN_PLAYER_BOOT_OK`.

O indexador de busca do Unity Editor registrou uma exceção na cópia de teste. O ensaio terminou com sucesso.

## Conferência do layout atual

Em 03/12/2026, a Unity abriu a cena atual da Administração com 2.130 objetos, sem scripts ou instâncias de prefab desvinculados. Uma cópia anterior da cena tinha o grupo **Interface** inativo. A versão mais recente salva durante a revisão já abre com a interface ativa.

O ensaio em Play Mode percorreu a recepção e as áreas de consulta e arquivo usando o colisor do jogador e a mira de interação do jogo. Foram lidos o controle da rede e o relatório no Presente e a ordem de recolhimento no Passado. O quadro exigiu os três documentos, preservou as fontes após uma ordem errada e recusou as duas conclusões incorretas. O ensaio fechou a introdução com Enter e abriu o diário com J por meio do teclado virtual. As dicas abriram durante a investigação. As vistas da cronologia confirmaram a placa legível e a mira no percurso de chegada. Os renderizadores antigos do quadro já estavam desativados, e o prefab atual fornece a moldura visível.

A gaveta principal percorreu 46 cm. A cópia do protocolo e a faixa de leitura só apareceram no batente. Depois de ir ao Passado e voltar, a gaveta continuou aberta. A leitura gravou a memória e **Próxima fase** abriu **Arquivo Fechado**. A gaveta de apoio abriu e fechou no Presente, e Samuel ficou visível e parado no Passado. Ao conversar, ele virou para Lia sem sair do lugar. Foram inspecionadas capturas das duas épocas.

## Roteiro manual

1. Abra **Administracao**, feche a introdução e leia as estações do controle da rede e do relatório no Presente. Confira o percurso da entrada pelos dois lados do projetor.
2. Troque para o Passado e leia a ordem na mesa do escritório. Abra o diário com **J**.
3. Volte ao Presente. No quadro, teste uma ordem incorreta e depois escolha a ordem de recolhimento, o controle da rede e o relatório. Teste as setas, **Enter**, a pausa e os cliques.
4. Espere a gaveta abrir. Aproxime-se pela faixa à direita e mire para baixo na cópia. Leia com **E** e confirme o avanço ao **Arquivo Fechado**.

O percurso completo com teclado e mouse e a escuta em jogo seguem para conferência manual.
