# Projetor temporal · Rolos e troca de época

A v1.120 revisa os rolos do prefab **Projetor**, compartilhado pelas dez fases. A troca aceita muda a época na interação e reproduz o efeito na carcaça. O Animator conclui a volta atual antes de consumir outro acionamento. Várias trocas durante a mesma volta reservam uma volta adicional.

| Recurso | Edição |
|---|---|
| [Projetor.prefab](../Assets/TheLastSection/Prefabs/Projetor.prefab) | Cada **Eixo** fica no centro do disco. Uma marca de referência em alto contraste gira com o disco. Os BoxColliders pertencem às bases dos rolos. |
| [GirarRolosProjetor.anim](../Assets/TheLastSection/Animations/GirarRolosProjetor.anim) | Uma volta de **0,95 s** a **60 fps**, com sete chaves de rotação local Y para cada rolo. As tangentes permitem acelerar e frear sem parar nas chaves intermediárias. |
| [RolosProjetor.controller](../Assets/TheLastSection/Animations/RolosProjetor.controller) | **Parado → Girar** consome o trigger **GirarRolos**. **Girar → Parado** ocorre ao fim da volta, com as marcas na posição inicial. |
| [Troca de Rolo.wav](../Assets/TheLastSection/Audio/Troca%20de%20Rolo.wav) | Efeito existente no grupo **Efeitos**. A fonte está na carcaça, com atenuação linear entre **1,35 m** e **9 m**. |

Os rolos giram em sentidos opostos. O esquerdo usa os quadros **0, 6, 13, 28, 43, 52, 57**. O direito usa **0, 5, 11, 25, 39, 50, 57**.

[Prévia da volta no Editor](Projetor_Rolos.gif)

## Verificações na Unity

- A inspeção das dez cenas confirmou o prefab compartilhado, as chaves, os pivôs, o colisor fixo de cada rolo e os vínculos de áudio.
- Em Play Mode, uma caixa na outra época bloqueou a troca. Com os rolos parados, a recusa deixou som e animação inativos. Durante um giro, a recusa conservou a volta em andamento e o progresso do efeito. A pausa congelou a pose e suspendeu o áudio.
- Quatro trocas rápidas aceitas mudaram a época a cada comando e somaram **+720° e −720°**. O maior passo medido foi de **12,04°** a 60 fps, com os eixos sempre girando nos sentidos previstos. Reiniciar deixou os rolos parados.
- Os percursos com e sem dicas chegaram ao epílogo com **Memórias 10/10**. O indexador de pesquisa do Editor registrou uma exceção na inicialização de Play Mode. Os ensaios terminaram.

## Build Windows

A build Windows x64 empacotou **11 cenas**, com **zero erros** e **128.489.574 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Na Cabine, feche a introdução, aproxime-se do projetor e pressione **E**. Confira a resposta da época e o giro em sentidos opostos.
2. Faça trocas seguidas enquanto os rolos se movem. Pause com **Esc** no meio de uma volta e retome. Afaste-se do projetor para ouvir a atenuação.
3. Reinicie a fase e observe as marcas no repouso. A leitura do giro, a escuta espacial e a sensação de ritmo com teclado e mouse no executável seguem para conferência manual.
