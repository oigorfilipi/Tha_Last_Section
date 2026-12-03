# Arquivo Fechado ampliado do Cine Aurora

A v1.100 amplia a nona fase da campanha em `Assets/TheLastSection/Scenes/ArquivoFechado.unity`. A planta passou de **11,80 × 13,70 m** para **17,20 × 20,40 m**, de cerca de **162 m² a 351 m²**, com **4,56 m** de pé-direito. O menor corredor entre estantes mede **3,07 m**.

A v1.110 revisa a ficha, as placas e a sequência do leitor. Para jogar a revisão atual, use o [roteiro de pistas e dicas do Arquivo Fechado](VALIDACAO_8_DICAS_ARQUIVO.md).

A v1.122 revisa a animação e a folga física do compartimento. [Tampa do rolo B](VALIDACAO_9_TAMPA_ROLO_B.md)

## Percurso

| Área | Referência no jogo |
|---|---|
| Chegada e índice | O projetor fica na passadeira central, com passagem dos dois lados. Os fichários ficam a oeste e o carro de triagem a leste. |
| Catálogo | A mesa de consulta fica à esquerda da chegada. A faixa destaca a ficha de Helena no Passado. |
| Acervos | Quatro estantes metálicas de matrizes a oeste e quatro de madeira com caixas de cópias a leste. Cada fileira tem identificação e uma faixa de piso que leva à galeria pelo lado externo. |
| Galeria de conferência | A travessa sinalizada enquadra a estação. No Passado, os três porta-rolos funcionam da esquerda para a direita. No Presente, o leitor fica à esquerda e o compartimento do rolo B à direita. |

## Recursos editáveis

A [fonte Blender](../Arte/Arquivo/Arquivo_Fechado_Aurora.blend) reúne estante de matrizes, estante de cópias, mesa do catálogo, fichário, carro de catalogação e moldura da estação. O Blender 5.2.2 reabriu a fonte e conferiu as UVs das **263 malhas**. Os seis FBX estão em `Assets/TheLastSection/Arte/Arquivo` e os seis prefabs em `Assets/TheLastSection/Prefabs/Arquivo`. [Modelos no Blender](Modelos_Arquivo_Blender.png)

Na Hierarchy, **Estrutura do arquivo** reúne chegada, acervos e galeria. **Versões do arquivo** contém os mecanismos de cada época. A moldura envolve as estações existentes. A tampa sobe **89 cm** e chega ao batente no quadro **50**. No quadro **53**, o evento `RevealContents` ativa o rolo B, sua placa e a faixa de coleta. **CasoArquivo** guarda a pista e a solução.

## Circulação e puzzle

- Na Unity 6000.6.6f1, a consulta aos colisores percorreu oito trechos em cada época com amostras de 5 cm. A cápsula alcançou a faixa de coleta depois da abertura.
- Em Play Mode, a cápsula percorreu o caminho da chegada ao leitor e o teste usou o raycast do jogador para confirmar alcance e obstruções. O leitor exigiu a ficha, recusou a ordem inicial e aceitou **Triângulo → Círculo → Barra**. Selecionar o mesmo porta-rolos cancelou a escolha. A seleção voltou ativa após atravessar as épocas e as duas versões do armário atualizaram seus símbolos.
- **Enter** fechou a introdução e **J** reabriu a ficha pelo teclado virtual do Unity. **Esc** pausou a abertura. A ordem ficou travada, e a animação retomou após retornar ao Presente. A mira alcançou o rolo com a tampa aberta. **Próxima fase** abriu **A Última Sessão** pelo teclado e a cena recebeu o rolo B. Ao revisitar o Arquivo Fechado, a tampa e a investigação reiniciaram com a memória gravada.

## Conferência do layout atual

Em 03/12/2026, a Unity abriu a cena atual com 1.806 objetos, sem scripts ou instâncias de prefab desvinculados. O ensaio em Play Mode percorreu os acessos aos acervos de matrizes e de cópias com a cápsula do jogador. Foram conferidos a ficha de Helena no Passado, o diário com J, as dicas com H e a sequência 2 → 3 → 1 impressa na placa do leitor no Presente.

O leitor exigiu a ficha e recusou a disposição inicial. Os três seletores atualizaram os símbolos nas duas épocas, e a mesma posição cancelou a seleção. A ordem correta iniciou o curso de 89 cm. Esc congelou o movimento, e a tampa retomou após voltar ao Presente. As capturas compararam o compartimento do mesmo ponto. A tampa e o puxador bloqueavam a linha de mira quando fechados. O rolo apareceu no fim da abertura e pôde ser coletado da mesma posição. **Próxima fase** abriu **A Última Sessão** com o rolo B disponível.

No Presente, o ensaio recolheu a **Lata do prólogo** e abriu a **Folha de conservação**. No Passado, abriu a **Carta ao acervo** e confirmou que o documento entrou na coleção.

## Renderização

O ensaio em Direct3D 11 registrou o Presente em cor e o Passado monocromático em qualidade Padrão e Econômica. Em Econômica, os efeitos opcionais ficaram desligados. [Entrada](Arquivo_Entrada.png) · [Matrizes](Arquivo_Matrizes.png) · [Cópias](Arquivo_Copias.png) · [Catálogo no Passado](Arquivo_Catalogo_Passado.png) · [Conferência](Arquivo_Conferencia.png) · [Rolo B revelado](Arquivo_Rolo_B.png) · [Econômica no Presente](Arquivo_Economica_Presente.png) · [Econômica no Passado](Arquivo_Economica_Passado.png)

O indexador de busca da Unity registrou uma exceção na cópia isolada durante o Play Mode. O ensaio concluiu a progressão e registrou `ARQUIVO_PLAY_OK`.

## Build Windows

A build Windows x64 empacotou as **11 cenas** com **zero erros** e gerou 125.518.448 bytes. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. Os registros foram `ARQUIVO_WINDOWS_OK` e `ARQUIVO_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **ArquivoFechado**, feche a introdução e contorne o projetor pelos dois lados. Confira as placas e percorra os corredores dos dois acervos.
2. Troque para o **Passado**, leia a ficha na mesa a oeste com **E** e reabra com **J**. Na estação, selecione duas posições para trocá-las. Selecione duas vezes a mesma para cancelar.
3. No **Presente**, teste uma ordem incorreta no leitor à esquerda. Volte ao **Passado** e coloque **Triângulo, Círculo, Barra** da esquerda para a direita. Acione o leitor no **Presente**. Pause durante a abertura e retome.
4. Aproxime-se pela faixa da direita. Recolha o rolo B, escolha **Próxima fase** e confira a disponibilidade do rolo em **A Última Sessão**.

O percurso completo com teclado e mouse e a escuta em jogo seguem para conferência manual.
