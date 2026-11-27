# Auditoria das animações

Etapa 2 da reestruturação. Base de gameplay 1.76.1, commit de auditoria anterior `726c7e4`. Foram conferidos os Animation Clips e os Animator Controllers em `Assets/TheLastSection/Animations` e seus vínculos nas 12 cenas e nos 29 prefabs do jogo.

## Clips e pontos de uso

As 14 curvas originais somam 54 keyframes. Os campos editáveis por eixo que repetem uma curva vetorial ficaram fora da contagem. Os 13 controllers têm pelo menos um Animator associado. Foram conferidas 15 definições diretas de Animator, 16 vínculos de curvas com o objeto ou componente animado e sete vínculos dos seis eventos com seus receptores. A grade explica a ocorrência extra, pois o mesmo clip está em duas cenas. Todos os clips têm amostragem de 60 fps. Na auditoria da versão-base, o único loop marcado era GestoMarta.

| Clip | Controller | Curvas gravadas | Evento | Uso |
|---|---|---|---|---|
| `AbrirArquivo` | `Arquivo` | posição em `Folha` · 3 chaves · 0,60 s | `RevealContents` a 0,58 s | Compartimento do rolo B em Arquivo Fechado. O evento mostra o rolo quando a tampa libera o acesso. |
| `AbrirCompartimento` | `Compartimento` | posição em `Folha` · 3 chaves · 0,60 s | `RevealFragment` a 0,58 s | Compartimento de Helena na Cabine. O evento ativa o fragmento. |
| `AbrirGaveta` | `GavetaBilheteria` | posição em `Folha` · 3 chaves · 0,55 s | — | Gavetas da Bilheteria e da Administração. Desde a v1.85, as duas esperam o Animator chegar ao fim antes de liberar a leitura. |
| `AbrirGrade` | `Grade` | posição em `Folha` · 3 chaves · 0,85 s | `PlayAnimationSound` a 0,02 s | Saída lateral do Corredor de Serviço. |
| `AbrirGradeCabine` | `GradeCabine` | posição em `Folha` · 6 chaves · 1,10 s | `PlayAnimationSound` no quadro 6 | Variante da Cabine, aplicada pelo Animator Override Controller. |
| `AbrirObturador` | `Obturador` | posição em `Folha` · 3 chaves · 0,85 s | — | Projetor de fotogramas da Sala 2 e de A Última Sessão. |
| `AbrirPainelManutencao` | `PainelManutencao` | posição em `Folha` · 3 chaves · 0,60 s | `RevealContents` a 0,58 s | Compartimento do registro da Manutenção. O evento libera o conteúdo. |
| `AbrirPortaTecnica` | `PortaTecnica` | posição em `Folha` · 6 chaves · 0,90 s | `PlayAnimationSound` no quadro 4 | Porta técnica da Cabine. As tangentes dão partida suave e frenagem. |
| `EntradaCineAurora` | `AberturaCabine` | opacidade em raiz · 5 chaves · 1,05 s | — | Opacidade do cartão de entrada da Cabine. |
| `ExibirEpoca` | `TransicaoEpoca` | escala em `Cartao` · 5 chaves · 1,45 s | — | Escala do cartão de época nas dez fases. A opacidade ainda é aplicada por EraTransition. |
| `GestoMarta` | `Marta` | posição em `Punho/Mao` · 3 chaves · 2,60 s | — | Loop da versão-base. A v1.116 substituiu o clipe pelo gesto do ingresso. |
| `GirarRolosProjetor` | `RolosProjetor` | rotação em `Rolo esquerdo/Eixo` e `Rolo direito/Eixo` · 10 chaves · 1,50 s | — | Rotação dos dois rolos em cada troca temporal. O prefab do projetor é usado nas dez fases. |
| `RevelarFotogramaSala2` | `ProjecaoSala2` | opacidade em raiz · 5 chaves · 0,90 s | `CompleteReveal` a 0,88 s | Opacidade da tela. O evento libera o registro revelado. |
| `RevelarProjecaoFinal` | `ProjecaoFinal` | opacidade em raiz · 5 chaves · 1,20 s | — | Opacidade do fotograma em A Última Sessão. A ordem das imagens e as legendas vêm de FinaleScreening. |

## Comportamentos e prioridades

| Prioridade | O que foi encontrado | Critério para a próxima implementação |
|---|---|---|
| Alta · Bilheteria | TicketOfficeRun ativa o registro e aceita sua interação enquanto o Animator ainda está no início do clip de 0,55 s. Um teste isolado com o código C# do projeto acionou a gaveta e registrou a vitória em progresso normalizado 0. | No Editor, reproduzir a mira durante a abertura e conferir a colisão. A v1.85 bloqueia a leitura até o fim da abertura. Os casos isolados passaram. Testar a mira e a folga na Unity. [Correção](VALIDACAO_2C3_BILHETERIA.md#sincronização-da-gaveta-na-v185) |
| Alta · portas, grades e tampas | A folha animada, a passagem física, o som e o estado de gameplay têm tempos próprios. Os eventos do Arquivo, Manutenção e compartimento de Helena disparam perto do último frame do clip. | Ajustar o ponto de liberação de acordo com a folga física. Testar aproximação durante a abertura, pausa, reinício, troca de época e coleta após reabrir a passagem. |
| Alta · Lia e ferramentas | A v1.115 acrescenta 11 clipes de gesto sobre os clipes de locomoção. As camadas de interação e lanterna controlam as âncoras visuais. [Gestos de Lia](VALIDACAO_9_GESTOS_LIA.md). | Conferir manualmente o alcance das mãos e o encaixe da lanterna. |
| Média · Marta | A v1.116 usa `Marta_Aguardar` em loop e `GestoMarta` na conversa. Os clipes a 30 fps animam tronco, cabeça e braços. | Conferir o enquadramento durante a conversa no executável. [Modelo e clipes de Marta](VALIDACAO_9_MARTA.md) |
| Média · cartão de época | ExibirEpoca anima escala no clip. EraTransition avalia a opacidade por uma AnimationCurve serializada. | Migrar a opacidade para uma curva do clip durante a revisão da interface, com um único controle de fade. Conferir duração, pausa, troca em sequência e ocultação durante leitura. |
| Média · projeção final | Os keyframes abrem o obturador e revelam a tela. FinaleScreening troca câmeras, avança os depoimentos por tempo e atualiza imagem e legenda. | Na etapa narrativa, avaliar Timeline para câmera e apresentação. Manter conclusão e progresso com um disparo e testar pausa e interrupção. |

O giro da câmera, a altura do agachamento e o encaixe físico das caixas variam com entrada ou colisão. Continuam sob o controlador e a física. Clips podem acompanhar essas respostas pela malha, pelo rig ou por elementos visuais. O crossfade de EraAmbience reage à época e à pausa e pode ser preservado até o refinamento de áudio.

## Conferência no Unity Editor

1. Abra CinemaPrototipo. Na Hierarchy, selecione **Porta técnica** ou **Grade do corredor técnico**. Abra **Window → Animation → Animation** e confira a trilha de posição da folha, as seis chaves e o evento de áudio. [Porta e grade da Cabine](VALIDACAO_9_PORTA_GRADE_CABINE.md)
2. Selecione o **Projetor** e confira as duas curvas de rotação no clip de 1,50 s. Em **Saguão**, selecione **Espectadora Marta** e compare os clipes **Marta_Aguardar** e **GestoMarta** na janela **Animation**. Confira os vínculos no rig e a pose final.
3. Abra **Bilheteria** em um perfil de teste. Leia as duas pistas e, logo após iniciar a abertura correta, mire e tente ler o registro. Compare o primeiro frame em que a interação ocorre com a posição da gaveta. Repita após abrir totalmente.
4. Em **A Última Sessão**, pause durante a abertura e durante um depoimento. Retome e confira posição da tela, legenda e conclusão.

A inspeção do YAML e os ensaios isolados cobrem os vínculos e a lógica dos scripts. O ensaio específico da Bilheteria reproduziu a liberação antecipada e as 44 verificações existentes de pistas, avisos, leitura, reinício, gravação e avanço passaram com substitutos das APIs da Unity. O teste de animação, colisão, áudio e câmera em Play Mode continua pendente.

Veja os procedimentos para Hierarchy e prefabs no [mapa da estrutura](ESTRUTURA_DO_PROJETO.md).
