# Lia · Locomoção e transições

A v1.114 liga a locomoção de Lia ao deslocamento real da cápsula. O corpo usa passadas completas, flexão dos joelhos no agachamento, uma pose aérea e amortecimento na aterrissagem. Os antebraços de primeira pessoa usam oscilações menores. A empunhadura move a lanterna visível junto à mão.

## Editar os clipes

| Arquivo | Conteúdo |
|---|---|
| [Clipes e Animator Controllers](../Assets/TheLastSection/Animations/Lia) | **Lia_Corpo** e **Lia_Maos**, cada um com **Repouso**, **Caminhada**, **Corrida**, **Agachada**, **PassosAgachados**, **Salto** e **Aterrissagem**. Abra os clipes nativos na janela **Animation** para editar as chaves. |
| [Jogador.prefab](../Assets/TheLastSection/Prefabs/Jogador.prefab) | O Animator do corpo fica em **Lia · Corpo**. O Animator de primeira pessoa fica em **Câmera** e vincula as duas mãos e **Modelo em mãos**. |
| [Rig original](../Arte/Lia/Lia.blend) | Corpo com pesos, rig e materiais. O [FBX do corpo](../Assets/TheLastSection/Arte/Lia/Lia_Corpo.fbx) mantém o Avatar Humanoid e a prova de deformação. |

Os controladores usam dois Blend Trees de velocidade. Em pé, as referências de mistura são repouso a **0 m/s**, caminhada a **4 m/s** e corrida a **6,8 m/s**. Agachada, o clipe de passos entra até **2 m/s**. O parâmetro de agachamento acompanha a altura da cápsula. Os estados aéreos acompanham a perda e o retorno do contato com o chão. As transições têm duração em segundos e a pausa suspende os dois Animators.

Os clipes de jogo usam curvas diretas no rig para editar a posição do quadril, o apoio dos pés e o ângulo dos membros. A cápsula conduz o deslocamento. Os clipes das mãos escrevem apenas nas âncoras visuais. A mira e o feixe podem ser conferidos no prefab, junto à câmera.

## Verificação na Unity

- As dez fases carregaram os mesmos controladores e os 14 clipes. A inspeção conferiu os quatro Blend Trees, as 18 transições, o enquadramento e os vínculos do prefab.
- Em Play Mode na Cabine, a marcha atingiu **3,97 m/s**, a corrida **6,78 m/s** e o bloqueio por parede fez a velocidade voltar ao repouso. A mão se deslocou **4,9 cm** no ensaio de corrida sem arrastar a câmera.
- O corpo acompanhou deslocamentos laterais e para trás. A câmera conservou a direção da mira enquanto o corpo virou.
- O agachamento baixou a cápsula para **1,06 m** e manteve a mira livre com inclinação de **±80°**. Passaram a pose aérea, a aterrissagem e a volta ao repouso. **Esc** congelou a pose e o tempo do Animator e permitiu retomar.
- No intervalo de apoio amostrado, o deslocamento do pé ficou a até **1,9 cm** da distância prevista pela velocidade da marcha. A conferência cobriu caminhada, corrida e passos agachados. [Demonstração das três passadas, da esquerda para a direita](Lia_Locomocao.gif)
- No Corredor de Serviço, a empunhadura se moveu **2 cm** durante a caminhada. A origem e a direção do feixe foram preservadas. Guardar a lanterna devolveu a mão livre animada. [Lanterna durante a marcha](Lia_Locomocao_Lanterna.png)
- A campanha da Cabine ao epílogo voltou a passar no perfil isolado e chegou a **Memórias 10/10**. O indexador de busca registrou uma exceção nas inicializações do Editor. Os ensaios chegaram ao fim.

Os ensaios de marcha, postura e salto moveram a cápsula com comandos de teste no Editor. O percurso com teclado e mouse no executável permanece na conferência manual.

## Build Windows

A build Windows x64 incluiu **11 cenas**, registrou **zero erros** e gerou **127.725.106 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Abra **CinemaPrototipo**. Alterne repouso, **W**, **Shift + W** e **C + W**. Encoste numa parede e mantenha **W** para conferir a redução da oscilação.
2. Pressione **Espaço** e observe a mudança de pose na subida e no contato com o chão. Use **Esc** durante um movimento e retome.
3. No **Corredor de Serviço**, equipe a lanterna, caminhe e corra com o feixe sobre uma marca. Use **1** para guardar e confira a volta da mão direita livre.
4. Para ver o corpo fora da primeira pessoa, abra os clipes **Corpo_** na janela **Animation** com o modelo selecionado. Confira a passada, o apoio dos pés e a postura agachada.

A v1.115 acrescenta os gestos de interação, coleta, empurrão e equipamento. [Clipes e conferência](VALIDACAO_9_GESTOS_LIA.md).
