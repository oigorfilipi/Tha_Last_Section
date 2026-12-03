# Saguão ampliado e planejamento da Bomboniere

A v1.92 amplia a sétima fase em `Assets/TheLastSection/Scenes/Saguao.unity`. A planta passa de 13,20 × 14,20 m para **18,40 × 20,00 m**, cerca de 96% a mais de área de piso. O salão tem **6,00 m de pé-direito central**, com forros rebaixados nas galerias laterais. [Planta da fase e da expansão proposta](Planta_Saguao_Bomboniere.png)

Para jogar a v1.108, use o [roteiro atualizado de pistas e dicas do Saguão](VALIDACAO_8_DICAS_SAGUAO.md). A revisão acrescenta o programa como terceira fonte.

## Percurso do Saguão

| Setor | Composição e função |
|---|---|
| Entrada e recepção | Pórtico e passadeira levam ao projetor. O balcão fica à esquerda e o totem de programação fica à direita. |
| Galeria oeste | Sofá, banco, molduras iluminadas e banner formam a área de espera. Marta pode ser abordada na frente do sofá no Passado. |
| Galeria leste | Poltronas, sofá e materiais promocionais acompanham o acesso ao relatório no Presente. A fachada da Bomboniere fica depois da galeria. |
| Fundo | A mesa de comparação fica no eixo do salão. O relógio e a sinalização marcam a Administração e as portas das salas. |

A comparação do relatório com o depoimento registra a memória e libera a Administração pelo botão **Próxima fase**. O fotograma da Sala 2 continua acessível por **J**.

## Modelos e imagens substituíveis

O [arquivo-fonte Blender](../Arte/Saguao/Saguao_Aurora.blend) reúne nove coleções. As exportações FBX e seus materiais ficam em `Assets/TheLastSection/Arte/Saguao`. Os prefabs ficam em `Assets/TheLastSection/Prefabs/Saguao`.

O Blender 5.2.2 LTS reabriu o arquivo-fonte e confirmou 80 malhas e quatro superfícies com UVs de arte. Os modelos foram conferidos visualmente em dois ângulos. [Vista frontal](Modelos_Saguao_Blender_Frente.png) · [Vista posterior](Modelos_Saguao_Blender_Reverso.png)

| Prefabs novos | Aplicação |
|---|---|
| `Sofa_Aurora`, `Banco_Aurora` e `Lixeira_Aurora` | Mobiliário com colisores ajustados ao volume. |
| `Moldura_Iluminada` e `Banner_Vertical` | Exposição de filmes nas paredes. |
| `Totem_Aurora` e `Display_Promocional` | Programação e exposição no piso, com colisor na base e no corpo. |
| `Relogio_Saguao` e `Arandela_Aurora` | Relógio de parede e luminárias decorativas. |

Na Unity, expanda **Arquitetura do saguão → Divulgação e programação** e selecione o filho **Superfície da arte** do item. Clique no material em **Mesh Renderer**. Arraste a textura para **Base Map** e clareie a cor ao lado para branco se quiser reproduzir a imagem sem tintura. Cada uma das sete superfícies da fase tem material próprio, com UVs cobrindo a área do pôster. Use imagens verticais próximas de **2:3** nas molduras, **1:2** nos banners, **3:5** no totem e **1:1** no display de chão. O material e a moldura podem ser editados diretamente pelo Inspector.

## Bomboniere proposta

A planta abaixo registra a proposta da v1.92. A [Bomboniere aberta no Saguão](VALIDACAO_7_BOMBONIERE.md) documenta a integração da v1.93, os equipamentos e a leitura opcional.

A fachada fechada ocupa a parede leste. A área proposta atrás dela mede **5,00 × 6,60 m** e soma **33 m²**. Na planta Unity, sua projeção é de **X 9,20 a 14,20 m** e **Z 0,90 a 7,50 m**.

1. A fila começa na extremidade sul da fachada, paralela à parede. A saída do atendimento fica no extremo norte, voltada para as salas. A proposta reserva uma faixa de cerca de 2 m pelo lado interno do Saguão para organizar a espera.
2. O balcão separa o público do preparo. À esquerda, a vitrine de doces e a caixa ficam perto da entrada da fila. A máquina de pipoca e a distribuição de bebidas ficam na parte central. Os refrigeradores e os armários de estoque ficam atrás, com acesso para reposição. Cardápio, embalagens e displays ficam visíveis do lado público.
3. A vitrine, a máquina de pipoca, o refrigerador, o dispensador e a caixa serão módulos Blender com pivôs próprios. As primeiras animações previstas são a porta da vitrine, a porta do refrigerador, a alavanca de bebidas e a gaveta da caixa. A duração, os keyframes e as condições de interação serão visíveis em clips e Animator Controllers na Unity.
4. A proposta é incorporar a Bomboniere ao Saguão como área opcional. No Passado, um recibo junto à caixa pode indicar que as vendas foram retomadas após a troca de filme. No Presente, o cardápio preservado pode contextualizar a sessão. Esse par de objetos oferece contexto para a memória de Marta. A avaliação de uma fase própria só entra em pauta se a exploração se sustentar com objetivo e recompensa distintos.

## Conferência do layout atual

O ponto de levantar do antigo banco junto às salas coincidia com um divisor. A interação de sentar passou para a poltrona existente na área de espera direita. O refrigerador foi afastado da parede e deslocado dentro da mesma área de preparo da Bomboniere para liberar a mira e a aproximação.

Em Play Mode, Lia sentou e levantou da poltrona nas duas épocas. O ensaio conferiu o fotograma vindo da Sala 2, o programa, o relatório, as conversas com Marta, Nora e Joana, o recibo e a ficha de cortesia. Os cinco equipamentos da Bomboniere foram acionados no Passado. A mesa exigiu as três fontes, recusou as duas hipóteses incorretas e a conclusão abriu a Administração. A inspeção do Editor encontrou zero componentes com scripts ausentes.

## Roteiro de Play Mode

Na Unity 6000.6.6f1, a consulta de colisores em passos de 5 cm passou em oito trechos. As verificações também confirmaram as dimensões da planta, os UVs e os sete materiais de imagem independentes.

Em Play Mode, o ensaio automatizado usou um perfil isolado que simulava a conclusão das seis fases anteriores. Conferiu o fotograma, a mira às fontes nas épocas correspondentes, o foco inicial da comparação, as duas respostas erradas, a volta à exploração, a solução, a gravação da memória e a abertura da Administração. Ao recarregar o Saguão, as fontes voltaram ao estado inicial e a memória continuou gravada.

As capturas Direct3D 11, a 1280 × 720, confirmaram o contraste temporal em PC e Mobile. Na cópia temporária, o indexador de busca do Editor registrou uma exceção durante a inicialização. O teste da fase terminou com `SAGUAO_PLAY_OK`. O percurso contínuo por teclado e mouse, a escuta e a build Windows seguem para teste. [Presente](Saguao_Ampliado_Presente.png) · [Passado](Saguao_Ampliado_Passado.png) · [Fachada leste](Fachada_Bomboniere.png)

1. Abra `Saguao.unity`, feche a introdução e consulte o fotograma com **J**. Caminhe pelo pórtico e contorne o projetor.
2. No Presente, encontre o relatório na direita. Troque o rolo e procure Marta na espera oeste do Passado. Anote se a altura e a luz das placas permitem localizar as duas fontes durante a caminhada.
3. Retorne ao Presente, abra a comparação com as duas fontes e teste **Voltar** e uma resposta errada. Escolha **Outro filme entrou no lugar dos depoimentos**. Use **Próxima fase** e confira a abertura da Administração.
4. Reabra o Saguão para conferir as fontes zeradas e a memória persistente. Teste o percurso manual, a ambiência e a leitura dos elementos com os dois perfis de qualidade.
