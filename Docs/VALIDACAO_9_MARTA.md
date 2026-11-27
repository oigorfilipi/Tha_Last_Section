# Marta · Modelo, rig e depoimento

A v1.116 remodela Marta no Saguão. O casaco claro, o cachecol escuro e o ingresso dobrado retomam a sua aparência no material projetado no fim da campanha. No Passado, a personagem usa uma paleta monocromática. [Modelo no Blender](Marta_Modelo.png) · [Depoimento em Play Mode](Marta_Depoimento.png)

| Recurso | Edição |
|---|---|
| [Marta.blend](../Arte/Marta/Marta.blend) | Fonte em metros, com cinco malhas, UVs e rig de 29 ossos. A coleção **01 · Marta** reúne a personagem. Selecione **Rig_Marta** e use o **Action Editor** para alternar entre **Marta_Aguardar** e **Marta_MostrarIngresso**. |
| [Marta.fbx](../Assets/TheLastSection/Arte/Marta/Marta.fbx) | Modelo de 1,757 m com 4.691 triângulos. A instância usa materiais **Cinema Toon** no Passado. |
| [Espectadora Marta.prefab](../Assets/TheLastSection/Prefabs/Espectadora%20Marta.prefab) | Prefab com Animator e a instância do modelo. Em **Saguao → Passado → Testemunha da Sala 2**, o colisor e o ponto de interação pertencem à estação da cena. |
| [Marta.controller](../Assets/TheLastSection/Animations/Marta.controller) | **Aguardar** roda em loop com o clipe de 3,20 s. **Mostrar ingresso** tem duração de 2,20 s e uma transição de volta ao repouso. |
| [GestoMarta](../Assets/TheLastSection/Animations/GestoMarta.anim) · [Marta_Aguardar](../Assets/TheLastSection/Animations/Marta_Aguardar.anim) | Clipes nativos de 30 fps, com 44 curvas de rotação cada para tronco, cabeça, braços e mãos. |

Ao aceitar a conversa, **LobbyRun** conta a fonte e abre o depoimento no mesmo momento em que dispara o gesto. O texto permanece no cartão inferior até **Enter** ou **Fechar**. O movimento usa o tempo do jogo. **Esc** congela a pose e devolve o foco ao cartão na retomada. Depois de fechar o cartão, trocar para o Presente oculta Marta. Voltar ao Passado inicia o repouso.

O Blender 5.2.2 LTS reabriu a fonte e conferiu os UVs, os pesos normalizados e os intervalos das Actions, de 1 a 97 no repouso e de 1 a 67 no gesto.

## Verificações no Unity Editor

- O ensaio conferiu as cinco malhas com UVs, os materiais, os caminhos das curvas, o colisor de 0,74 × 1,78 × 0,64 m e as poses no início e no fim dos dois clipes.
- No Saguão, o raio de interação acertou Marta. O comando do jogo abriu o depoimento e o ingresso percorreu **0,418 m**. A captura em 720p e em 1080p mostrou o ingresso e o rosto acima do cartão, com o texto completo.
- Passaram pausa, retomada, fechamento por **Enter** e clique, releitura sem duplicar a fonte, troca de época durante o gesto após fechar o cartão e reinício no Presente. **J** voltou a abrir o fotograma em seu painel de leitura.
- Dois percursos automatizados, com e sem dicas, chegaram ao epílogo com **Memórias 10/10**. As três fontes e o avanço do Saguão para a Administração passaram nas duas rotas.

## Build Windows

A build Windows x64 empacotou **11 cenas**, com **zero erros** e **128.459.378 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Abra **Saguao** na Unity ou acesse o Saguão no jogo. Feche a introdução, troque o projetor para o **Passado** e siga para a área de espera oeste.
2. Mire em Marta e pressione **E**. Observe o ingresso enquanto lê. Use **Esc** durante o gesto e retome. Feche com **Enter** ou **Fechar**. Converse de novo e confira o contador.
3. Use **J** para consultar o fotograma. Confira a saída para a Administração após comparar as três fontes. A leitura, o enquadramento em movimento e a comparação com a ambiência aguardam a conferência com teclado e mouse no executável.
