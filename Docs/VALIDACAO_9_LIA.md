# Lia · Modelo e rig

A v1.113 inicia a produção artística da personagem jogável. O modelo low-poly original tem cabelo curto assimétrico, jaqueta terracota com gola de malha, bolsos e emblema de latão, calça azul-ardósia e botas com cadarços. A roupa quente contrasta com a iluminação azul do Cine Aurora no Presente.

[Frente](Lia_Modelo.png) · [Costas](Lia_Costas.png) · [Rosto e roupa](Lia_Detalhe.png)

| Recurso | Edição |
|---|---|
| [Lia.blend](../Arte/Lia/Lia.blend) | Corpo completo, antebraços, empunhadura e materiais em coleções próprias. Selecione **Rig_Lia**. Use **Pose Mode**, **Weight Paint** ou **Dope Sheet → Action Editor** para inspecionar as articulações, os pesos e as chaves. |
| [Lia_Corpo.fbx](../Assets/TheLastSection/Arte/Lia/Lia_Corpo.fbx) | Corpo de **1,755 m**, quatro malhas com skin, **4.400 triângulos** na fonte e **51 ossos**. No Inspector, **Rig → Configure** abre o Avatar Humanoid. |
| [Modelos das mãos](../Assets/TheLastSection/Arte/Lia) | Uma malha com rig para cada antebraço e uma para a empunhadura. As três usam a paleta Cinema Toon compartilhada com o corpo. |
| [Jogador.prefab](../Assets/TheLastSection/Prefabs/Jogador.prefab) | **Lia · Corpo** fica na camada **CorpoLia**, excluída da câmera local. Os antebraços acompanham a câmera de primeira pessoa. A empunhadura direita fica em **Equipamento da lanterna → Modelo em mãos**. |

O enquadramento usa antebraços próprios, abaixo da mira, e a cabeça pertence ao corpo para visualização e animação. A cápsula de **1,78 m**, a altura do pivô de **1,64 m**, os controles e a posição do feixe usam os valores anteriores. A lanterna ocupa a mão direita enquanto equipada. Guardar devolve a mão livre.

## Prova de deformação

A Action **Lia_Prova_Deformacao** tem chaves nos quadros **1, 13 e 25** a **24 fps**. Em outro processo, o Blender reabriu a fonte, conferiu os pesos normalizados das quatro malhas e mediu **21,25 cm** de deslocamento em um vértice da manga entre o repouso e a dobra. A pose voltou ao estado inicial no último quadro.

A Unity reconheceu o Avatar Humanoid e importou o clipe de **1 s**. A amostragem no Editor mediu aproximadamente **34°** de rotação no cotovelo e **16°** no joelho, com deformação da malha. O clipe serve para inspecionar o rig. A v1.114 integra os clipes de locomoção. [Locomoção e transições](VALIDACAO_9_LOCOMOCAO_LIA.md). A v1.115 integra as reações das mãos e o manuseio da lanterna. [Gestos e ferramentas](VALIDACAO_9_GESTOS_LIA.md).

## Verificações em jogo

- As dez fases abriram em prévia com o mesmo prefab. A validação conferiu o Avatar, os materiais Cinema Toon, a cápsula, a câmera, os modelos sem colisores e as referências ao projetor de cada fase.
- Na Cabine, o ensaio de Play Mode verificou o cálculo do agachamento, a visão com inclinação de ±80° e o espaço livre na mira. A captura da câmera real mostrou as mãos em cor no Presente e monocromáticas no Passado. [Presente](Lia_Cabine_Presente.png) · [Passado](Lia_Cabine_Passado.png)
- No Corredor, a coleta mostrou a empunhadura, e os estados do inventário alternaram a mão livre e a ferramenta. Passaram o acionamento do feixe e a troca de época com a lanterna equipada. [Empunhadura em jogo](Lia_Corredor_Lanterna.png)
- Uma passagem automatizada sem dicas percorreu a campanha da Cabine ao epílogo com o prefab final e chegou a **Memórias 10/10**. O indexador de busca do Editor registrou uma exceção durante a inicialização. Os dois ensaios chegaram ao fim.

## Build Windows

A build Windows x64 incluiu **11 cenas**, registrou **zero erros** e gerou **127.509.868 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Abra **Jogador** no Editor para ver o corpo inteiro e expanda **Câmera** para selecionar cada antebraço. Use o Inspector do **Lia_Corpo.fbx** para conferir a prévia do clipe.
2. Na **Cabine**, inspecione o enquadramento em pé, agachado e ao olhar para cima e para baixo. Observe o contraste das mangas no Presente e no Passado.
3. No **Corredor de Serviço**, recolha a lanterna. Use **1** para alternar a empunhadura e **F** para alternar o feixe. Confira a mão em relação ao corpo da lanterna.

A leitura visual em movimento no executável segue para conferência com teclado e mouse.
