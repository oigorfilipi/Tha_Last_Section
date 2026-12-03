# The Last Section

**Documento técnico e caderno de apresentação**
Projeto de Jogos Digitais II · UNITRI · Entrega V2
Versão do projeto v1.147 · 03/12/2026
Equipe InFyx

## Como estudar o projeto

Abra o jogo no Unity **6000.6.6f1** e use a Cabine para percorrer o ciclo completo. Para cada sistema, siga três pontos: **onde começa**, **qual condição o código verifica** e **o que muda depois**. No Inspector, selecione o componente e use o nome do script como ponto de entrada. O índice desta documentação dá o caminho de cada arquivo C#. O inventário também lista a hierarquia de todas as cenas e a raiz de todos os prefabs.

O jogo usa **Unity C#**, **Universal Render Pipeline 17.6.0**, **Input System 1.20.0**, **Timeline 6.6.0**, **uGUI 2.6.0** e **TextMeshPro**. A configuração de apresentação é Windows Standalone x64. Os números dos pacotes vêm dos arquivos de configuração. O código da campanha está no namespace `TheLastSection` e compila na Assembly-CSharp. Ferramentas de `Assets/Editor` usam a assembly de Editor.

- [Inventário de arquivos e GUIDs](Inventarios/Arquivos.tsv)
- [Hierarquia de cenas, objetos e componentes](Inventarios/Hierarquias.tsv)
- [Resumo das cenas](Inventarios/Cenas.tsv) e [catálogo de prefabs](Inventarios/Prefabs.tsv)
- [Mapa dos caminhos antigos e atuais](Inventarios/Migracao.tsv)
- [GDD completo](GDD.md)

## Onde cada parte fica

| Local | Conteúdo e forma de inspecionar |
|---|---|
| `Assets/Scenes/Menu Principal.unity` | Entrada do executável, Canvas do menu, Configurações, Conquistas e Memórias. Abra primeiro no Editor. |
| `Assets/Scenes/Campanha/` | Dez cenas jogáveis com versões temporais, sistemas, HUD e conteúdo opcional. A ordem está em `ProjectSettings/EditorBuildSettings.asset`. |
| `Assets/Scenes/Prototipos/` | Cena de exemplo URP, estudo da Cabine, comparação visual e kit. Consulte para estudar o processo. |
| `Assets/Scripts/` | C# de jogabilidade. As pastas Cinema, Bilheteria, Manutencao, Deposito, Corredor, Sala2, Saguao, Administracao, Arquivo e UltimaSessao seguem o domínio das fases. Player, Opcionais, Progressao e UI atendem vários capítulos. |
| `Assets/Prefabs/` | Cenas usam instâncias de Jogador, objetos de puzzle, poltronas, atmosfera, interfaces, elenco, vestígios e relíquias. Abra os prefabs no Isolation Mode para localizar seus filhos, componentes e Overrides. |
| `Assets/Animations/` | Animation Clips, controllers e Timelines na subpasta Timelines. Inspecione curva, tempo, estado, evento e vínculo com o Animator. |
| `Assets/Art/`, `Assets/Materials/`, `Assets/Shaders/`, `Assets/Textures/` | Malhas importadas, materiais, shaders Toon e monocromático, fundos e cartões. Os arquivos de produção ficam em `Arte/`. |
| `Assets/Audio/` | Mixer, trilha, efeitos, passos, ambiências e sons de mecanismos. Associe AudioSource e AudioMixerGroup pelo Inspector. |
| `Assets/Logos/`, `Assets/Fonts/` | Marca do jogo, opções de ícone, fonte SDF e licença. O menu usa `Logo do Jogo.png` como Sprite. |
| `Assets/Content/` | ScriptableObjects de casos, regras de puzzle, pistas, itens, atmosfera, memórias e definições. |
| `Assets/Resources/` | Índices `Conquistas.asset` e `Colecao.asset` consultados por nome em tempo de execução. |
| `Assets/Settings/` | Renderers URP, perfis de renderização e perfil de build Windows. |
| `Assets/Editor/`, `Assets/Prototipos/` | Ferramentas da Cabine e provas de animação, circulação e integração Blender–Unity. |
| `Packages/`, `ProjectSettings/` | Dependências, build, tags, camadas, física, áudio, projeto e qualidade. Preserve `.meta` junto de cada asset. |
| `Documentacao/`, `Docs/` | GDD, documento técnico, histórico, roteiro por fase, auditoria, evidências e capturas. |
| `Arte/`, `Builds/`, `Logs/` | Fontes externas editáveis, pacotes executáveis e registros locais de validação. O executável depende dos arquivos ao lado do EXE. |

### Ler a nova Hierarchy

Nas cenas jogáveis, **Cenário e épocas** reúne arquitetura fixa e grupos Presente/Passado. **Gameplay** reúne Lia, projetor, estado do capítulo, puzzles e objetos manipuláveis. **Apresentação** reúne luzes, atmosfera, trilha e câmeras. **Interface** reúne Canvas e EventSystem. **Exploração opcional** reúne testemunhos ambientais, vestígios, colecionáveis e ações opcionais. No menu, a câmera fica em Apresentação, e o Canvas e o EventSystem ficam em Interface.

Use **Hierarchy** para instâncias da fase e **Project** para o asset de origem. O ícone azul e a opção **Select** no painel de Prefab apontam o arquivo. Alterações em uma instância aparecem como Overrides. Em cenas nas duas épocas, ative a variante para inspeção visual no Editor e confira o estado real pelo projetor em Play Mode.

### Metadados e nomes de cena

O Unity grava referências com GUID de asset e fileID de objeto. Moveu um arquivo com o seu `.meta`, o GUID acompanha o arquivo. Também existem referências textuais. Renomear uma cena exige atualizar **EditorBuildSettings.asset**, os campos de `SceneFlow` na cena e os valores padrão no script. Mantenha separados os IDs de PlayerPrefs e os nomes dos arquivos. Um save antigo deve continuar reconhecível depois de uma mudança de pasta.

## Arquitetura de execução

```mermaid
flowchart TD
    A[InputSystem_Actions e PlayerInput] --> M[FirstPersonController]
    A --> I[PlayerInteraction]
    A --> Q[InventoryControls]
    M --> C[CharacterController e PushRigidbody]
    I --> R[PlayerRaycast e Collider]
    R --> P[CinemaInteractable, estação ou projetor]
    P --> S[Run da fase e condição de vitória]
    P --> T[Estado temporal, iluminação e som]
    Q --> L[PlayerInventory e PlayerFlashlight]
    S --> H[HUD, memória e resultado]
    S --> G[CampaignProgress e SceneFlow]
    G --> N[PlayerPrefs e próxima cena]
```

**Entrada.** `Assets/InputSystem_Actions.inputactions` contém ações e bindings. `PlayerInput` no prefab Jogador mantém o esquema Keyboard&Mouse. `FirstPersonController` usa a ação de movimento, a mira, corrida, salto e agachamento. O controle usa cápsula de 1,78 m de altura e raio de 0,34 m. Os valores padrão de velocidade são 4 m/s andando, 6,8 m/s correndo e 2 m/s agachada. O raio da mira alcança 3 m. Confirme as propriedades ao selecionar a instância de Jogador na fase.

**Mira.** `PlayerInteraction.Update` sai quando o cursor está solto ou a pausa detém a ação. `PlayerRaycast.TryHit` ignora os colisores da própria Lia. A primeira superfície sólida fornece alcance e alvo. `OptionalTarget` permite a mira em gatilhos opcionais dentro desse alcance. `CinemaInteractable.Prompt` retorna o texto disponível. Ao pressionar E, a interação aprovada pode iniciar um gesto de Lia.

**Troca de época.** `CinemaProjector.TrySwitchEra` determina o conjunto oposto e consulta `EraCollisionCheck` com os volumes de destino antes de alternar. A troca aceita atualiza os GameObjects Past/Present, publica `EraChanged` e conta para o desafio temporal. `EraTransition`, `EraAmbience`, `EraFog`, `EraAtmosphere`, `StoryProps` e os sistemas de projeção exibem os efeitos associados. Sob uma obstrução, o projetor mantém o conjunto atual. O clipe dos rolos dá feedback visual e espacial.

**Física.** `FirstPersonController` move por `CharacterController.Move`. O contato com Rigidbody passa por `PushRigidbody`: só o corpo apropriado recebe resposta horizontal. O carrinho e as caixas participam da simulação 3D. O chão, a porta, a grade e os móveis sólidos têm Collider. Chave, filme, zona de saída, placa e vagas usam gatilhos ou consultas específicas para produzir mudanças. `CartResetStation` repõe o carrinho. Mostre separadamente o piso sólido, o gatilho e o Rigidbody.

```mermaid
flowchart LR
    U[Contato com carrinho] --> F[PushRigidbody move o carrinho]
    F --> P[CartPressurePlate recebe o gatilho correto]
    P --> G[Animator abre a grade]
    P --> C[CinemaRun começa o relógio]
    C --> H[CinemaHud mostra o tempo]
    G --> A[Passagem técnica liberada]
```

**Estado da Cabine.** `CinemaRun` inicializa 180 s e dois fragmentos. A ficha e as pistas usam leitura, que pausa o contador. `KeyPickup` e `FilmFragment` enviam a coleta ao estado. O conjunto particular já recolhido é consumido e a contagem tem limite. `TechnicalDoor` verifica a chave. `ProjectionPanel` testa a sequência e chama `TryRestoreProjection`. `CompartmentRelease` ativa o conteúdo após a animação. `ExitZone` chama `TryExit`, que exige fragmentos e projeção restaurada. O evento `Finished` dirige o resultado e o áudio. Vitória registra a memória. A contagem esgotada gera derrota. Repetir recarrega a cena.

**Salvamento.** `CampaignProgress` calcula a primeira fase incompleta a partir de dez classes de progresso. As regras gravam no perfil mediante condições de conclusão. `SceneFlow` resolve o próximo nome só depois da condição registrada. `NewGameMenu` pede confirmação antes de `CampaignProgress.Reset`. Esse reset cobre a campanha e o inventário, e os IDs de Coleção, Conquistas e preferências permanecem. As chaves estão nos `SaveKey` das regras e nos scripts de preferências. No Windows, PlayerPrefs é isolado pela combinação Company/Product. O ensaio usa nome de produto próprio.

**Leitura, pausa e cenas.** `CinemaReadingPanel` aplica o modo de leitura no contexto da Cabine. `PlayerOptionalActions` oferece a leitura curta e o assento pelo mesmo painel opcional. `PauseMenu` coordena foco, cursor, suspensão de tempo, `AudioListener.pause` e confirmação de saída. O retorno ao menu descarta a tentativa atual. A limpeza verifica a existência de cada objeto UI quando a cena descarrega. `SceneFlow` impede cargas concorrentes e usa as cenas da lista oficial.

**Inventário e lanterna.** `PlayerInventory` reserva o primeiro slot à lanterna, valida IDs e guarda os cinco espaços. O estado equipado é temporário por cena. `InventoryControls` recebe 1–5, Q/0 e F. `PlayerFlashlight.Illuminates` verifica estado ligado, alcance, ângulo do feixe e o primeiro colisor atingido. `CorridorMark` e `SecretPickup` usam essa regra. No Corredor, uma marca fora de ordem é recusada. Na Sala 2, a relíquia aparece e responde a E só enquanto iluminada.

**Ações opcionais e coleção.** `NpcRoutine` mantém a pose editada do personagem e gira o modelo quando começa a conversa. `OptionalSeat` tem encaixe, olho e saída. O assento usa curva, Animator e cápsula. `OptionalReading` grava o ID quando o texto aparece. `SecretCache` confere três discos. O evento da tampa libera a placa, e só nesse ponto grava Curioso Demais. `AchievementCatalog` guarda o maior progresso, conta os IDs distintos e grava antes de avisar. A fila do `AchievementToast` evita avisos simultâneos. `PuzzleAchievementAttempt` associa troca e ajuda à cena atual. A ficha histórica aproveita Além do balcão para migrar o registro.

**Exibição e luz.** `CabinOpening` usa a Timeline O ingresso de Helena e devolve a câmera ao começo da partida. `SceneFlow` toca o fade entre fases. `FinaleScreening` coordena projetor, clipes, luz e depoimentos. `FinaleHud` controla o cartão de epílogo e o encerramento. Verifique marcações, PlayableDirector, bindings e posição final da câmera no Inspector.

### Tabela de sistemas por fase

| Fase | Regras C# e dados | O que mostrar |
|---|---|---|
| Cabine | `Cinema/CinemaRun.cs`, `Cinema/ProjectionPanel.cs`, `Cinema/PhaseOneProgress.cs`, `UI/CinemaHud.cs` | Carrinho, placa, sequência, fragmentos 0/2, relógio e saída. |
| Bilheteria | `Bilheteria/TicketOfficeRun.cs`, `TicketOfficeCase.cs`, `TicketOfficeDrawer.cs` | Canhoto e mapa determinam série e gaveta. Abrir só libera o registro ao fim do movimento. |
| Manutenção | `Manutencao/MaintenanceRun.cs`, `MaintenanceCase.cs`, `MaintenanceStation.cs` | Módulo, diagrama, entrada/saída e tampa. O registro comprova o horário. |
| Depósito | `Deposito/DepotRun.cs`, `DepotCase.cs`, `DepotCrateBay.cs` | Correspondência de caixa e vaga, duas caixas e circulação do Presente. Compartimento opcional usa SecretCache. |
| Corredor de Serviço | `Corredor/CorridorRun.cs`, `CorridorMark.cs`, `CorridorStation.cs` | Lanterna no Past, três marcas no Present, grade e registro final. |
| Sala 2 | `Sala2/ScreeningRun.cs`, `ScreeningCase.cs`, `ScreeningProjection.cs` | Combinação lente/fotograma, obturador, luz da tela e registro. |
| Saguão | `Saguao/LobbyRun.cs`, `LobbyCase.cs`, `LobbyStation.cs` | Programa, relatório e Marta. Demo opcional pela Bomboniere. |
| Administração | `Administracao/AdministrationRun.cs`, `AdministrationCase.cs`, `AdministrationStation.cs` | Três fontes, cronologia, conclusão e curso da gaveta. |
| Arquivo Fechado | `Arquivo/ArchiveRun.cs`, `ArchiveCase.cs`, `ArchiveStation.cs`, `ArchiveSlotDisplay.cs` | Sinais, sequência, abertura e Rolo B. |
| A Última Sessão | `UltimaSessao/FinaleRun.cs`, `FinaleCase.cs`, `FinaleScreening.cs` | Preparação nas duas épocas, rolos, projeção e epílogo. |

Todos os caminhos da coluna de regras partem de `Assets/Scripts/`. As classes com sufixo **Case** alimentam conteúdo e condições editáveis. **Run** coordena o estado em jogo. **Progress** acessa o perfil. **Station** traduz a ação do elemento físico em chamada à regra. **Hud** exibe valores e conecta os controles de interface.

## Estudo guiado pelo Inspector e pelo código

### Da tecla E à resposta da fase

1. Abra a Cabine, selecione **Gameplay → Jogador** e examine `PlayerInput`. Na referência `Assets/InputSystem_Actions.inputactions`, procure a ação de interação e seus bindings. Entre em Play Mode.
2. Abra `Assets/Scripts/Player/PlayerInteraction.cs` e acompanhe a atualização da mira. `PlayerRaycast` recebe o ponto de vista e consulta Collider 3D. O primeiro sólido limita a leitura. A seleção de um `OptionalTarget` em gatilho só vale quando ele está acessível à frente desse limite.
3. Mire na porta técnica no Presente, pressione E e observe o prompt com a chave ausente. Encontre o componente `TechnicalDoor` e a referência ao estado da Cabine. Repita após coletar a chave no Passado. A mesma tecla consulta outro estado quando muda o componente mirado.
4. Na grade, compare a posição inicial da folha com a passagem depois de empurrar o carrinho. O Animator governa o movimento visual e o Collider que acompanha a folha. Consulte o método `CartPressurePlate.OnTriggerEnter` para explicar por que o jogador em contato com a placa tem efeito diferente do carrinho.

| Parte do encadeamento | Abra no Project ou Inspector | Informação para apontar |
|---|---|---|
| Movimento | `Assets/Scripts/Player/FirstPersonController.cs` e `Jogador.prefab` | Cápsula, velocidade, eixo de câmera, teto no agachamento e deslocamento por `CharacterController.Move`. |
| Alvo sólido ou opcional | `PlayerInteraction.cs`, `PlayerRaycast.cs`, `OptionalTarget.cs`, Collider do objeto e campo `action` | Alcance, oclusão pelo cenário e ligação com a ação concreta. |
| Uso aprovado | `CinemaInteractable` e o componente que implementa `Prompt` e `InteractWithGesture` ou `Interact` | Estado da tentativa e resultado. O gesto acompanha ações aprovadas. |
| Pressão e grade | `CartPressurePlate.cs`, `CinemaRun.StartCountdown` e Animator do portão | O collider do carrinho inicia a etapa. A animação, o material e o HUD apresentam a mudança. |
| Troca de época | `CinemaProjector.cs`, `EraCollisionCheck.cs` e os campos `presentSet` e `pastSet` | O espaço no destino é verificado antes de alternar os grupos e publicar `EraChanged`. |
| Cena seguinte | `Assets/Scripts/UI/SceneFlow.cs`, `Assets/Scripts/Cinema/CampaignProgress.cs` e Build Profiles | A condição de progresso habilita Avançar. O nome precisa existir na lista de cenas do build. |

### Extensão e depuração de cada fase

| Cena | Selecione e siga a referência | Exercício para demonstrar |
|---|---|---|
| Cabine | Placa → `CartPressurePlate` → `CinemaRun` → `CinemaHud` | Reponha o carrinho, abra a grade e pause o tempo com a leitura. Explique a diferença entre Collider sólido e gatilho. |
| Bilheteria | Gaveta → clique/animação → leitura do caso em `Assets/Content/Caso - Bilheteria.asset` | Abra uma gaveta inadequada e a correta. Compare a animação e o momento em que a investigação libera o registro. |
| Manutenção | Seletor → estado de origem/destino em `Assets/Scripts/Manutencao/` → tampa do registro | Demonstre E2 → S3 e a etapa que falta quando apenas um seletor está correto. |
| Depósito | Caixa Rigidbody → vaga correspondente → travessia nas duas épocas | Use a caixa incorreta na vaga. Reponha, encaixe e compare a rota de saída antes e depois. |
| Corredor de Serviço | `CorridorRun.route` → três `CorridorMark` → `exitGate` e estação de registro | Tente E no escuro. Acenda, registre em ordem e mostre onde o material revelado e a luz confirmada são ativados. |
| Sala 2 | console → seletores de lente e fotograma → Animator do obturador | Execute uma combinação errada. Use 50 mm/17. Identifique a ligação física entre a folha e a luz da projeção. |
| Saguão | programa, relatório e Marta → mesa de comparação → memória | Abra a comparação antes das três fontes. Após o depoimento, explique como o estado distingue uma fonte lida da hipótese selecionada. |
| Administração | quadro de cronologia → hipótese → gaveta → protocolo | Reordene propositalmente as evidências. Compare a limpeza da cronologia com uma hipótese incorreta na segunda etapa. |
| Arquivo Fechado | leitor de sinais → Animator da tampa → Rolo B | Tente coletar durante a abertura. Mostre o callback de fim que disponibiliza o conteúdo. |
| A Última Sessão | máscara e rolos → projetor → Timeline e epílogo | Pule a sequência em uma tentativa e assista em outra. Confira se ambos os fluxos gravam a memória final e liberam o retorno. |

### A revisão de Lia e dos NPCs

**Lia.** Abra `Assets/Prefabs/Jogador.prefab` em modo de isolamento. A câmera está no pivô, enquanto calça, jaqueta, mangas, mãos e rosto pertencem a `Lia · Corpo`. A camada `CorpoLia` protege a visão do interior do rosto e do cabelo. As outras três malhas participam do enquadramento. O Animator usa caminhos do esqueleto genérico. Em `LiaLocomotion`, a velocidade horizontal da cápsula e os estados de chão/agachamento alimentam o Blend Tree. `LiaGestures` usa a camada `Gestos` para alcance, pressão e coleta.

**Onde a lanterna fica.** Abra a cadeia `RightUpperArm → RightLowerArm → RightHand → Modelo em mãos`. O último objeto herda o movimento do punho e contém `Lanterna.prefab`. Compare o mesmo prefab na bancada do Passado. `LiaFlashlightGrip` recebe câmera, ombro, antebraço, punho, empunhadura e transform do feixe. Depois de o Animator atualizar a pose, o script calcula a posição do cotovelo mantendo o comprimento dos segmentos. A direção da câmera orienta a lente. Um raycast da câmera à lente evita colocar a origem do feixe do outro lado de uma parede próxima. `PlayerFlashlight` continua decidindo propriedade, slot, liga/desliga e revelação.

**NPCs.** Abra `Assets/Prefabs/Interacoes/Elenco/` ou `Assets/Prefabs/Espectadora Marta.prefab`. A pose permanece gravada nos ossos e pode ser inspecionada no prefab. `NpcRoutine` usa `model` como pivô visual, `modelForward` como eixo da face local e `turnSpeed` para girar em direção ao jogador no plano horizontal. A leitura opcional chama `TalkTo` por `PlayerOptionalActions`; o depoimento obrigatório chama a mesma função por `LobbyRun`. Ao terminar o giro, o modelo permanece naquela orientação até a próxima conversa. Os clipes anteriores constam do histórico de produção.

**Gavetas da Bilheteria.** Em `TicketOfficeRun`, `recordDisplay` referencia a pasta que contém a malha do papel e o objeto interativo `record`. Os dois começam inativos. `TicketOfficeDrawer` só pede a revelação quando o Animator da gaveta selecionada alcança o fim do estado `Abrir`. A malha e a leitura então voltam juntas. As etiquetas continuam visíveis para permitir a dedução pelo canhoto e pelo mapa.

| Sintoma | Primeiro controle | Evidência que você pode reproduzir |
|---|---|---|
| NPC se move fora da conversa | Campos `model`, `modelForward` e `turnSpeed` em `NpcRoutine` | Observe o modelo parado e abra a conversa por outro ângulo. Só a rotação muda. A posição e a pose dos ossos ficam fixas. |
| Punho parece separado | Hierarchy de `Lia · Corpo` e referências de `LiaFlashlightGrip` | Equipe e guarde a lanterna olhando para o chão. Siga a manga até a mão. Compare com o local da lanterna na bancada. |
| Luz ultrapassa um canto | Origem do feixe, sombra adicional no perfil URP e collider da divisória | Aproxime a lente do canto. Confirme que a superfície do lado visível recebe luz e que a marca obstruída continua sem cabeçalho de interação. |
| Cartaz aparece solto ou conflita com outro | Transform, Canvas em World Space, Collider da parede e Overrides da cena | Alterne os conjuntos temporais. Confira sombra ou folga de montagem, área legível e rota de aproximação. Mova a raiz que leva consigo o alvo opcional. |

### Autoria e prova do novo Corredor

A planta reside em `Assets/Scenes/Campanha/Corredor de Serviço.unity`, em **Cenário e épocas → Estrutura do corredor → Ala de inspeção · labirinto**. A área combina laje, forro, divisórias do grid e rodapés. A parede do corredor original foi aberta nos dois portais. A alvenaria ao meio separa fisicamente a chegada da volta. `Assets/Materials/Corredor/` guarda os quatro materiais de inspeção com preenchimento próprio e emissão preta. A atmosfera temporal, o posto, as caixas de texto e a grade continuam com referências de cena editáveis.

![Planta do labirinto usada para reproduzir a validação](Figuras/Planta%20do%20Corredor.png)

| Entrada ou estado | Classe, campo ou asset | Efeito observável |
|---|---|---|
| E na bancada do Passado | `CorridorStation` e `CorridorRun.CanCollect`, `PlayerInventory.TryCollect` | Lanterna no primeiro slot quando disponível. O modelo é removido da bancada. |
| F com a lanterna selecionada | `InventoryControls` e `PlayerFlashlight.Toggle` | O Spot Light alterna. O modelo permanece na mão até guardar. |
| Alvo ainda não registrado | `CorridorMark.IsLit` e `PlayerFlashlight.Illuminates` | Distância, cone e colisão determinam quando a tinta acende e o prompt aparece. |
| E em uma marca acesa | `CorridorRun.TryConfirmMark` e o vetor serializado `route` | A marca esperada incrementa `MarksRead`. Uma resposta fora de ordem marca `RejectedMark` sem zerar o progresso. |
| Retorno ao ponto confirmado | `CorridorMark.confirmedPaint` e `inspectionLamp` | A pintura e a iluminação baixa permanecem como referência local. |
| Terceira marca válida | `CorridorRun.IsRouteOpen` e `exitGate` | `exitGate.Play("Abrir")` começa a animação. O Collider acompanha a folha até o vão ficar livre fisicamente. |
| E no registro | `CorridorRun.ReadRecord`, `CorridorProgress.RecordDiscovery`, `SceneFlow` | Registra a memória, o evento Luz na Escuridão e habilita a Sala 2. |

Para medir a geometria, ligue Gizmos e use o centro de A1 em X −2,74 e Z −1,35. Cada letra seguinte subtrai 2,58 m de X e cada linha soma 2,58 m em Z. A verificação lança um raio horizontal entre cada par de vizinhos e compara o bloqueio com a topologia da planta, incluindo as duas aberturas e a vedação do caminho antigo. Para testar a interação separadamente, caminhe com a cápsula no Presente, faça uma tentativa sem luz, uma fora do cone e outra atrás de uma parede. Vá à grade com 2/3 antes de verificar a terceira marca.

### Como diagnosticar progresso e regressões

1. Confirme a versão do Editor e o objeto de cena, depois abra os Overrides. Observe o resultado esperado em uma tentativa limpa, usando o mesmo preset e a mesma época.
2. Se um asset rosa ou vazio apareceu após mover uma pasta, compare o GUID do `.meta` com `Inventarios/Arquivos.tsv`. Se a fase abre no Editor e falha no exe, confira a inclusão em `ProjectSettings/EditorBuildSettings.asset` e a referência textual do fluxo.
3. Se um alvo está visível e E não responde, examine a distância, o primeiro colisor, a época, pausa/leitura e o estado local. Em uma marca, compare também o feixe renderizado com o colisor devolvido por `Illuminates`.
4. Se o efeito aparece, mas a memória não grava, procure o ponto de conclusão da classe de progresso da fase. Por exemplo, abrir a grade do Corredor altera a tentativa. Ler o registro chama `CorridorProgress.RecordDiscovery`.
5. Ao reproduzir uma derrota e um reinício, observe relógio, fragmentos, posição e memória depois de recarregar. Ao reproduzir Novo Jogo, confirme o escopo da campanha e observe Conquistas e Coleção em um perfil de ensaio.

## Produção de recursos

### Acabamento editável e arquivos originais

Abra `Arte/Acabamento/Oficina do Cine Aurora.blend` para editar as nove coleções de modelos. O exportador usa tamanho real, origem de montagem e materiais por peça. Na Unity, as malhas ficam em `Assets/Art/Acabamento`. `Assets/Prefabs/Acabamento` reúne as montagens e referencia `Assets/Materials/Acabamento`. Para revisar encaixes, compare a nova malha com o colisor e seu pivô. Nas caixas do Depósito, o Rigidbody e o encaixe originais ficam na raiz e o modelo acompanha a carga.

No projetor temporal, os carretéis ficam nos pivôs animados. A carcaça e a objetiva formam a parte estática. A luminária conserva o interruptor compartilhado, com luz e vidro emissivo junto ao refletor. No Corredor, use a hierarquia de `Corredor principal` para verificar suportes, faixa de travessia e recuo da luminária.

### Contato das mãos de Lia

`PlayerInteraction.cs` transmite a face atingida pelo raio da câmera ao gesto aprovado. `LiaGestures.cs` inicia o estado de alcance, pressão ou coleta na camada **Gestos** de `Lia_Corpo.controller`. Os clipes `Corpo_Alcancar.anim`, `Corpo_Pressionar.anim` e `Corpo_Coletar.anim` têm seis chaves na propriedade **Contact Weight**. Elas determinam quando a mão se aproxima da superfície e quando volta à postura do clipe.

`LiaContactPose.cs` fica no Animator do prefab `Jogador`. Calcula cotovelos e pulsos a partir do comprimento dos ossos e da face atingida, com limites de alcance e rotação. Ao empurrar, `PushRigidbody` fornece o contato da cápsula com o corpo móvel. A pose acompanha a superfície e inclina o torso. A lanterna ocupa a mão direita e deixa a esquerda livre. Para estudar no Inspector, compare a postura base na janela **Animation** com a pose aplicada em Play Mode.

### Fontes das projeções

`Arte/Acabamento/Filme restaurado do Cine Aurora.blend` reúne as sete cenas de renderização. Os scripts `montar_projecoes.py` e `modelar_cine_aurora.py` geram as fontes com os adereços e o elenco locais. Os sete PNGs ficam em `Assets/Textures/Sala2` e `Assets/Textures/UltimaSessao`. Os vínculos estão nos casos de Sala 2 e A Última Sessão. O caderno do Saguão usa o fotograma correto da Sala 2. [Registro de validação](../Docs/VALIDACAO_ARTE_V1_146.md)

### Arte e animação

Os modelos de Lia, personagens, lanterna, cenários e relíquias têm fontes em `Arte/`. A entrega preserva os `.blend` e os arquivos OBJ existentes. Nos objetos importados, confira escala, material, pivô, malhas, rig e clips. O prefab adiciona os elementos Unity de jogo, como Collider, Rigidbody, Animator e referências ao script. Um mesmo modelo pode ter o aspecto alterado por materiais sem depender do código de regra.

Para inspecionar um mecanismo, selecione o GameObject, localize o Animator Controller e abra o clipe em **Window → Animation → Animation**. Procure os keyframes de início, movimento e posição aberta. Compare o instante do evento com a posição visível da tampa ou gaveta. Na Cabine, a porta e a grade podem bloquear a cápsula. No Depósito, o clipe do compartimento chama FinishOpening. Na Sala 2, o obturador habilita a exibição quando limpa a objetiva. [Histórico de animações](../Docs/ANIMACOES.md)

A luz temporal usa volumes e materiais URP. O Presente e o Passado compartilham as formas de interação. A monocromia é aplicada ao enquadramento do Passado conforme a câmera do cinema. Bloom e vinheta são preferências ajustáveis. A grade e a mensagem da mira permitem conferir a regra mesmo com pós-processamento desligado.

### Áudio e tratamento de eventos

A equipe relata o uso de ferramentas de IA em todos os conteúdos sonoros. A seção Áudio, IA e implantação documenta as evidências e os limites da atribuição. No Inspector, escolha a fonte e siga o roteamento até o AudioMixer. `AudioVolumeSettings` grava os níveis. `EraAmbience` alterna os loops por época. `AnimationSound` chama o som no frame registrado no clip. `PlayerMovementAudio` consulta a superfície real pelo contato e ajusta passos ou aterrissagem. Faça a demonstração da ação duas vezes e confirme que o evento volta a tocar.

### Interface e textos

As telas usam Canvas com escalonamento e textos SDF. Use o **EventSystem** para foco de teclado. `SceneFlow`, `MainMenuPhases`, `MainMenuSettings`, `AchievementsMenu`, `MemoryArchive` e a pausa conectam botões a estados. No HUD, o valor vem de Run ou do inventário. Em **Conquistas**, o contador responde a ScriptableObjects e PlayerPrefs. O sprite da logo no menu não intercepta cliques.

### Origens e créditos

| Recurso | Origem/uso |
|---|---|
| Logo do jogo | Arte fornecida por Igor Filipi. `Assets/Logos/Logo do Jogo.png`. A variante com fundo e o ícone do aplicativo têm usos distintos. |
| Cinema, personagens e relíquias | Produção da equipe. Fontes em `Arte/`, recursos importados em `Assets/Art/` e prefabs em `Assets/Prefabs/`. |
| Música, efeitos, ambiências e passos | Geração sonora integral por ferramentas de IA como experimento acadêmico. Geradores, relatórios e amostras nas pastas de arte e áudio. |
| Liberation Sans | Projeto Liberation Fonts. Arquivos de fonte e licença SIL Open Font License 1.1 em `Assets/Fonts/`. |
| Modelo Universal 3D e ferramentas | Conteúdo padrão Unity e pacotes identificados no manifesto. A cena de exemplo foi preservada na área de protótipos. |
| Guia e referência de aula | Guia UNITRI da V2 e exemplo Plataforma3D. O cinema, a alternância temporal, as pistas e os mecanismos descritos no GDD são adaptações do projeto. |

O inventário registra os caminhos, extensões, tamanhos e GUIDs dos arquivos. A origem e as licenças devem acompanhar qualquer recurso adicional. Os PNGs e os fundos de projeção são recursos editáveis no projeto. Quando um histórico de origem específico não estiver no repositório, confirme com o integrante que o produziu antes de atribuí-lo a terceiros.

## Conferência da rubrica

Cada linha descreve uma demonstração. O guia trabalha com 20 verificações de 0,5 ponto e avalia o jogo em execução. As perguntas técnicas são individuais e o estudante pode consultar o projeto. Para responder, mostre **arquivo, entrada/condição e efeito**. [Guia de Desenvolvimento da V2](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html)

| Nº | Verificação | Roteiro e evidência a mostrar |
|---|---|---|
| 01 | Controle C# | Mova com WASD, mire com mouse e pule. Abra FirstPersonController e o Input Actions. |
| 02 | Mecânica principal | Use E no projetor e atravesse o acesso que muda com a época. Mostre CinemaProjector e os dois grupos. |
| 03 | Interação altera estado | Use a chave na porta técnica no Presente. Mostre TechnicalDoor e o efeito no Animator. |
| 04 | Pontuação C# | Recolha o fragmento, confira 1/2 e tente repetir. Mostre FilmFragment, CinemaRun e CinemaHud. |
| 05 | Colisores sólidos | Caminhe contra a grade fechada e mantenha Lia sobre o piso. Mostre Collider e CharacterController. |
| 06 | Gatilho de gameplay | Acione a placa com o carrinho. Mostre o volume e o início de 03:00. |
| 07 | Rigidbody efetivo | Empurre o carrinho. Mostre Rigidbody, Collider e PushRigidbody. |
| 08 | Duas instâncias | Selecione duas poltronas reutilizadas e aponte a mesma origem ou variante no Project. |
| 09 | Transição entre cenas | Pressione Novo Jogo. No resultado de vitória, avance da Cabine à Bilheteria. |
| 10 | Canvas inicia a partida | Selecione o Canvas, Novo Jogo e a ação de confirmação. |
| 11 | HUD atualizado | Mostre estado temporal, fragmentos e relógio em Play Mode. |
| 12 | Resultados | Termine com dois fragmentos e saída, e deixe 03:00 expirar numa tentativa separada. |
| 13 | Música audível | Ouça a trilha no jogo, confira AudioSource, mixer e volume. |
| 14 | Efeito acionado por evento | Troque a época duas vezes e ouça o efeito dos rolos. Mostre o ponto no clip. |
| 15 | Clip no Animator | Abra grade ou tampa e selecione Controller e curva. |
| 16 | Leitura visual | Percorra hall e passagem técnica. Mostre câmera, materiais, mira e alvos de leitura. |
| 17 | Adaptação da equipe | Use a mesma passagem nas duas épocas e mostre como isso muda a rota escolhida. |
| 18 | Dois desafios | Use a dedução de símbolos no painel e a manobra física do carrinho. |
| 19 | Fluxo até a conclusão | Jogue da abertura à saída da Cabine, com condição completa e avanço. |
| 20 | Reinício após resultados | Repita após derrota e vitória. Confira posição, objetos, 0/2, relógio e registros de perfil. |

A avaliação presencial está marcada para 03/12 no guia. A build é recomendada. O projeto-fonte com Assets, Packages e ProjectSettings é disponibilizado para inspeção. Use o equipamento presencial para conferir teclado, mouse, resolução, som e clareza com jogadores.

## Perguntas para treinar

### Por que usar Rigidbody e CharacterController?

O Rigidbody simula o corpo empurrado. O controlador move a cápsula de Lia conforme o Input System. No contato, PushRigidbody aplica a resposta apropriada ao carrinho. A consequência aparece quando o próprio carrinho alcança o volume correto da placa. Mostre os dois Inspectors e faça a manobra.

### Qual código marca a pontuação sem duplicar?

FilmFragment recebe o contato de Lia. CinemaRun aceita até dois fragmentos durante `RunResult.Playing`. A coleta aceita consome a instância e publica um evento. O HUD lê o total atual. Uma repetição do evento no objeto consumido não acrescenta outro ponto.

### Como impedimos que a troca prenda Lia?

CinemaProjector lê as duas variantes. Antes de ativar a outra, EraCollisionCheck avalia a cápsula na posição atual sobre os colisores da época candidata. Se o local estiver ocupado, o estado atual permanece. Mostre uma tentativa bloqueada e outra após se afastar.

### Como a fase consulta a pista certa?

Cada capítulo tem leitor, caso ou estado de investigação. A interação habilita a pista e o HUD recebe o texto. A regra de conclusão lê os valores já conhecidos, itens ou sinais. Na Bilheteria, o canhoto identifica o assento e o mapa liga sua posição a uma série.

### O que a lanterna verifica além de estar equipada?

A luz precisa estar ligada. PlayerFlashlight compara distância e direção ao feixe real e usa PlayerRaycast para conferir o primeiro colisor. Uma parede interrompe a percepção mesmo com o alvo no cone. Demonstre com o rodapé do Corredor ou o anel na prateleira da Sala 2.

### Em que momento o conteúdo de uma tampa fica pegável?

A estação pede a animação. O clipe movimenta a tampa. Um Animation Event chama CompartmentRelease, ou FinishOpening no compartimento de remessas. O filho com o item fica ativo depois da liberação. No Inspector, compare o tempo do evento com a curva e confirme em Play Mode.

### Como o projeto diferencia tentativa, campanha e perfil?

A instância da cena guarda objetos e estado em andamento. As classes Progress registram conclusão e o menu escolhe a primeira fase pendente. O perfil guarda também preferências e coleção usando chaves próprias. Reiniciar a tentativa recarrega a cena. Novo Jogo apaga a campanha e o inventário após confirmação.

### O que acontece quando o jogador sai no meio de uma leitura ou assento?

PauseMenu pede confirmação e SceneFlow abre o menu. PlayerOptionalActions solta a atividade, limpa navegação, movimento e UI ainda existentes. A descoberta já gravada permanece no perfil. Ao voltar, a cena começa do início.

### Como reproduzir a verificação de um defeito?

Comece pela versão, fase, estado do perfil e preset. Registre a sequência de entrada, o esperado e o observado. Reproduza no Editor. Depois, rode o mesmo caso na build e confira o Console/log. Compare com a versão de partida antes de mudar mais de uma variável.

## Abrir, compilar e publicar

1. No Unity Hub, adicione a pasta `My project`. Abra com a versão registrada em `ProjectSettings/ProjectVersion.txt`.
2. Use **File → Build Profiles → Windows** e confira 11 cenas habilitadas, com Menu Principal em primeiro lugar.
3. Execute Play Mode com Console visível. Confira resolução, controles e saída de áudio no computador da apresentação.
4. Gere Windows x64 em pasta de saída própria. Entregue o EXE, pasta Data, bibliotecas e demais arquivos que a Unity gera.
5. Use o pacote de ensaio para selecionar qualquer capítulo durante a demonstração. A build de ensaio usa um perfil separado.
6. Atualize GDD e documento técnico quando um valor, comportamento ou responsável mudar. Guarde a relação entre commit, tag e pacote.
7. Os commits usam `[Categoria] Descrição - vX.Y` e `vX.Y.Z` para correções. As tags anotadas carregam o título e o resumo. Consulte o índice de mudanças abaixo, a branch principal, as tags e a release de entrega.

As cópias anteriores ficam na pasta **Backups** ao lado de `My project`. O arquivo **Indice.csv** informa o caminho e o commit de cada cópia. O documento histórico de recuperação informa o nome original de cada backup. [Histórico de recuperação](../Docs/BACKUP_E_RECUPERACAO.md)

## Apêndice A — Índice de código

### Administracao

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Administracao/AdministrationCase.cs](../Assets/Scripts/Administracao/AdministrationCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / Title / Body / ConclusionText |
| [Scripts/Administracao/AdministrationProgress.cs](../Assets/Scripts/Administracao/AdministrationProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Administracao/AdministrationRun.cs](../Assets/Scripts/Administracao/AdministrationRun.cs) | Coordena as condições e o estado em execução. | HasFile / Interact / SelectBoardOption / PlaceFile |
| [Scripts/Administracao/AdministrationStation.cs](../Assets/Scripts/Administracao/AdministrationStation.cs) | Traduz uma interação de estação em ação da fase. | Interact |

### Arquivo

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Arquivo/ArchiveCase.cs](../Assets/Scripts/Arquivo/ArchiveCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / Matches / GuidanceFor / NameOf |
| [Scripts/Arquivo/ArchiveProgress.cs](../Assets/Scripts/Arquivo/ArchiveProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Arquivo/ArchiveRun.cs](../Assets/Scripts/Arquivo/ArchiveRun.cs) | Coordena as condições e o estado em execução. | IsSlotSelected / MarkerAt / Interact / InteractWithGesture |
| [Scripts/Arquivo/ArchiveSlotDisplay.cs](../Assets/Scripts/Arquivo/ArchiveSlotDisplay.cs) | Atualiza a indicação visual do componente. | Show |
| [Scripts/Arquivo/ArchiveStation.cs](../Assets/Scripts/Arquivo/ArchiveStation.cs) | Traduz uma interação de estação em ação da fase. | Interact / InteractWithGesture |

### Bilheteria

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Bilheteria/TicketOfficeCase.cs](../Assets/Scripts/Bilheteria/TicketOfficeCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / GuidanceFor |
| [Scripts/Bilheteria/TicketOfficeDrawer.cs](../Assets/Scripts/Bilheteria/TicketOfficeDrawer.cs) | Componente auxiliar de Bilheteria. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact / InteractWithGesture |
| [Scripts/Bilheteria/TicketOfficeEvidence.cs](../Assets/Scripts/Bilheteria/TicketOfficeEvidence.cs) | Componente auxiliar de Bilheteria. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact |
| [Scripts/Bilheteria/TicketOfficeProgress.cs](../Assets/Scripts/Bilheteria/TicketOfficeProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Bilheteria/TicketOfficeRun.cs](../Assets/Scripts/Bilheteria/TicketOfficeRun.cs) | Coordena as condições e o estado em execução. | Read / ShowNotes / TryShowHint / CloseDocument |

### Cinema

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Cinema/AnimationSound.cs](../Assets/Scripts/Cinema/AnimationSound.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | PlayAnimationSound |
| [Scripts/Cinema/CabinEraCamera.cs](../Assets/Scripts/Cinema/CabinEraCamera.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | Campos e ciclo de vida do componente |
| [Scripts/Cinema/CabinGuidance.cs](../Assets/Scripts/Cinema/CabinGuidance.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | HintAt / For |
| [Scripts/Cinema/CabinMonochromeFeature.cs](../Assets/Scripts/Cinema/CabinMonochromeFeature.cs) | Integra o efeito de renderização ao pipeline. | AddRenderPasses |
| [Scripts/Cinema/CabinPickupAudio.cs](../Assets/Scripts/Cinema/CabinPickupAudio.cs) | Aciona clipes conforme os eventos do sistema. | PlayKey / PlayFragment |
| [Scripts/Cinema/CabinResultAudio.cs](../Assets/Scripts/Cinema/CabinResultAudio.cs) | Aciona clipes conforme os eventos do sistema. | PlayResult |
| [Scripts/Cinema/CampaignProgress.cs](../Assets/Scripts/Cinema/CampaignProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | IsPhaseUnlocked / Reset |
| [Scripts/Cinema/CartPressurePlate.cs](../Assets/Scripts/Cinema/CartPressurePlate.cs) | Reconhece o carrinho no volume e aciona grade e relógio. | OnTriggerEnter |
| [Scripts/Cinema/CartResetStation.cs](../Assets/Scripts/Cinema/CartResetStation.cs) | Restaura a posição do carrinho. | Interact / InteractWithGesture / IsInitialSpaceOccupied |
| [Scripts/Cinema/CinemaClue.cs](../Assets/Scripts/Cinema/CinemaClue.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact |
| [Scripts/Cinema/CinemaInteractable.cs](../Assets/Scripts/Cinema/CinemaInteractable.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact / InteractWithGesture |
| [Scripts/Cinema/CinemaMemory.cs](../Assets/Scripts/Cinema/CinemaMemory.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | Campos e ciclo de vida do componente |
| [Scripts/Cinema/CinemaProjector.cs](../Assets/Scripts/Cinema/CinemaProjector.cs) | Testa espaço e alterna os grupos temporais. | Interact / InteractWithGesture / SwitchEra / TrySwitchEra |
| [Scripts/Cinema/CinemaRun.cs](../Assets/Scripts/Cinema/CinemaRun.cs) | Coordena as condições e o estado em execução. | TryCollectFragment / TryCollectKey / TryBeginReading / TryEndReading |
| [Scripts/Cinema/CompartmentRelease.cs](../Assets/Scripts/Cinema/CompartmentRelease.cs) | Inicia o clipe e libera os filhos no evento de abertura. | Open / RevealContents / RevealFragment |
| [Scripts/Cinema/EraAmbience.cs](../Assets/Scripts/Cinema/EraAmbience.cs) | Cruza o áudio dos dois loops de época. | StartLoops / SetTarget / ApplyBlend |
| [Scripts/Cinema/EraAtmosphere.cs](../Assets/Scripts/Cinema/EraAtmosphere.cs) | Alterna luzes e partículas e ajusta a iluminação de operação. | Synchronize / OnEraChanged / ShowEra / ApplyFill |
| [Scripts/Cinema/EraCollisionCheck.cs](../Assets/Scripts/Cinema/EraCollisionCheck.cs) | Avalia os volumes da época candidata na posição da cápsula. | HasSpace / IsActiveInEra / OverlapsBox / OffsetFromBox |
| [Scripts/Cinema/EraFog.cs](../Assets/Scripts/Cinema/EraFog.cs) | Troca parâmetros de atmosfera e renderização. | Apply |
| [Scripts/Cinema/ExitZone.cs](../Assets/Scripts/Cinema/ExitZone.cs) | Encaminha o contato com a saída para a condição de vitória. | OnTriggerEnter |
| [Scripts/Cinema/FilmFragment.cs](../Assets/Scripts/Cinema/FilmFragment.cs) | Valida contato e solicita incremento da pontuação. | OnTriggerEnter / OnTriggerStay / TryCollect |
| [Scripts/Cinema/KeyPickup.cs](../Assets/Scripts/Cinema/KeyPickup.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | OnTriggerEnter |
| [Scripts/Cinema/PhaseOneProgress.cs](../Assets/Scripts/Cinema/PhaseOneProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordVictory |
| [Scripts/Cinema/ProjectionButton.cs](../Assets/Scripts/Cinema/ProjectionButton.cs) | Entrega o símbolo selecionado ao painel. | Interact / InteractWithGesture |
| [Scripts/Cinema/ProjectionLight.cs](../Assets/Scripts/Cinema/ProjectionLight.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | UpdateIntensity |
| [Scripts/Cinema/ProjectionPanel.cs](../Assets/Scripts/Cinema/ProjectionPanel.cs) | Confere a ordem dos botões e solicita restauração. | Submit / TrySubmit |
| [Scripts/Cinema/ProjectionPanelAudio.cs](../Assets/Scripts/Cinema/ProjectionPanelAudio.cs) | Aciona clipes conforme os eventos do sistema. | PlayAccepted / PlayRejected / Play |
| [Scripts/Cinema/ProjectorReelAnimation.cs](../Assets/Scripts/Cinema/ProjectorReelAnimation.cs) | Aciona o giro e regula trocas durante o clipe. | Spin |
| [Scripts/Cinema/StoryProps.cs](../Assets/Scripts/Cinema/StoryProps.cs) | Ativa os adereços da época atual pelo evento do projetor. | ShowEra |
| [Scripts/Cinema/TechnicalDoor.cs](../Assets/Scripts/Cinema/TechnicalDoor.cs) | Componente auxiliar de Cinema. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact / InteractWithGesture |

### Corredor

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Corredor/CorridorCase.cs](../Assets/Scripts/Corredor/CorridorCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / GuidanceFor |
| [Scripts/Corredor/CorridorMark.cs](../Assets/Scripts/Corredor/CorridorMark.cs) | Componente auxiliar de Corredor. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact / InteractWithGesture |
| [Scripts/Corredor/CorridorProgress.cs](../Assets/Scripts/Corredor/CorridorProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Corredor/CorridorRun.cs](../Assets/Scripts/Corredor/CorridorRun.cs) | Coordena as condições e o estado em execução. | CollectFlashlight / IsConfirmed / ConfirmMark / TryConfirmMark |
| [Scripts/Corredor/CorridorStation.cs](../Assets/Scripts/Corredor/CorridorStation.cs) | Traduz uma interação de estação em ação da fase. | Interact |

### Deposito

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Deposito/DepotCase.cs](../Assets/Scripts/Deposito/DepotCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / GuidanceFor |
| [Scripts/Deposito/DepotCrateBay.cs](../Assets/Scripts/Deposito/DepotCrateBay.cs) | Componente auxiliar de Deposito. Confira os vínculos de Inspector ou as chamadas abaixo. | ContainsCrateFrom / OnTriggerStay / OnTriggerExit / HasParkingSpace |
| [Scripts/Deposito/DepotProgress.cs](../Assets/Scripts/Deposito/DepotProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Deposito/DepotRun.cs](../Assets/Scripts/Deposito/DepotRun.cs) | Coordena as condições e o estado em execução. | Interact / InteractWithGesture / ShowDiagram / TryShowHint |
| [Scripts/Deposito/DepotStation.cs](../Assets/Scripts/Deposito/DepotStation.cs) | Traduz uma interação de estação em ação da fase. | Interact / InteractWithGesture |

### Manutencao

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Manutencao/MaintenanceCase.cs](../Assets/Scripts/Manutencao/MaintenanceCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / GuidanceFor |
| [Scripts/Manutencao/MaintenanceProgress.cs](../Assets/Scripts/Manutencao/MaintenanceProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Manutencao/MaintenanceRun.cs](../Assets/Scripts/Manutencao/MaintenanceRun.cs) | Coordena as condições e o estado em execução. | Interact / InteractWithGesture / ShowDiagram / TryShowHint |
| [Scripts/Manutencao/MaintenanceStation.cs](../Assets/Scripts/Manutencao/MaintenanceStation.cs) | Traduz uma interação de estação em ação da fase. | Interact / InteractWithGesture |

### Opcionais

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Opcionais/NpcRoutine.cs](../Assets/Scripts/Opcionais/NpcRoutine.cs) | Gira o modelo na direção de Lia ao aceitar a conversa. | TalkTo / Update |
| [Scripts/Opcionais/OptionalPanel.cs](../Assets/Scripts/Opcionais/OptionalPanel.cs) | Mostra as páginas de leitura e o painel do assento. | Connect / ShowReading / ShowSeat / SetVisible |
| [Scripts/Opcionais/OptionalReading.cs](../Assets/Scripts/Opcionais/OptionalReading.cs) | Componente auxiliar de Opcionais. Confira os vínculos de Inspector ou as chamadas abaixo. | PageAt / RecordDiscovery / Interact |
| [Scripts/Opcionais/OptionalSeat.cs](../Assets/Scripts/Opcionais/OptionalSeat.cs) | Define posição, olhos e saída da atividade sentada. | Interact |
| [Scripts/Opcionais/OptionalSwitch.cs](../Assets/Scripts/Opcionais/OptionalSwitch.cs) | Componente auxiliar de Opcionais. Confira os vínculos de Inspector ou as chamadas abaixo. | Interact / InteractWithGesture / Apply |
| [Scripts/Opcionais/OptionalTarget.cs](../Assets/Scripts/Opcionais/OptionalTarget.cs) | Vincula gatilho opcional à ação de mira. | Campos e ciclo de vida do componente |
| [Scripts/Opcionais/PlayerOptionalActions.cs](../Assets/Scripts/Opcionais/PlayerOptionalActions.cs) | Controla leitura, assento, foco e devolução do movimento. | Reset / Read / Sit / Advance |

### Player

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Player/FirstPersonController.cs](../Assets/Scripts/Player/FirstPersonController.cs) | Aplica deslocamento, câmera, salto e verificação de espaço ao levantar. | MovePlayer / OnControllerColliderHit / UpdateStance / SetHeight |
| [Scripts/Player/FootstepSurface.cs](../Assets/Scripts/Player/FootstepSurface.cs) | Associa o piso a um conjunto de sons. | Resolve |
| [Scripts/Player/InventoryControls.cs](../Assets/Scripts/Player/InventoryControls.cs) | Recebe comandos dos slots e do feixe. | Campos e ciclo de vida do componente |
| [Scripts/Player/InventoryItem.cs](../Assets/Scripts/Player/InventoryItem.cs) | Componente auxiliar de Player. Confira os vínculos de Inspector ou as chamadas abaixo. | Campos e ciclo de vida do componente |
| [Scripts/Player/LiaFlashlightGrip.cs](../Assets/Scripts/Player/LiaFlashlightGrip.cs) | Ajusta os ossos do braço direito para a lanterna e limita a origem do feixe junto à parede. | LateUpdate / TurnBone |
| [Scripts/Player/LiaGestures.cs](../Assets/Scripts/Player/LiaGestures.cs) | Liga alcance, pressão e coleta à camada de gestos de Lia. | Play / CollectItem / Cancel |
| [Scripts/Player/LiaContactPose.cs](../Assets/Scripts/Player/LiaContactPose.cs) | Resolve cotovelos, pulsos e contato da pose de empurrão. | BeginContact / LateUpdate / Solve |
| [Scripts/Player/LiaLocomotion.cs](../Assets/Scripts/Player/LiaLocomotion.cs) | Atualiza os parâmetros do Animator pelo movimento real da cápsula. | Update / FaceForward |
| [Scripts/Player/PlayerFlashlight.cs](../Assets/Scripts/Player/PlayerFlashlight.cs) | Equipa a ferramenta, controla a luz e testa alcance, cone e oclusão. | TryCollect / ApplyEquipped / Toggle / Illuminates |
| [Scripts/Player/PlayerInteraction.cs](../Assets/Scripts/Player/PlayerInteraction.cs) | Componente auxiliar de Player. Confira os vínculos de Inspector ou as chamadas abaixo. | Use / GetOptionalTarget / GetExtraTarget |
| [Scripts/Player/PlayerInventory.cs](../Assets/Scripts/Player/PlayerInventory.cs) | Guarda itens por ID e reserva o slot da lanterna. | GetItem / Contains / TryCollect / SelectSlot |
| [Scripts/Player/PlayerMovementAudio.cs](../Assets/Scripts/Player/PlayerMovementAudio.cs) | Aciona clipes conforme os eventos do sistema. | SurfaceAudio / PlayJump / PlayLanding |
| [Scripts/Player/PlayerRaycast.cs](../Assets/Scripts/Player/PlayerRaycast.cs) | Resolve o primeiro colisor sem usar o próprio jogador como alvo. | TryHit / BelongsToPlayer |
| [Scripts/Player/PushRigidbody.cs](../Assets/Scripts/Player/PushRigidbody.cs) | Aplica resposta horizontal ao corpo empurrável atingido pela cápsula. | ClearPushContact / BeginMove / OnControllerColliderHit |

### Progressao

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Progressao/AchievementCatalog.cs](../Assets/Scripts/Progressao/AchievementCatalog.cs) | Calcula e sincroniza o progresso do perfil. | SyncCampaign / SyncDiscoveries / RecordEvent / UpdateProgress |
| [Scripts/Progressao/AchievementDefinition.cs](../Assets/Scripts/Progressao/AchievementDefinition.cs) | Define ID, regra, alvo, ícone, texto e leitura em PlayerPrefs. | RecordProgress / TryUnlock |
| [Scripts/Progressao/PuzzleAchievementAttempt.cs](../Assets/Scripts/Progressao/PuzzleAchievementAttempt.cs) | Registra dica aberta e troca aceita na tentativa corrente. | Reset / OpenedHint / ChangedEra / Completed |
| [Scripts/Progressao/RelicPickup.cs](../Assets/Scripts/Progressao/RelicPickup.cs) | Registra a ficha de cortesia e remove a instância. | Interact / InteractWithGesture |
| [Scripts/Progressao/SecretArchive.cs](../Assets/Scripts/Progressao/SecretArchive.cs) | Enumera os itens de Coleção e agrega as descobertas por categoria. | Found |
| [Scripts/Progressao/SecretCache.cs](../Assets/Scripts/Progressao/SecretCache.cs) | Compara os três discos e libera conteúdo no evento final. | DigitAt / Rotate / Interact / InteractWithGesture |
| [Scripts/Progressao/SecretDefinition.cs](../Assets/Scripts/Progressao/SecretDefinition.cs) | Salva a descoberta por ID e lê a ficha legada. | Discover |
| [Scripts/Progressao/SecretDial.cs](../Assets/Scripts/Progressao/SecretDial.cs) | Roda um dígito e atualiza a indicação. | Interact / InteractWithGesture |
| [Scripts/Progressao/SecretPickup.cs](../Assets/Scripts/Progressao/SecretPickup.cs) | Valida a coleta, o feixe da lanterna quando exigido e a persistência. | Interact / InteractWithGesture |

### Saguao

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Saguao/ConcessionEquipment.cs](../Assets/Scripts/Saguao/ConcessionEquipment.cs) | Aciona o mecanismo opcional de um equipamento da Bomboniere. | Interact / InteractWithGesture |
| [Scripts/Saguao/LobbyCase.cs](../Assets/Scripts/Saguao/LobbyCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / GuidanceFor |
| [Scripts/Saguao/LobbyProgress.cs](../Assets/Scripts/Saguao/LobbyProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Saguao/LobbyRun.cs](../Assets/Scripts/Saguao/LobbyRun.cs) | Coordena as condições e o estado em execução. | Interact / ConsultPhoto / SelectConclusion / CloseDocument |
| [Scripts/Saguao/LobbyStation.cs](../Assets/Scripts/Saguao/LobbyStation.cs) | Traduz uma interação de estação em ação da fase. | Interact |

### Sala2

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/Sala2/ScreeningCase.cs](../Assets/Scripts/Sala2/ScreeningCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / GuidanceFor |
| [Scripts/Sala2/ScreeningProgress.cs](../Assets/Scripts/Sala2/ScreeningProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/Sala2/ScreeningProjection.cs](../Assets/Scripts/Sala2/ScreeningProjection.cs) | Componente auxiliar de Sala2. Confira os vínculos de Inspector ou as chamadas abaixo. | StepLens / StepFrame / Project / CompleteReveal |
| [Scripts/Sala2/ScreeningRun.cs](../Assets/Scripts/Sala2/ScreeningRun.cs) | Coordena as condições e o estado em execução. | Interact / InteractWithGesture / ConsultCue / CloseDocument |
| [Scripts/Sala2/ScreeningStation.cs](../Assets/Scripts/Sala2/ScreeningStation.cs) | Traduz uma interação de estação em ação da fase. | Interact / InteractWithGesture |

### UI

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/UI/AchievementsMenu.cs](../Assets/Scripts/UI/AchievementsMenu.cs) | Exibe as listas Conquistas e Coleção e a paginação. | Open / Close / ToggleCollection / Previous |
| [Scripts/UI/AchievementToast.cs](../Assets/Scripts/UI/AchievementToast.cs) | Enfileira e anima avisos desbloqueados. | Show / Play |
| [Scripts/UI/AdministrationHud.cs](../Assets/Scripts/UI/AdministrationHud.cs) | Apresenta objetivo, ações e estado do capítulo. | RestorePanelFocus / CurrentGoal / ToggleJournal / ShowHint |
| [Scripts/UI/ArchiveHud.cs](../Assets/Scripts/UI/ArchiveHud.cs) | Apresenta objetivo, ações e estado do capítulo. | RestorePanelFocus / NameAt / CurrentGoal / RevealNextHint |
| [Scripts/UI/AudioVolumeSettings.cs](../Assets/Scripts/UI/AudioVolumeSettings.cs) | Aplica níveis salvos aos canais expostos do mixer. | ApplyAndStore / Apply / ReadVolume / ToDecibels |
| [Scripts/UI/CabinOpening.cs](../Assets/Scripts/UI/CabinOpening.cs) | Toca a abertura e devolve câmera e entrada à fase. | ResetRequest / Request / TryPlay / HasReachedEnd |
| [Scripts/UI/CameraPostProcessingPreference.cs](../Assets/Scripts/UI/CameraPostProcessingPreference.cs) | Componente auxiliar de UI. Confira os vínculos de Inspector ou as chamadas abaixo. | Apply |
| [Scripts/UI/CinemaHud.cs](../Assets/Scripts/UI/CinemaHud.cs) | Apresenta objetivo, ações e estado do capítulo. | BelowStandingClearance / ProjectionStatus / CurrentGoal |
| [Scripts/UI/CinemaReadingPanel.cs](../Assets/Scripts/UI/CinemaReadingPanel.cs) | Componente auxiliar de UI. Confira os vínculos de Inspector ou as chamadas abaixo. | ShowOpening / ShowClue / Close / RevealNextHint |
| [Scripts/UI/CorridorHud.cs](../Assets/Scripts/UI/CorridorHud.cs) | Apresenta objetivo, ações e estado do capítulo. | ShowDocument / RevealNextHint / CloseHint / CurrentGoal |
| [Scripts/UI/DepotHud.cs](../Assets/Scripts/UI/DepotHud.cs) | Apresenta objetivo, ações e estado do capítulo. | ShowDocument / RevealNextHint / CloseHint / CurrentGoal |
| [Scripts/UI/DisplaySettings.cs](../Assets/Scripts/UI/DisplaySettings.cs) | Salva e aplica resolução e modo de tela. | ResolutionAt / NextResolution / AvailableMode / TryApplyAndStore |
| [Scripts/UI/DisplaySettingsMenu.cs](../Assets/Scripts/UI/DisplaySettingsMenu.cs) | Controla um painel e sua navegação. | Back / NextResolution / ToggleMode / ToggleQuality |
| [Scripts/UI/EraTransition.cs](../Assets/Scripts/UI/EraTransition.cs) | Componente auxiliar de UI. Confira os vínculos de Inspector ou as chamadas abaixo. | ShowEra / Hide |
| [Scripts/UI/FinaleHud.cs](../Assets/Scripts/UI/FinaleHud.cs) | Apresenta objetivo, ações e estado do capítulo. | RestorePanelFocus / CurrentGoal / RevealNextHint / ShowView |
| [Scripts/UI/GameGraphicsSettings.cs](../Assets/Scripts/UI/GameGraphicsSettings.cs) | Aplica e guarda o preset e a preferência de pós-processamento. | ApplyAtStartup / ApplyAndStore / ApplyQuality |
| [Scripts/UI/InventoryHud.cs](../Assets/Scripts/UI/InventoryHud.cs) | Apresenta objetivo, ações e estado do capítulo. | Refresh |
| [Scripts/UI/LobbyHud.cs](../Assets/Scripts/UI/LobbyHud.cs) | Apresenta objetivo, ações e estado do capítulo. | RestorePanelFocus / CurrentGoal / ShowHint / RevealNextHint |
| [Scripts/UI/MainMenuCredits.cs](../Assets/Scripts/UI/MainMenuCredits.cs) | Componente auxiliar de UI. Confira os vínculos de Inspector ou as chamadas abaixo. | Open / Close |
| [Scripts/UI/MainMenuPhases.cs](../Assets/Scripts/UI/MainMenuPhases.cs) | Componente auxiliar de UI. Confira os vínculos de Inspector ou as chamadas abaixo. | Open / Close |
| [Scripts/UI/MainMenuSettings.cs](../Assets/Scripts/UI/MainMenuSettings.cs) | Aplica configurações e preferências. | Open / Close |
| [Scripts/UI/MaintenanceHud.cs](../Assets/Scripts/UI/MaintenanceHud.cs) | Apresenta objetivo, ações e estado do capítulo. | CircuitStatus / ShowDocument / RevealNextHint / CloseHint |
| [Scripts/UI/MemoryArchive.cs](../Assets/Scripts/UI/MemoryArchive.cs) | Mostra as memórias gravadas e navega pelas páginas. | Open / Close / PreviousPage / NextPage |
| [Scripts/UI/NewGameMenu.cs](../Assets/Scripts/UI/NewGameMenu.cs) | Abre confirmação e inicia a nova campanha. | Open / Cancel / Confirm |
| [Scripts/UI/PauseMenu.cs](../Assets/Scripts/UI/PauseMenu.cs) | Suspende a atividade e confirma a saída para o menu. | ResetState / CurrentFirstSelection / Pause / OpenSettings |
| [Scripts/UI/PuzzleHintProgress.cs](../Assets/Scripts/UI/PuzzleHintProgress.cs) | Abre e avança a ajuda contextual por situação. | Open / Close / RevealNext |
| [Scripts/UI/SceneFlow.cs](../Assets/Scripts/UI/SceneFlow.cs) | Seleciona, carrega e recarrega capítulos e menu. | StartNewCampaign / ContinueCampaign / ConfigureContinueCampaign / CurrentPhaseIndex |
| [Scripts/UI/ScreeningHud.cs](../Assets/Scripts/UI/ScreeningHud.cs) | Apresenta objetivo, ações e estado do capítulo. | ShowDocument / RevealNextHint / CloseHint / CurrentGoal |
| [Scripts/UI/TicketOfficeHud.cs](../Assets/Scripts/UI/TicketOfficeHud.cs) | Apresenta objetivo, ações e estado do capítulo. | ShowDocument / RevealNextHint / CloseHint / Notes |

### UltimaSessao

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Scripts/UltimaSessao/FinaleCase.cs](../Assets/Scripts/UltimaSessao/FinaleCase.cs) | Guarda o conteúdo e os parâmetros editáveis desta investigação. | HintAt / ShotAt / MatchesMask / GuidanceFor |
| [Scripts/UltimaSessao/FinaleProgress.cs](../Assets/Scripts/UltimaSessao/FinaleProgress.cs) | Lê, grava ou reinicia o registro desta parte no perfil. | RecordDiscovery |
| [Scripts/UltimaSessao/FinaleRun.cs](../Assets/Scripts/UltimaSessao/FinaleRun.cs) | Coordena as condições e o estado em execução. | Interact / InteractWithGesture / ConsultCue / CloseDocument |
| [Scripts/UltimaSessao/FinaleScreening.cs](../Assets/Scripts/UltimaSessao/FinaleScreening.cs) | Executa a exibição, som e estados visuais da sala. | Begin / Skip / Finish / HideSkip |
| [Scripts/UltimaSessao/FinaleStation.cs](../Assets/Scripts/UltimaSessao/FinaleStation.cs) | Traduz uma interação de estação em ação da fase. | Interact / InteractWithGesture |

### Editor

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [Editor/BlenderProofValidator.cs](../Assets/Editor/BlenderProofValidator.cs) | Confere o modelo importado e os clipes da alavanca de prova. | Validate / CheckModel / Require |
| [Editor/CabineCirculationCheck.cs](../Assets/Editor/CabineCirculationCheck.cs) | Conferência de volumes, passagem, portas e percurso do carrinho. | CanRun / Run / Check / SampleOpen |
| [Editor/CabinePilotoRenderTest.cs](../Assets/Editor/CabinePilotoRenderTest.cs) | Componente auxiliar de Editor. Confira os vínculos de Inspector ou as chamadas abaixo. | Run / Capture |
| [Editor/MontarCabinePiloto.cs](../Assets/Editor/MontarCabinePiloto.cs) | Abre a comparação visual e alterna seus conjuntos no Editor. | CanOpen / Open / CanSwitch / TestRendering |

### TutorialInfo

| Arquivo em Assets | Responsabilidade | Entradas para leitura |
|---|---|---|
| [TutorialInfo/Editor/ReadmeEditor.cs](../Assets/TutorialInfo/Editor/ReadmeEditor.cs) | Informações e comportamento de Editor do modelo Universal 3D. | Campos e ciclo de vida do componente |
| [TutorialInfo/Readme.cs](../Assets/TutorialInfo/Readme.cs) | Informações e comportamento de Editor do modelo Universal 3D. | Campos e ciclo de vida do componente |

## Apêndice B — Histórico de mudanças

O histórico lista os commits de implementação até a entrada da base v1.142. A v1.143 registra a organização em Assets, os nomes oficiais das cenas, as hierarquias e a marca. A v1.144 registra a nova ala de inspeção, a correção de NPCs e de Lia, a montagem de elementos de leitura e a ampliação destes documentos. [Validação da revisão de jogo](../Docs/VALIDACAO_PLAYTEST_V1_144.md)

| Data | Commit | Mudança registrada |
|---|---|---|
| 12/11/2026 | [b386b76](https://github.com/oigorfilipi/Tha_Last_Section/commit/b386b76) | [Jogabilidade] Criado o protótipo 3D com troca de rolos - v0.1 |
| 12/11/2026 | [cd03057](https://github.com/oigorfilipi/Tha_Last_Section/commit/cd03057) | [Jogabilidade] Integrado o fluxo de partida do cinema - v0.2 |
| 12/11/2026 | [0aa5b65](https://github.com/oigorfilipi/Tha_Last_Section/commit/0aa5b65) | [Correção] Restaurados os textos da interface - v0.2.1 |
| 12/11/2026 | [da32fd2](https://github.com/oigorfilipi/Tha_Last_Section/commit/da32fd2) | [Jogabilidade] Concluído o percurso da chave e do corredor técnico - v0.3 |
| 12/11/2026 | [7971759](https://github.com/oigorfilipi/Tha_Last_Section/commit/7971759) | [Entrega] Preparada a primeira versão oficial - v1.0 |
| 12/11/2026 | [f3922f1](https://github.com/oigorfilipi/Tha_Last_Section/commit/f3922f1) | [Jogabilidade] Adicionados a abertura narrativa e o programa da sessão - v1.1 |
| 12/11/2026 | [402d043](https://github.com/oigorfilipi/Tha_Last_Section/commit/402d043) | [Jogabilidade] Implementado o puzzle do painel de projeção - v1.2 |
| 12/11/2026 | [f9d12c2](https://github.com/oigorfilipi/Tha_Last_Section/commit/f9d12c2) | [Correção] Ajustados movimento e coleta do fragmento final - v1.2.1 |
| 12/11/2026 | [b4398ba](https://github.com/oigorfilipi/Tha_Last_Section/commit/b4398ba) | [Jogabilidade] Concluído o ciclo da cabine com memória e progresso salvo - v1.3 |
| 12/11/2026 | [3e327af](https://github.com/oigorfilipi/Tha_Last_Section/commit/3e327af) | [Jogabilidade] Implementada a investigação da bilheteria - v1.4 |
| 12/11/2026 | [bc03a07](https://github.com/oigorfilipi/Tha_Last_Section/commit/bc03a07) | [Jogabilidade] Implementada a fase da manutenção - v1.5 |
| 12/11/2026 | [7a21f52](https://github.com/oigorfilipi/Tha_Last_Section/commit/7a21f52) | [Jogabilidade] Implementada a fase do depósito - v1.6 |
| 12/11/2026 | [65385dd](https://github.com/oigorfilipi/Tha_Last_Section/commit/65385dd) | [Jogabilidade] Implementada a fase do corredor de serviço - v1.7 |
| 12/11/2026 | [00ecbe6](https://github.com/oigorfilipi/Tha_Last_Section/commit/00ecbe6) | [Jogabilidade] Implementada a projeção da Sala 2 - v1.8 |
| 12/11/2026 | [8f2b8f7](https://github.com/oigorfilipi/Tha_Last_Section/commit/8f2b8f7) | [Jogabilidade] Implementada a investigação do Saguão - v1.9 |
| 12/11/2026 | [85e56b7](https://github.com/oigorfilipi/Tha_Last_Section/commit/85e56b7) | [Jogabilidade] Implementada a investigação da Administração - v1.10 |
| 12/11/2026 | [4470a94](https://github.com/oigorfilipi/Tha_Last_Section/commit/4470a94) | [Jogabilidade] Implementada a investigação do Arquivo Fechado - v1.11 |
| 13/11/2026 | [a3600fa](https://github.com/oigorfilipi/Tha_Last_Section/commit/a3600fa) | [Jogabilidade] Implementada a fase A Última Sessão - v1.12 |
| 13/11/2026 | [4fd17de](https://github.com/oigorfilipi/Tha_Last_Section/commit/4fd17de) | [Correção] Revisada a campanha e corrigida a navegação de Memórias - v1.12.1 |
| 13/11/2026 | [ec8b639](https://github.com/oigorfilipi/Tha_Last_Section/commit/ec8b639) | [Interface] Animada a transição entre Passado e Presente - v1.13 |
| 13/11/2026 | [ab37681](https://github.com/oigorfilipi/Tha_Last_Section/commit/ab37681) | [Arte] Diferenciada a iluminação de Passado e Presente - v1.14 |
| 13/11/2026 | [88579be](https://github.com/oigorfilipi/Tha_Last_Section/commit/88579be) | [Arte] Adicionadas vinheta, bloom e névoa por época - v1.15 |
| 13/11/2026 | [af081d3](https://github.com/oigorfilipi/Tha_Last_Section/commit/af081d3) | [Animação] Animados os rolos do projetor temporal - v1.16 |
| 13/11/2026 | [6db2889](https://github.com/oigorfilipi/Tha_Last_Section/commit/6db2889) | [Animação] Animada a revelação do fotograma da Sala 2 - v1.17 |
| 13/11/2026 | [583deed](https://github.com/oigorfilipi/Tha_Last_Section/commit/583deed) | [Animação] Animada a entrada da projeção final - v1.18 |
| 13/11/2026 | [c16a497](https://github.com/oigorfilipi/Tha_Last_Section/commit/c16a497) | [Interface] Adicionado o menu de pausa nas dez fases - v1.19 |
| 13/11/2026 | [75b2d61](https://github.com/oigorfilipi/Tha_Last_Section/commit/75b2d61) | [Interface] Adicionadas configurações de resolução e exibição - v1.20 |
| 13/11/2026 | [53e257d](https://github.com/oigorfilipi/Tha_Last_Section/commit/53e257d) | [Interface] Adicionadas opções de qualidade gráfica e pós-processamento - v1.21 |
| 13/11/2026 | [5f2a4f2](https://github.com/oigorfilipi/Tha_Last_Section/commit/5f2a4f2) | [Áudio] Adicionados controles de volume no menu de pausa - v1.22 |
| 13/11/2026 | [4d28448](https://github.com/oigorfilipi/Tha_Last_Section/commit/4d28448) | [Interface] Adicionadas configurações ao menu principal - v1.23 |
| 13/11/2026 | [f7dc1e3](https://github.com/oigorfilipi/Tha_Last_Section/commit/f7dc1e3) | [Interface] Adicionado o botão Continuar ao menu principal - v1.24 |
| 13/11/2026 | [61e4f4e](https://github.com/oigorfilipi/Tha_Last_Section/commit/61e4f4e) | [Interface] Adicionado Novo Jogo com confirmação - v1.25 |
| 13/11/2026 | [a9271e2](https://github.com/oigorfilipi/Tha_Last_Section/commit/a9271e2) | [Interface] Adicionados Créditos e Sair ao menu principal - v1.26 |
| 13/11/2026 | [77319f5](https://github.com/oigorfilipi/Tha_Last_Section/commit/77319f5) | [Narrativa] Adicionada abertura animada do Cine Aurora - v1.27 |
| 13/11/2026 | [3942b86](https://github.com/oigorfilipi/Tha_Last_Section/commit/3942b86) | [Áudio] Adicionadas ambiências para Passado e Presente - v1.28 |
| 15/11/2026 | [e0a2445](https://github.com/oigorfilipi/Tha_Last_Section/commit/e0a2445) | [Áudio] Sincronizados os sons da porta técnica e das grades - v1.29 |
| 15/11/2026 | [5d54a89](https://github.com/oigorfilipi/Tha_Last_Section/commit/5d54a89) | [Áudio] Adicionados sons de passos para a movimentação de Lia - v1.30 |
| 15/11/2026 | [db98c39](https://github.com/oigorfilipi/Tha_Last_Section/commit/db98c39) | [Áudio] Adicionados sons de salto e aterrissagem - v1.31 |
| 15/11/2026 | [fe21101](https://github.com/oigorfilipi/Tha_Last_Section/commit/fe21101) | [Áudio] Adicionados sons de coleta na Cabine - v1.32 |
| 15/11/2026 | [552bb56](https://github.com/oigorfilipi/Tha_Last_Section/commit/552bb56) | [Áudio] Adicionados sons de acerto e erro ao painel da Cabine - v1.33 |
| 15/11/2026 | [b0e688c](https://github.com/oigorfilipi/Tha_Last_Section/commit/b0e688c) | [Áudio] Adicionados sons de vitória e derrota na Cabine - v1.34 |
| 15/11/2026 | [92dad79](https://github.com/oigorfilipi/Tha_Last_Section/commit/92dad79) | [Testes] Revisado o fluxo do menu até a Bilheteria - v1.35 |
| 15/11/2026 | [686d067](https://github.com/oigorfilipi/Tha_Last_Section/commit/686d067) | [Testes] Revisada a progressão da Bilheteria à Sala 2 - v1.36 |
| 15/11/2026 | [737b00e](https://github.com/oigorfilipi/Tha_Last_Section/commit/737b00e) | [Testes] Revisadas as cinco últimas fases e o fim da campanha - v1.37 |
| 15/11/2026 | [098c42d](https://github.com/oigorfilipi/Tha_Last_Section/commit/098c42d) | [Correção] Corrigido o empurrão do carrinho e das caixas - v1.37.1 |
| 17/11/2026 | [0bd7360](https://github.com/oigorfilipi/Tha_Last_Section/commit/0bd7360) | [Documentação] Registrada a auditoria e o plano de revisão - v1.38 |
| 17/11/2026 | [519d9b6](https://github.com/oigorfilipi/Tha_Last_Section/commit/519d9b6) | [Testes] Registrada a validação inicial da etapa 2A - v1.39 |
| 17/11/2026 | [07a99e3](https://github.com/oigorfilipi/Tha_Last_Section/commit/07a99e3) | [Correção] Protegida a troca de época contra colisões - v1.40 |
| 17/11/2026 | [15472cc](https://github.com/oigorfilipi/Tha_Last_Section/commit/15472cc) | [Correção] Sincronizados os mecanismos e identificadas as vagas - v1.41 |
| 17/11/2026 | [286e5bd](https://github.com/oigorfilipi/Tha_Last_Section/commit/286e5bd) | [Correção] Unificados os desbloqueios e a retomada da campanha - v1.42 |
| 17/11/2026 | [a649a0b](https://github.com/oigorfilipi/Tha_Last_Section/commit/a649a0b) | [Jogabilidade] Adicionado avanço direto entre fases - v1.43 |
| 17/11/2026 | [aec06d8](https://github.com/oigorfilipi/Tha_Last_Section/commit/aec06d8) | [Correção] Atualizados os objetivos de coleta da Cabine - v1.44 |
| 17/11/2026 | [e0aaeac](https://github.com/oigorfilipi/Tha_Last_Section/commit/e0aaeac) | [Correção] Corrigidos os avisos das gavetas da Bilheteria - v1.45 |
| 17/11/2026 | [27014ff](https://github.com/oigorfilipi/Tha_Last_Section/commit/27014ff) | [Correção] Sincronizado o registro da Manutenção com a abertura da tampa - v1.46 |
| 17/11/2026 | [db914ff](https://github.com/oigorfilipi/Tha_Last_Section/commit/db914ff) | [Correção] Protegido o encaixe das caixas do Depósito - v1.47 |
| 17/11/2026 | [7090df0](https://github.com/oigorfilipi/Tha_Last_Section/commit/7090df0) | [Correção] Esclarecido o registro das marcas no Corredor de Serviço - v1.48 |
| 17/11/2026 | [04d6a57](https://github.com/oigorfilipi/Tha_Last_Section/commit/04d6a57) | [Correção] Sincronizada a leitura do fotograma na Sala 2 - v1.49 |
| 17/11/2026 | [4af83cc](https://github.com/oigorfilipi/Tha_Last_Section/commit/4af83cc) | [Correção] Habilitada a navegação por teclado no Saguão - v1.50 |
| 17/11/2026 | [01539ab](https://github.com/oigorfilipi/Tha_Last_Section/commit/01539ab) | [Correção] Ajustados o quadro e a gaveta da Administração - v1.51 |
| 17/11/2026 | [dd629b4](https://github.com/oigorfilipi/Tha_Last_Section/commit/dd629b4) | [Correção] Sincronizada a coleta do rolo B no Arquivo Fechado - v1.52 |
| 17/11/2026 | [80d3392](https://github.com/oigorfilipi/Tha_Last_Section/commit/80d3392) | [Correção] Habilitada a navegação no epílogo de A Última Sessão - v1.53 |
| 18/11/2026 | [7012f7f](https://github.com/oigorfilipi/Tha_Last_Section/commit/7012f7f) | [Correção] Removidas referências órfãs da URP - v1.54 |
| 18/11/2026 | [8f78943](https://github.com/oigorfilipi/Tha_Last_Section/commit/8f78943) | [Mapa] Revisada a chegada e a área técnica da Cabine - v1.55 |
| 18/11/2026 | [6f86753](https://github.com/oigorfilipi/Tha_Last_Section/commit/6f86753) | [Mapa] Revisadas a fila e a área do arquivo da Bilheteria - v1.56 |
| 18/11/2026 | [d4e7fd1](https://github.com/oigorfilipi/Tha_Last_Section/commit/d4e7fd1) | [Mapa] Revisada a ligação de serviço da Manutenção - v1.57 |
| 18/11/2026 | [5502e8c](https://github.com/oigorfilipi/Tha_Last_Section/commit/5502e8c) | [Mapa] Revisadas as áreas de manobra e a passagem do Depósito - v1.58 |
| 18/11/2026 | [422d8cf](https://github.com/oigorfilipi/Tha_Last_Section/commit/422d8cf) | [Mapa] Revisados o posto de vigia e a saída lateral do Corredor de Serviço - v1.59 |
| 18/11/2026 | [6fb6c80](https://github.com/oigorfilipi/Tha_Last_Section/commit/6fb6c80) | [Mapa] Revisados o console e a área de observação da Sala 2 - v1.60 |
| 18/11/2026 | [99b7167](https://github.com/oigorfilipi/Tha_Last_Section/commit/99b7167) | [Mapa] Revisados a recepção e o percurso das pistas no Saguão - v1.61 |
| 18/11/2026 | [667fb45](https://github.com/oigorfilipi/Tha_Last_Section/commit/667fb45) | [Mapa] Revisados a consulta e o acesso ao protocolo na Administração - v1.62 |
| 18/11/2026 | [7951e2b](https://github.com/oigorfilipi/Tha_Last_Section/commit/7951e2b) | [Mapa] Revisados o catálogo e o acesso ao rolo B no Arquivo Fechado - v1.63 |
| 18/11/2026 | [778087e](https://github.com/oigorfilipi/Tha_Last_Section/commit/778087e) | [Mapa] Revisadas a entrada e a projeção de A Última Sessão - v1.64 |
| 18/11/2026 | [298103f](https://github.com/oigorfilipi/Tha_Last_Section/commit/298103f) | [Visual] Implementada a prova de cel shading na Cabine - v1.65 |
| 18/11/2026 | [04a849d](https://github.com/oigorfilipi/Tha_Last_Section/commit/04a849d) | [Visual] Criado o kit low-poly do Cine Aurora - v1.66 |
| 19/11/2026 | [8950017](https://github.com/oigorfilipi/Tha_Last_Section/commit/8950017) | [Visual] Integrado o kit low-poly à Cabine - v1.67 |
| 19/11/2026 | [d07cee2](https://github.com/oigorfilipi/Tha_Last_Section/commit/d07cee2) | [Visual] Integrado o kit low-poly à Bilheteria - v1.68 |
| 19/11/2026 | [c9f7637](https://github.com/oigorfilipi/Tha_Last_Section/commit/c9f7637) | [Visual] Integrado o kit low-poly à Manutenção - v1.69 |
| 19/11/2026 | [7383ea8](https://github.com/oigorfilipi/Tha_Last_Section/commit/7383ea8) | [Visual] Integrado o kit low-poly ao Depósito - v1.70 |
| 19/11/2026 | [16ddf55](https://github.com/oigorfilipi/Tha_Last_Section/commit/16ddf55) | [Visual] Integrado o kit low-poly ao Corredor de Serviço - v1.71 |
| 19/11/2026 | [7598990](https://github.com/oigorfilipi/Tha_Last_Section/commit/7598990) | [Visual] Integrado o kit low-poly à Sala 2 - v1.72 |
| 19/11/2026 | [8428907](https://github.com/oigorfilipi/Tha_Last_Section/commit/8428907) | [Visual] Integrado o kit low-poly ao Saguão - v1.73 |
| 19/11/2026 | [01f73ac](https://github.com/oigorfilipi/Tha_Last_Section/commit/01f73ac) | [Visual] Integrado o kit low-poly à Administração - v1.74 |
| 19/11/2026 | [61cb841](https://github.com/oigorfilipi/Tha_Last_Section/commit/61cb841) | [Visual] Integrado o kit low-poly ao Arquivo Fechado - v1.75 |
| 19/11/2026 | [e3c6bf2](https://github.com/oigorfilipi/Tha_Last_Section/commit/e3c6bf2) | [Visual] Integrado o kit low-poly a A Última Sessão - v1.76 |
| 23/11/2026 | [9a1a227](https://github.com/oigorfilipi/Tha_Last_Section/commit/9a1a227) | [Correção] Reduzido o atrito do carrinho da Cabine - v1.76.1 |
| 23/11/2026 | [905793f](https://github.com/oigorfilipi/Tha_Last_Section/commit/905793f) | [Testes] Registrados o ensaio da campanha e o roteiro de apresentação - v1.77 |
| 23/11/2026 | [2476712](https://github.com/oigorfilipi/Tha_Last_Section/commit/2476712) | [Testes] Documentado o ensaio de Novo Jogo e Continuar - v1.78 |
| 23/11/2026 | [c437811](https://github.com/oigorfilipi/Tha_Last_Section/commit/c437811) | [Testes] Conferidos áudio e interface da Cabine - v1.79 |
| 23/11/2026 | [92a4367](https://github.com/oigorfilipi/Tha_Last_Section/commit/92a4367) | [Planejamento] Registrada a revisão visual e de interface - v1.80 |
| 23/11/2026 | [726c7e4](https://github.com/oigorfilipi/Tha_Last_Section/commit/726c7e4) | [Planejamento] Preparada a reestruturação geral do projeto - v1.81 |
| 23/11/2026 | [3101a21](https://github.com/oigorfilipi/Tha_Last_Section/commit/3101a21) | [Auditoria] Mapeadas a estrutura e as animações - v1.82 |
| 23/11/2026 | [5ba625f](https://github.com/oigorfilipi/Tha_Last_Section/commit/5ba625f) | [Arte] Criada a prova de integração Blender e Unity - v1.83 |
| 23/11/2026 | [afd9b0b](https://github.com/oigorfilipi/Tha_Last_Section/commit/afd9b0b) | [Testes] Confirmada a importação da alavanca no Unity - v1.84 |
| 23/11/2026 | [944b0b4](https://github.com/oigorfilipi/Tha_Last_Section/commit/944b0b4) | [Correção] Sincronizada a leitura com a gaveta da Bilheteria - v1.85 |
| 23/11/2026 | [850f816](https://github.com/oigorfilipi/Tha_Last_Section/commit/850f816) | [Correção] Adicionadas reposição e mira ampliada ao carrinho - v1.86 |
| 23/11/2026 | [da7b52c](https://github.com/oigorfilipi/Tha_Last_Section/commit/da7b52c) | [Correção] Ajustados o agachamento e a câmera da personagem - v1.87 |
| 23/11/2026 | [c3baa1d](https://github.com/oigorfilipi/Tha_Last_Section/commit/c3baa1d) | [Jogabilidade] Adicionado inventário persistente com lanterna - v1.88 |
| 23/11/2026 | [cfbe419](https://github.com/oigorfilipi/Tha_Last_Section/commit/cfbe419) | [Correção] Ajustada a disponibilidade e o comando de guardar a lanterna - v1.88.1 |
| 24/11/2026 | [6237211](https://github.com/oigorfilipi/Tha_Last_Section/commit/6237211) | [Arte] Adicionada a Cabine piloto em Passado e Presente - v1.89 |
| 24/11/2026 | [d99f759](https://github.com/oigorfilipi/Tha_Last_Section/commit/d99f759) | [Testes] Validada a circulação da Cabine jogável - v1.90 |
| 24/11/2026 | [2e74a98](https://github.com/oigorfilipi/Tha_Last_Section/commit/2e74a98) | [Mapa] Integrada a Cabine ampliada à campanha - v1.91 |
| 24/11/2026 | [048b955](https://github.com/oigorfilipi/Tha_Last_Section/commit/048b955) | [Mapa] Ampliado o Saguão e planejada a Bomboniere - v1.92 |
| 24/11/2026 | [4e536b9](https://github.com/oigorfilipi/Tha_Last_Section/commit/4e536b9) | [Mapa] Aberta a Bomboniere no Saguão - v1.93 |
| 24/11/2026 | [650f0ce](https://github.com/oigorfilipi/Tha_Last_Section/commit/650f0ce) | [Mapa] Ampliada a Bilheteria do Cine Aurora - v1.94 |
| 24/11/2026 | [b93bde9](https://github.com/oigorfilipi/Tha_Last_Section/commit/b93bde9) | [Mapa] Ampliada a Manutenção do Cine Aurora - v1.95 |
| 24/11/2026 | [82e3e02](https://github.com/oigorfilipi/Tha_Last_Section/commit/82e3e02) | [Mapa] Ampliado o Depósito do Cine Aurora - v1.96 |
| 24/11/2026 | [8c89e43](https://github.com/oigorfilipi/Tha_Last_Section/commit/8c89e43) | [Mapa] Ampliado o Corredor de Serviço do Cine Aurora - v1.97 |
| 24/11/2026 | [c6d2df2](https://github.com/oigorfilipi/Tha_Last_Section/commit/c6d2df2) | [Mapa] Ampliada a Sala 2 do Cine Aurora - v1.98 |
| 24/11/2026 | [8a3103c](https://github.com/oigorfilipi/Tha_Last_Section/commit/8a3103c) | [Mapa] Ampliada a Administração do Cine Aurora - v1.99 |
| 24/11/2026 | [4222820](https://github.com/oigorfilipi/Tha_Last_Section/commit/4222820) | [Mapa] Ampliado o Arquivo Fechado do Cine Aurora - v1.100 |
| 25/11/2026 | [5151c8a](https://github.com/oigorfilipi/Tha_Last_Section/commit/5151c8a) | [Mapa] Ampliada A Última Sessão do Cine Aurora - v1.101 |
| 25/11/2026 | [0f334ad](https://github.com/oigorfilipi/Tha_Last_Section/commit/0f334ad) | [Puzzle] Revisadas as pistas e adicionadas dicas à Cabine - v1.102 |
| 26/11/2026 | [b46920f](https://github.com/oigorfilipi/Tha_Last_Section/commit/b46920f) | [Puzzle] Revisadas as pistas e adicionadas dicas à Bilheteria - v1.103 |
| 26/11/2026 | [5f86de5](https://github.com/oigorfilipi/Tha_Last_Section/commit/5f86de5) | [Puzzle] Revisadas as pistas e adicionadas dicas à Manutenção - v1.104 |
| 26/11/2026 | [21a19db](https://github.com/oigorfilipi/Tha_Last_Section/commit/21a19db) | [Puzzle] Revisadas as pistas e adicionadas dicas ao Depósito - v1.105 |
| 26/11/2026 | [2751493](https://github.com/oigorfilipi/Tha_Last_Section/commit/2751493) | [Puzzle] Revisadas as pistas e adicionadas dicas ao Corredor de Serviço - v1.106 |
| 26/11/2026 | [c39df44](https://github.com/oigorfilipi/Tha_Last_Section/commit/c39df44) | [Puzzle] Revisadas as pistas e adicionadas dicas à Sala 2 - v1.107 |
| 26/11/2026 | [37a7268](https://github.com/oigorfilipi/Tha_Last_Section/commit/37a7268) | [Puzzle] Ampliada a comparação e adicionadas dicas ao Saguão - v1.108 |
| 26/11/2026 | [7f6b6f0](https://github.com/oigorfilipi/Tha_Last_Section/commit/7f6b6f0) | [Puzzle] Revisadas a cronologia e as dicas da Administração - v1.109 |
| 26/11/2026 | [453a1e8](https://github.com/oigorfilipi/Tha_Last_Section/commit/453a1e8) | [Puzzle] Revisadas as pistas e adicionadas dicas ao Arquivo Fechado - v1.110 |
| 26/11/2026 | [6548b49](https://github.com/oigorfilipi/Tha_Last_Section/commit/6548b49) | [Puzzle] Revisadas a projeção e as dicas de A Última Sessão - v1.111 |
| 26/11/2026 | [2bed5bc](https://github.com/oigorfilipi/Tha_Last_Section/commit/2bed5bc) | [Teste] Validada a progressão das dez fases da campanha - v1.112 |
| 26/11/2026 | [a6f7c64](https://github.com/oigorfilipi/Tha_Last_Section/commit/a6f7c64) | [Arte] Integrados o modelo e o rig de Lia - v1.113 |
| 26/11/2026 | [3c03a24](https://github.com/oigorfilipi/Tha_Last_Section/commit/3c03a24) | [Animação] Integrada a locomoção de Lia - v1.114 |
| 26/11/2026 | [95c9bc3](https://github.com/oigorfilipi/Tha_Last_Section/commit/95c9bc3) | [Animação] Integrados os gestos e a lanterna de Lia - v1.115 |
| 27/11/2026 | [4a28bf9](https://github.com/oigorfilipi/Tha_Last_Section/commit/4a28bf9) | [Arte] Remodelada e animada a testemunha Marta - v1.116 |
| 27/11/2026 | [e57a32f](https://github.com/oigorfilipi/Tha_Last_Section/commit/e57a32f) | [Animação] Revisadas a porta técnica e a grade da Cabine - v1.117 |
| 27/11/2026 | [74ddb5f](https://github.com/oigorfilipi/Tha_Last_Section/commit/74ddb5f) | [Animação] Revisadas as gavetas da Bilheteria - v1.118 |
| 27/11/2026 | [f6e1e04](https://github.com/oigorfilipi/Tha_Last_Section/commit/f6e1e04) | [Animação] Revisada a gaveta da Administração - v1.119 |
| 27/11/2026 | [87f85ce](https://github.com/oigorfilipi/Tha_Last_Section/commit/87f85ce) | [Animação] Revisados os rolos do projetor temporal - v1.120 |
| 27/11/2026 | [c101084](https://github.com/oigorfilipi/Tha_Last_Section/commit/c101084) | [Animação] Revisado o obturador da Sala 2 - v1.121 |
| 28/11/2026 | [9fddb9a](https://github.com/oigorfilipi/Tha_Last_Section/commit/9fddb9a) | [Animação] Revisada a tampa do rolo B em Arquivo Fechado - v1.122 |
| 28/11/2026 | [9add60b](https://github.com/oigorfilipi/Tha_Last_Section/commit/9add60b) | [Animação] Revisada a tampa do registro da Manutenção - v1.123 |
| 30/11/2026 | [fcec5c6](https://github.com/oigorfilipi/Tha_Last_Section/commit/fcec5c6) | [Entrega] Cabine, projeção final e pacote Windows - v1.124 |
| 30/11/2026 | [5a5e248](https://github.com/oigorfilipi/Tha_Last_Section/commit/5a5e248) | [Interface] Menu, seleção de fases e HUD da Cabine - v1.125 |
| 30/11/2026 | [cb9f599](https://github.com/oigorfilipi/Tha_Last_Section/commit/cb9f599) | [Interface] Leitura, pausa e resultado - v1.126 |
| 30/11/2026 | [17ee16b](https://github.com/oigorfilipi/Tha_Last_Section/commit/17ee16b) | [Interface] HUDs, documentos e resultados da campanha - v1.127 |
| 30/11/2026 | [21674c1](https://github.com/oigorfilipi/Tha_Last_Section/commit/21674c1) | [Interface] Configurações, memórias, créditos e transições - v1.128 |
| 30/11/2026 | [55edf44](https://github.com/oigorfilipi/Tha_Last_Section/commit/55edf44) | [Apresentação] Novo Jogo, abertura da Cabine e recuperação - v1.129 |
| 30/11/2026 | [8a9b9de](https://github.com/oigorfilipi/Tha_Last_Section/commit/8a9b9de) | [Áudio] Ambiência independente e transições temporais - v1.130 |
| 30/11/2026 | [e1ef2d6](https://github.com/oigorfilipi/Tha_Last_Section/commit/e1ef2d6) | [Atmosfera] Ambiências por fase e luz de projeção - v1.131 |
| 30/11/2026 | [177bde4](https://github.com/oigorfilipi/Tha_Last_Section/commit/177bde4) | [Áudio] Passos e aterrissagens por superfície - v1.132 |
| 30/11/2026 | [eafa3af](https://github.com/oigorfilipi/Tha_Last_Section/commit/eafa3af) | [Exploração] Ficha de cortesia e conquista oculta - v1.133 |
| 01/12/2026 | [4cf2e60](https://github.com/oigorfilipi/Tha_Last_Section/commit/4cf2e60) | [Conquistas] Marcos de campanha e progresso de perfil - v1.134 |
| 01/12/2026 | [f7ace2b](https://github.com/oigorfilipi/Tha_Last_Section/commit/f7ace2b) | [Apresentação] Ensaio Windows e medição de desempenho - v1.135 |
| 01/12/2026 | [3ecb696](https://github.com/oigorfilipi/Tha_Last_Section/commit/3ecb696) | [Interface] Confirmação de saída e validação da Cabine - v1.136 |
| 02/12/2026 | [137d3f6](https://github.com/oigorfilipi/Tha_Last_Section/commit/137d3f6) | [Entrega] Empacotamento e validação da V2 acadêmica - v1.136.1 |
| 02/12/2026 | [49d8980](https://github.com/oigorfilipi/Tha_Last_Section/commit/49d8980) | [Fechamento] Arte, áudio e validação das dez fases - v1.137 |
| 02/12/2026 | [88cfe14](https://github.com/oigorfilipi/Tha_Last_Section/commit/88cfe14) | [Atmosfera] Iluminação, penumbra e efeitos nas dez fases - v1.138 |
| 02/12/2026 | [4f34126](https://github.com/oigorfilipi/Tha_Last_Section/commit/4f34126) | [Narrativa] Timelines, vestígios e epílogo pulável - v1.139 |
| 02/12/2026 | [0111141](https://github.com/oigorfilipi/Tha_Last_Section/commit/0111141) | [NPCs] Elenco e interações opcionais nas dez fases - v1.140 |
| 02/12/2026 | [b9ee563](https://github.com/oigorfilipi/Tha_Last_Section/commit/b9ee563) | [Gameplay] Coleção do Cine Aurora e conquistas - v1.141 |
| 02/12/2026 | [a2c3e6a](https://github.com/oigorfilipi/Tha_Last_Section/commit/a2c3e6a) | [Correção] Encerrar ações opcionais ao sair da fase - v1.141.1 |
| 02/12/2026 | [7ed3afe](https://github.com/oigorfilipi/Tha_Last_Section/commit/7ed3afe) | [Entrega] Registrar a configuração jogável local da V2 - v1.142 |
| 02/12/2026 | [fd667ba](https://github.com/oigorfilipi/Tha_Last_Section/commit/fd667ba) | [Entrega] Reorganização dos Assets, marca, README e documentação da v1.143 |
| 02/12/2026 | b2695e5 | v1.144. Corpo e empunhadura de Lia, labirinto do Corredor e revisão do playtest. |
| 02/12/2026 | eb76f29 | v1.145. NPCs em posição fixa, montagem do cenário e registro da gaveta oculto até a abertura. |
| 02/12/2026 | v1.146 | Modelos Blender do Cine Aurora, correções da Manutenção e do Corredor, contato das mãos e fotogramas restaurados. |

[Tags anotadas](https://github.com/oigorfilipi/Tha_Last_Section/tags)

## Arquitetura, configuração e diagnóstico

### Processo de inicialização

O projeto usa Unity 6000.6.6f1, C#, Universal Render Pipeline 17.6.0, Input System 1.20.0, Timeline 6.6.0, uGUI e TextMeshPro. As versões exatas estão no manifesto e no lock em `Packages/`. `ProjectSettings/EditorBuildSettings.asset` relaciona Menu Principal e dez cenas. O jogador recebe as ações do Input System pelo prefab compartilhado. O estado inicial da cena vem dos componentes locais, enquanto o perfil é consultado pelos pontos de progresso.

```text
PlayerInput e EventSystem → controlador e interface
                 PlayerInteraction → CinemaInteractable.Interact
                       → Run do capítulo → animação/visual/feedback
                       → Progress do capítulo → PlayerPrefs
                       → CampaignProgress → SceneFlow → próxima cena
                       → catálogos de coleção/conquistas → menus
```

`SceneFlow` monta sua lista ordenada de fases e decide o destino de `ContinueCampaign`. `CampaignProgress` contabiliza as memórias e deriva o primeiro capítulo incompleto. Durante a tentativa, os componentes de estado pertencem à cena. Descarregar ou reiniciar a cena recria o relógio, item parcial, seleção, época e mecanismos daquela tentativa. Os dados de progresso e coleção atravessam cenas pelo perfil. O nome de produto e da empresa em Player Settings determina a identificação local utilizada pela build, então alterações nesses campos precisam de plano de migração.

No Editor, abra a cena, selecione **Gameplay** e leia os campos serializados do Run ao lado dos objetos de época. Em muitos capítulos, um componente de estação é ligado ao Run e identifica uma ação por enum. O HUD consulta o Run no mesmo quadro. O audio e os clipes podem responder a eventos da ação ou ao AnimationEvent no tempo autorado. Esse desenho torna reutilizável a entrada de interação sem colocar as regras de todos os puzzles em um controlador universal.

### Estado de troca temporal

`CinemaProjector.TrySwitchEra` resolve o destino a partir da época atual. `EraCollisionCheck.HasSpace` verifica o espaço disponível para a cápsula na geometria que entraria em vigor. Se o destino estiver ocupado, o jogo mantém o estado anterior e mostra uma instrução de reposicionamento. Quando a troca é aceita, `SetEra` ativa o grupo de destino e desativa o anterior. A ação toca o som do projetor, registra a condição de conquista e dispara `EraChanged`. Iluminação, neblina, partículas, câmera, áudio e vestígios respondem ao evento ou à época consultada. A escala, as camadas e a posição do jogador importam porque a consulta representa a cápsula real, inclusive a postura atual.

```text
E → raio do jogador → Projetor
  → calcula a época de destino → testa a cápsula
    livre: ativa grupo → atualiza efeito → dispara EraChanged
    ocupado: conserva época e pose → informa desobstrução
```

Edição segura: configure **Present Set**, **Past Set**, **Initial Era** e a fonte de som diretamente no projetor. Geometria sempre disponível, como o piso comum, pertence fora dos dois grupos. Colisores exclusivos de uma época ficam com essa época. Teste o mesmo ponto em pé e agachado, nas duas direções. Preserve os GUIDs e as referências do prefab ao mover objetos na Hierarchy.

### Personagem, câmera, física e mãos

O prefab **Jogador** integra cápsula, controlador, pivô de câmera, sistema de inventário, lanterna, Animator e rig importado da Lia. As fontes editáveis de Lia incluem modelo e animações na pasta de personagens em `Arte/`. O corpo de primeira pessoa reutiliza o modelo da personagem com preparação de visibilidade apropriada à câmera. A ligação do Avatar, do Animator e dos vínculos dos ossos fica no Inspector. O Animator dá postura, deslocamento e gestos. O motor de colisão do jogador usa **CharacterController**, com movimento, gravidade, salto e agachamento controlados por `FirstPersonController`. A altura e o pivô de câmera mudam com a postura. A recuperação para ficar de pé consulta o espaço superior.

`LiaLocomotion` passa velocidade e estado de apoio ao Animator. `PushRigidbody` recebe contatos do CharacterController, detecta direção útil e aplica a resposta ao Rigidbody da caixa ou do carrinho. O mecanismo de pressão/encaixe verifica o objeto certo por referência e posição, independente do som e da aparência. `LiaContactPose` combina a pose do Animator com ajustes dos braços e tronco a partir do contato do empurrão. Os campos **Pushing**, **Flashlight**, **Player**, **Chest**, **Left**, **Right** e **Contact Weight** são as dependências de Inspector. `LiaFlashlightGrip` usa o osso e o ponto de empunhadura. Essa composição aproxima mãos e punhos sem descolar braços da personagem. O peso de contato cai quando o contato termina.

| Tipo de movimento | Origem da pose ou do deslocamento | Integração |
|---|---|---|
| Caminhar, correr, pousar, agachar e gesto de interação | Clipes e parâmetros do Animator | O controlador fornece velocidade, contato e intenção. O Animator deforma a malha pelo rig. |
| Caixa e carrinho | Colisão, força e Rigidbody | O contato calcula empurrão e alimenta a correção das mãos. |
| Gaveta, grade, porta, tampa e obturador | Curvas editáveis por keyframes | Código verifica o requisito, aciona o estado e recebe o AnimationEvent quando previsto. |
| Assento | Clipes e interpolação de câmera/transform | `PlayerOptionalActions` valida espaço de entrada/saída e restaura a cápsula. |
| NPC fixo | Modelo em repouso mais rotação por código | `NpcRoutine` vira o modelo no lugar quando uma conversa começa. |
| Câmera narrativa | Timeline e clipes de câmera | Abertura, passagem e exibição são coordenadas com pause e interface. |

Exercício no Editor: abra o prefab Jogador, localize o campo **View Pivot**, a hierarquia de ossos e o Animator. Abra o clipe de empurrão em Animation. Reproduza o carrinho, observe a diferença entre o vídeo do clipe e a pose com contato e mova o objeto para testar o ajuste de braço. Aumentar a velocidade do mecanismo sem revisar o AnimationEvent pode revelar um item antes de o colisor sair da linha de mira. Compare [modelo e rig](../Docs/VALIDACAO_9_LIA.md), [locomoção](../Docs/VALIDACAO_9_LOCOMOCAO_LIA.md) e [revisão do corpo e da câmera](../Docs/VALIDACAO_PLAYTEST_V1_144.md).

![Lia em luz de lanterna no Corredor, com empunhadura visível](../Docs/Lia_Corredor_Lanterna.png)

### Do raio à interação e à coleta

`PlayerInteraction` recebe o input e resolve a mira pelo raycast da câmera respeitando a distância de interação, a máscara e as obstruções. A ação comum implementa `CinemaInteractable`. `OptionalTarget` encaminha a mira para um alvo opcional. `PlayerOptionalActions` toma controle de leitura ou assento, administra cursor e devolve exploração. `PauseMenu` coordena o bloqueio, o tempo, o áudio e o foco enquanto um painel está ativo. E, Enter e Esc atuam nos contextos já definidos por cada HUD.

`KeyPickup`, `FilmFragment` e estações de capítulo são coletáveis de tentativa. `SecretPickup`, `SecretDefinition`, `SecretArchive`, `RelicPickup` e `OptionalReading` implementam a coleção de perfil. `StoryProps` torna visível cada grupo na época certa. Um segredo já encontrado não repete descoberta. A relíquia do Depósito usa `SecretDial`, `SecretCache` e o evento no clipe que libera a placa depois do movimento. O anel da Sala 2 exige a lanterna ativa, alcance e feixe desobstruído. Para investigar um item ausente em Play Mode, confira a era, a condição, o ID no perfil, o alvo de mira, os pais ativos e a posição real do colisor.

### Eventos de progresso, conquistas e dados

`AchievementCatalog` lê `Resources/Conquistas`, atualiza o progresso a partir de regras e publica `Unlocked` quando há uma nova conquista notificável. `AchievementDefinition` guarda a chave, o título, o ícone, a regra e a meta. `SecretDefinition.Discover` persiste o ID e atualiza o catálogo. `PuzzleAchievementAttempt` lembra se houve ajuda e mudança temporal aceita dentro da tentativa. `CampaignProgress` e as classes `*Progress` são as fontes para seleção de fase, menu de retomada, memórias e alguns marcos. `AchievementToast` apresenta a notificação que entra em fila.

```csharp
// Trecho de ArchiveRun.InteractWithGesture.
case ArchiveAction.Record when !InPast && IsOpen:
    ArchiveProgress.RecordDiscovery();
    PuzzleAchievementAttempt.Completed();
    Show(ArchiveView.Record);
    break;
```

A condição temporal e o estado da tampa pertencem ao fluxo do Arquivo. `ArchiveProgress` persiste a conclusão e alimenta o avanço, e `PuzzleAchievementAttempt` avalia a tentativa. Alterar a string de um ID ou apagar o prefixo de PlayerPrefs sem migração muda o que um perfil antigo consegue ler. Teste com perfil novo, perfil com campanha parcial, perfil concluído e outra execução do processo. Use contas/perfis de teste para migração e nunca apague as preferências do jogador durante a validação.

## Arte, importação e edição

### Modelagem autoral e ciclo Blender–Unity

O projeto tem 37 fontes Blender inspecionadas por inventário de arquivos, 152 modelos importados e 265 prefabs enumerados na árvore. Esses números descrevem o repositório, que inclui variantes, protótipos e recursos reutilizáveis. As geometrias de produção usam fontes em `Arte/`, FBX em `Assets/Art/` e referências em `Assets/Prefabs/`. Os módulos da Bomboniere mostram o processo: volume principal reconhecível, peças funcionais independentes, detalhes como puxador/aro, material por função, pivô alinhado e colisores definidos no prefab. Use pivô na dobradiça para porta, curso linear para gaveta, eixos de rotação centrados em carretéis, origem de base em adereços de superfície.

Para refazer uma peça, abra a fonte Blender, mantenha orientação, origem, nomes das malhas e proporções. Inspecione UVs e normais, aplique mudanças de escala quando adequado, exporte FBX mantendo a convenção do original e reimporte sobre o asset quando se tratar de uma substituição compatível. Não regenere o .meta nesse fluxo. Teste escala de um metro no ambiente, posição de apoio, pivô e colisão. Variações visuais podem compartilhar malhas e materiais. Chanfros e silhuetas explicam a função do objeto, com seleção de faces que afetam o enquadramento. Use box colliders para superfícies e bloqueios simples. Use malhas colidíveis com seletividade e veja se o corpo realmente atravessa o corredor.

Modelos externos, ferramentas, modificadores, permissões e técnicas de autoria devem ser atribuídos por fonte verificável. O inventário `Modelos.tsv` registra a importação, as fases e os consumidores; `Fontes_Blender.tsv` referencia as fontes disponíveis. Não há medição indiscriminada de vértices ou atribuição de modificadores a todos os modelos. Os números de malhas publicados nos roteiros de cada módulo vêm das exportações que eles citam. As primitivas que formam pisos, paredes e blocos de arquitetura na Unity são distinguíveis em cena pelas referências dos MeshFilters. Scripts de edição e geração de arte produzem parte dos recursos gravados em disco; a arquitetura jogável fica inspecionável em cenas e prefabs.

![Modelos da Bomboniere na fonte Blender](../Docs/Modelos_Bomboniere_Blender.png)

### Pôsteres, textura, proporção e direitos

O prefab de moldura separa moldura, papel e superfície para a arte. `MolduraDePoster.cs` expõe **Imagem** como `Texture2D`. O `MeshRenderer` de papel recebe um `MaterialPropertyBlock` individual, de modo que trocar um pôster na sala não altera outra instância. Com a abertura padrão de 0,62 × 0,93 m, o papel tem proporção 2:3. O shader `PapelDePoster.shader` centraliza a textura usando `_Fit`; nas sobras, renderiza a cor do papel. Ele usa `SRPDefaultUnlit`. A moldura e outros elementos decorativos recebem a luz pelos materiais próprios.

```csharp
// MolduraDePoster.AplicarImagem, simplificado.
var aspecto = (float)imagem.width / imagem.height;
var escala = aspecto / (abertura.x / abertura.y);
propriedades.SetVector(Encaixe,
    new Vector4(Mathf.Min(escala, 1f), Mathf.Min(1f / escala, 1f), 0f, 0f));
papel.SetPropertyBlock(propriedades);
```

1. Coloque o PNG ou JPG em `Assets/Prefabs/Decoracao/Posters/`. O AssetPostprocessor `ImportarImagensDePoster` mantém **Non Power of 2 = None** para Texture2D padrão nessa pasta. Veja **Max Size**, compressão e sRGB no Inspector; o inventário registra os valores efetivos dos metadados.
2. Arraste a moldura para a Hierarchy e alinhe o seu verso à parede. Ajuste a escala do objeto sem deformar largura em relação à altura se quiser a abertura original.
3. Selecione a raiz e arraste a textura para **Imagem**. Um arquivo 2:3 ocupa a abertura. Um arquivo quadrado ou muito largo mantém sua proporção e produz bordas. Para um preenchimento integral com outra fonte, exporte um crop central em 2:3 antes da importação.
4. Salve a instância da cena. Para reutilizar a arte, crie uma variante ou edite o prefab quando a intenção for trocar a fonte de todas as instâncias que não tenham override. Compare o Editor e Play Mode.

Há imagens intituladas **Doom**, **Duna 3**, **Guardiões da Galáxia** e outras nesse diretório. As dimensões reais, a configuração de importação e as cenas que as referenciam estão em [Posters.tsv](Inventarios/Posters.tsv). Os títulos são o nome local dos arquivos, não identificam por si só proveniência ou autorização de distribuição. Os cartões ficcionais **O trem das onze**, **Janela das 22h** e **Ensaios do Aurora** ocupam outro papel no jogo: são referências colecionáveis com definições próprias. Para novos pôsteres, registre autor, fonte e condições de uso junto à imagem.

### Quanto da imagem vem de luz, material e câmera

`Assets/Shaders/CinemaToon.shader` separa passes URP de cor, sombra, profundidade e normais. Os materiais Toon definem a paleta e o contraste, e as faixas de iluminação ajudam a manter leitura de formas sob luz forte. O controle de época aplica a monocromia de câmera onde configurado e alterna volumes, luz e ambientação. `CabinMonochrome.shader` é usado pela renderização monocromática. O Presente parte de uma paleta fria, com realces locais nos equipamentos, planos e botões. No Passado, o contraste mantém silhueta e relação espacial. `EraAtmosphere`, `EraFog`, partículas e o shader de atmosfera dão profundidade. O modo Econômica e a opção de efeitos reduzem o custo de renderização, com diferenças medidas em revisões específicas e sem referência a um FPS universal.

No final, o `RawImage` de projeção recebe textura de `FinaleCase.ShotAt`. `FinaleScreening.Begin` troca a câmera do jogador pela câmera da Timeline, aciona o obturador e anima o CanvasGroup. O tempo do primeiro depoimento começa com opacidade integral. O comando de pular escolhe o último fotograma e passa pela mesma conclusão do fluxo comum. As quatro imagens são fotogramas encenados com o elenco, em preto e branco. Orlando e Marta ocupam o rolo A, Inês e Helena o B. A Sala 2 tem saídas distintas para índice e lente. O fotograma correto liga a entrega à comparação no Saguão. Não há um arquivo de vídeo contínuo substituindo essas texturas.

![Projeção final em Play Mode, com Helena e o quadro dentro da tela](Figuras/Entrega/Projecao-Helena.png)

## Áudio, IA e implantação

**100% dos conteúdos sonoros do The Last Section foram gerados utilizando ferramentas de inteligência artificial**, conforme declaração da equipe para esta entrega. O trabalho teve caráter experimental e acadêmico. Os arquivos de áudio e os scripts `Arte/Audio/gerar-ambiencias.cjs` e `Arte/Audio/gerar-passos.cjs` permitem confirmar parte da síntese, tratamento e reprodutibilidade local. O material recuperado não fornece um mapa confiável de ferramenta, modelo, prompt, versões e licença por arquivo. A informação é indicada como não recuperada nos casos em que não há registro. Essa distinção também se aplica a processos manuais: é possível verificar o arquivo final, o mixer, o gatilho e ajustes de importação, sem afirmar qual pessoa executou uma edição que não consta do histórico.

| Categoria | Gatilho e reprodução | Ajuste no projeto |
|---|---|---|
| Trilha, ambiências e troca | Trilha em loop; fontes temporais respondem à troca e fazem crossfade; som do projetor na carcaça. | AudioSources das cenas, `EraAmbience`, Mixer **Geral/Música/Efeitos/Ambiência**. |
| Passos, salto, aterrissagem | `PlayerMovementAudio` escolhe clipes a partir de contato e superfície. | Prefab Jogador, perfis de superfície, grupos no Mixer. Concreto, madeira, passadeira e metal têm respostas próprias. |
| Porta, grade, gaveta, tampa e obturador | `AnimationSound` recebe AnimationEvent; AudioSource pode estar no mecanismo com atenuação. | Clip e função do frame, `spatialBlend`, distâncias e mixer do emitente. |
| Interações, coleta e resultado | Áudio responde ao estado, ao contato ou ao aceite/recusa de uma ação. | Campos nas fontes de Cabine, objetos interativos e prefab de notificação. |
| Presença, tensão e cutscenes | Ambiências associam épocas a textura sonora. O player controla a pausa de áudio e a sequência apresenta imagens e legendas. | Sources, PlayableDirector onde associado, `PauseMenu` e configurações. Atribuição por arquivo no inventário. |

O AudioListener pertence ao enquadramento ativo. Os volumes de Geral, Música, Efeitos e Ambiência passam por `AudioVolumeSettings` e parâmetros expostos no Mixer. A transição usa ganho de potência constante, com duração de 0,85 s configurada para a ambiência. No Inspector, siga o clipe até o AudioSource e confirme se o grupo está correto. Para escutar uma emenda, pause o avanço da exploração, deixe tocar por alguns ciclos e compare nas duas épocas. Depois altere um único volume e verifique a independência em relação aos outros.

[Audio.tsv](Inventarios/Audio.tsv) contém 61 clipes, com localização, categoria, duração, canais, frequência, bits quando extraíveis, campos de importação e consumo serializado. `loadType`, `compressionFormat` e `quality` refletem o valor do importador da Unity. WAV descreve o arquivo-fonte, que pode ter configuração de armazenamento diferente na build. A ferramenta original, o prompt e os termos de uso precisam ser confirmados com a equipe se houver investigação específica de origem.

## Catálogo para manutenção

| Inventário | Conteúdo e leitura |
|---|---|
| [Scripts detalhados](Inventarios/Scripts_Detalhado.tsv) | Classe, declaração de métodos, campos, eventos, usos diretos por GUID e fases alcançáveis pelo fecho das referências. O índice escrito explica os papéis. |
| [Clipes nativos](Inventarios/Clipes.tsv) | Caminhos, duração, FPS, propriedades, tempos, eventos e consumidores. Clipes incorporados em FBX pertencem ao importador do modelo. |
| [Modelos e importação](Inventarios/Modelos.tsv) | Escala, normais, rig, leitura, flags e fases dos modelos importados. |
| [Fontes editáveis](Inventarios/Fontes_Blender.tsv) | Arquivos Blender encontrados em Arte. |
| [Referências serializadas](Inventarios/Dependencias_Diretas.tsv) | Ligações por GUID reconhecidas em cenas, prefabs, materiais, clipes, controladores, timelines e definições. |
| [Recursos e tamanhos](Inventarios/Tamanho_Assets.tsv) | Arquivo e bytes no disco, uso direto e vínculo com capítulos. |
| [Mapa de migração](Inventarios/Migracao.tsv) | Caminhos anteriores à reorganização. |

Um asset sem consumidor serializado pode ser referenciado por código, pelo nome em Resources, pelo editor, por Timeline, por shader, por material instanciado ou por um futuro ajuste de conteúdo. Antes de excluir, verifique o fecho de dependências da build, faça busca pelo nome e pelo GUID, confira fontes editáveis e repita a abertura das cenas. A auditoria do Editor verifica bindings de prefab e scripts ausentes. Validação em Play Mode usa física, animação e assets importados. Um smoke test do executável verifica o empacotamento e a entrada em execução. Testes de colaboração e escuta acrescentam evidências diferentes.

## Fluxo de desenvolvimento e entrega

1. Clone o repositório oficial e abra a pasta que contém `Assets`, `Packages` e `ProjectSettings` na Unity 6000.6.6f1. Instale o suporte de build Windows x64 e tenha teclado, mouse e áudio disponíveis para a demonstração.
2. Abra `Assets/Scenes/Menu Principal.unity`. Use um perfil de ensaio para reproduzir comportamentos que gravam dados. Registre a fase, época, ação, resultado esperado e obtido, Console e captura do cenário.
3. Antes de mudar a Hierarchy, confira as referências no Inspector, o GUID de arquivos com dependentes e as poses de clipes. Use Unity para mover o par asset e .meta. Revise Git antes de salvar cenas serializadas.
4. Em Build Profiles, selecione Windows x64. A lista da build começa com Menu Principal e contém as dez fases da campanha. Gere com Release, sem Development Build ou Script Debugging. Mantenha executável, pasta `The Last Section_Data` e DLLs ao distribuir.
5. Abra o executável, confira inicialização, nova partida e retomada. Execute testes de progressão e de perfil separado. Use Padrão e Econômica para avaliar luz, resolução e framerate. Reproduza o efeito sonoro em caixas e fones quando a finalidade for escuta.
6. Preserve arquivos editáveis e versões no Git. Uma tag identifica o ponto de distribuição. O ZIP Windows e PDFs são ativos da Release, devidamente acompanhados por checksums. Compare SHA-256 e o conteúdo antes de anunciar a entrega.

O repositório não fixa mínimos de CPU/GPU/RAM como requisito formal. A build contém Windows x64 e os modos gráficos disponibilizados; use uma GPU compatível com as APIs do Player, por exemplo Direct3D 11, e espaço para ZIP mais extração. Os históricos de métricas em [FECHAMENTO_V1_137](../Docs/FECHAMENTO_V1_137.md) identificam contexto. As medidas não são automaticamente transferíveis ao layout final.


## Fases por dentro, com soluções

A primeira linha de investigação em cada capítulo é o grupo de atividade que reúne as estações. Os diagramas textuais representam o percurso conceitual. A planta 3D, os colliders e as medidas ficam na cena e nos roteiros associados. A ambientação sonora por época usa os prefabs de atmosfera, ambiente e sons de mecanismo. Consulte a fase no inventário de dependências para localizar cada material e instância.

### 1. Cabine

**Implantação e intenção.** A entrada mostra o ingresso e a ficha de ocorrência. Planta conceitual: hall → projetor → acesso oeste no Passado / leste no Presente → passagem técnica → saída.

**Implementação e solução.** CinemaRun, CartPressurePlate, PushRigidbody, TechnicalDoor, CartResetStation e ProjectionPanel. A placa inicia 180 s e libera a grade. Depois da chave, dois fragmentos e sequência Estrela–Círculo–Lua, a saída registra a vitória. A tampa tem gatilho de revelação no clipe.

**Interações, manutenção e teste.** Frentes da porta e da grade usam colisores da própria folha. Carimbo de passagem central e reposição do carrinho foram examinados. A referência O trem das onze pertence ao Presente. [Roteiro de validação](../Docs/VALIDACAO_9_PORTA_GRADE_CABINE.md)

### 2. Bilheteria

**Implantação e intenção.** Fila, Guichê 1, área de atendimento e arquivo de gavetas encadeiam os estágios do documento. Paleta de balcão e guichês dá contraste aos números.

**Implementação e solução.** TicketOfficeRun e TicketOfficeStation relacionam canhoto, mapa e gaveta da série. A ficha de B-04 aponta a correspondência da etiqueta. A pasta só se habilita depois que a gaveta abre.

**Interações, manutenção e teste.** O ajuste local reduziu o colisor do Guichê 1 e afastou o carimbo de uma parede. O carimbo é um segredo do Passado. Reveja visada da placa e correspondência das pistas após mover o balcão. [Roteiro de validação](../Docs/VALIDACAO_9_GAVETAS_BILHETERIA.md)

### 3. Manutenção

**Implantação e intenção.** A oficina liga a bancada iluminada à galeria elétrica e saída. O calor do abajur dá significado à ferramenta de alinhamento.

**Implementação e solução.** MaintenanceRun e MaintenanceStation coordenam diagrama, módulo, seletores e teste. A linha 22h17 do Passado indica E2 → S3; no Presente traduz-se Cabine → Corredor. A tampa libera o registro após parar.

**Interações, manutenção e teste.** Bilhete da oficina e agulha têm visibilidade de edição e grupos de época próprios. Raul é opcional e fica parado até falar com Lia. Apoio da agulha e colisor da placa foram conferidos em jogo. [Roteiro de validação](../Docs/VALIDACAO_7_MANUTENCAO.md)

### 4. Depósito

**Implantação e intenção.** A planta distribui triagem, dois pontos de encaixe e rota de transferência. Deixe espaço para girar a cápsula ao lado da caixa.

**Implementação e solução.** DepotRun e DepotCrateBay validam a caixa pelo encaixe e respeitam a reposição. O mapa associa os símbolos das caixas às vagas numeradas. A troca temporal dá acesso à rota aberta. Caderno do Presente e rodas 2–1–3 abrem compartimento no Passado.

**Interações, manutenção e teste.** As vagas do layout passaram a aparecer como Vaga 1 e Vaga 2 no mapa e nas dicas. O compartimento secreto revela placa após AnimationEvent. Use o teste de caixa errada, encaixe certo e reset se editar a dimensão do corredor. [Roteiro de validação](../Docs/VALIDACAO_7_DEPOSITO.md)

### 5. Corredor de Serviço

**Implantação e intenção.** Posto de vigia → grade → ala labiríntica de inspeção → retorno à saída lateral. A penumbra e as curvas escondem os nichos até aproximar a lanterna.

**Implementação e solução.** CorridorRun, CorridorMark e PlayerFlashlight pedem as marcas Duas faixas, Cruz e V na ordem do cartão. A visada inclui feixe, distância e obstáculo. A confirmação afeta o progresso e a iluminação de retorno.

**Interações, manutenção e teste.** A lanterna vem do Passado. Davi comenta o posto. O relógio narrativo marca 22h19. Em edição, manipule os grupos e Volumes de época para observar a obra sem comprometer a visibilidade real em jogo. [Roteiro de validação](../Docs/VALIDACAO_7_CORREDOR.md)

### 6. Sala 2

**Implantação e intenção.** Chegada → mesa de consulta → console → faixa de observação. A tela revela se Lydia interpretou lente e índice corretamente.

**Implementação e solução.** ScreeningRun e ScreeningProjection resolvem a lente de 50 mm e o fotograma 17. A cor da imagem, a abertura do obturador e a liberação do registro seguem o resultado. A posição de levantar da A04 foi movida para o corredor central.

**Interações, manutenção e teste.** Orlando fala no Passado. O anel da objetiva exige feixe de lanterna no Presente e oculta-se se houver obstáculo. O fotograma correto reaparece nas evidências do Saguão. [Roteiro de validação](../Docs/VALIDACAO_7_SALA2.md)

### 7. Saguão

**Implantação e intenção.** Espera e circulação principal conduzem à mesa e à Bomboniere. A fala da testemunha, o programa do totem e o relatório cobrem meios independentes de evidência.

**Implementação e solução.** LobbyRun, LobbyStation e LobbyHud exigem o programa, a anotação e o depoimento de Marta. A conclusão correta identifica a substituição pelo curta. ConcessionEquipment anima máquinas e peças da Bomboniere sem travar o puzzle.

**Interações, manutenção e teste.** A ficha de cortesia é uma relíquia e Janela das 22h é uma referência. A poltrona de espera substitui um ponto de levantar obstruído e o refrigerador foi ajustado ao acesso. Joana e Nora são opcionais. [Roteiro de validação](../Docs/VALIDACAO_7_SAGUAO.md)

### 8. Administração

**Implantação e intenção.** Recepção → consulta → escritório do Passado → galeria → quadro e arquivo interno. Relatório, extrato e ordem têm estações próprias.

**Implementação e solução.** AdministrationRun preserva as três fontes após erro e exige a ordem 21h40 → 22h17–22h19 → 22h26, seguida da conclusão Retirada planejada. O Animator abre a gaveta em 46 cm e o Run habilita a cópia só ao término.

**Interações, manutenção e teste.** Samuel vira para Lia durante a fala. A gaveta de apoio é opcional. Na cena atual a interface foi conferida ativa e a leitura da cópia abriu o Arquivo Fechado. [Roteiro de validação](../Docs/VALIDACAO_7_ADMINISTRACAO.md)

![Administração no layout conferido](Figuras/Entrega/Cronologia.png)

### 9. Arquivo Fechado

**Implantação e intenção.** Projetor → catálogo a oeste → corredores de matrizes e cópias → estação de conservação. Distinga a lata da coleção da lata que leva à fase final.

**Implementação e solução.** ArchiveRun coordena seleção e troca entre porta-rolos. A ficha e a placa 2 → 3 → 1 dão a disposição Triângulo/Círculo/Barra. O leitor recusará a disposição inicial. CompartmentRelease ativa o rolo e faixa após movimento de 89 cm.

**Interações, manutenção e teste.** Carta ao acervo e lata do prólogo são opcionais. A comparação da mira no mesmo ponto confirmou bloqueio com tampa fechada e coleta aberta. O Run final lê ArchiveProgress como condição para o rolo B. [Roteiro de validação](../Docs/VALIDACAO_7_ARQUIVO.md)

![Arquivo Fechado no layout conferido](Figuras/Entrega/Compartimento-aberto.png)

### 10. A Última Sessão

**Implantação e intenção.** Vestíbulo → mesa de montagem → auditório, corredor central/laterais e palco. A câmera narrativa caminha com os depoimentos.

**Implementação e solução.** FinaleRun exige A guardado no Passado, B recuperado do Arquivo, máscara 3 (16:9), montagem A depois B e botão Exibir. FinaleScreening abre a objetiva, revela o RawImage e toca os quatro depoimentos em 23 s ativos.

**Interações, manutenção e teste.** O grupo Interface foi reativado; a introdução volta a receber Enter. O programa e Ensaios do Aurora abrem nas épocas previstas. Exibir ou pular grava a mesma conclusão e o menu mostra Memórias 10/10 no perfil completo. [Roteiro de validação](../Docs/VALIDACAO_7_ULTIMA_SESSAO.md)

![A Última Sessão no layout conferido](Figuras/Entrega/Auditorio.png)

## Ajustes que mudam o comportamento

| Interação | Do comando ao resultado | Teste de manutenção |
|---|---|---|
| Porta trancada | O raio encontra a caixa da estação. O controlador envia E. `TechnicalDoor` consulta a chave; quando disponível, move a folha pelo Animator e atualiza a condição de acesso. | Confira prompt com e sem chave e passe pela folha depois da animação. Preserve nome e caminho usados no clip. |
| Placa e carrinho | O empurrão atua no Rigidbody. A placa confirma a entrada do carrinho certo, registra a pressão, abre a grade e inicia a contagem da Cabine. | A cápsula sozinha não deve iniciar o relógio. Teste deslocar, trazer de volta e resetar o carrinho. |
| Chave e fragmento | A cápsula entra no volume de coleta ao alcançar o objeto disponível na época. O Run recebe a coleta válida, os indicadores se atualizam e o objeto deixa de aparecer naquela tentativa. | Confirme a presença antes e depois do contato e no reinício da fase. |
| Interruptor opcional | O raycast resolve a estação apontada. `OptionalSwitch` alterna o estado, a fonte local e o indicador. E pode alternar novamente. | Confira o foco de mira e se a luz responde enquanto o puzzle mantém seu estado. |
| Máquina da Bomboniere | `ConcessionEquipment` distingue abrir, fechar e acionar, trava durante o movimento e usa o estado correspondente no Animator. O evento no clip toca o efeito. | Acione duas vezes, aguarde o movimento e teste o retorno. Confira que o alvo permanece alcançável em ambas as posições. |
| Lanterna | O inventário seleciona o slot. F alterna o estado. A luz é emitida pelo componente e a verificação do alvo calcula visada real em relação ao feixe. | Use o anel da Sala 2. Teste ligada, desligada, direção errada e obstáculo. |
| Leitura do puzzle | A estação chama o Run, que abre o painel, pausa a entrada de exploração e marca a evidência. O HUD pode usar J para recuperar uma pista lida. | Confira estado antes, primeira leitura e releitura. Efeito e gravação precisam acontecer apenas uma vez onde previsto. |

### Índice dos pontos de animação

| Animação | Objeto | Curvas, física e contato | Arquivo ou componente |
|---|---|---|---|
| Repouso, caminhada e corrida | Lia | Poses em clipes, estado por velocidade e contato. Deslocamento da cápsula por código. | `LiaLocomotion`, Animator do Jogador |
| Salto e aterrissagem | Lia | Clipes de pose e controle vertical programado; a superfície alimenta o áudio do contato. | `FirstPersonController`, `LiaLocomotion`, `PlayerMovementAudio` |
| Agachar | Lia | Blends corporais e câmera/cápsula dependentes do espaço disponível. | `FirstPersonController`, Animator |
| Alcance, coleta e pressão | Lia | Gesto em clip assinalado pelo resultado da interação; o alcance e o tempo real pertencem ao item. | `CinemaInteractable`, `LiaLocomotion` e clips em `Assets/Animations` |
| Empurrão bilateral | Lia e rigidbody | Gesto e movimento físico combinados com contato procedural das mãos e ajuste de tronco. | `PushRigidbody`, `LiaContactPose` |
| Lanterna na mão | Lia | Ligação ao esqueleto com ajuste de empunhadura. | `LiaFlashlightGrip`, `PlayerFlashlight` |
| Aberturas mecânicas | Folhas, puxadores e gavetas | Curvas de posição/rotação. Código autoriza estado; colisor segue folha; AnimationEvent aciona áudio ou conteúdo. | `TechnicalDoor`, `CompartmentRelease`, `ConcessionEquipment`, `Clipes.tsv` |
| Revezamento temporal | Projetor e tela | Clipe de rotação dos rolos, evento de troca e efeitos coordenados. | `CinemaProjector`, `EraTransition`, prefab Projetor |
| Abertura, exibição e epílogo | Câmera e fotogramas | Timeline, obturador em Animator, CanvasGroup animado e temporizador da exposição. | `FinaleScreening`, `FinaleHud`, assets Timeline |
| Notificação | Interface de conquista | Curva de visibilidade/posição, evento de unlock e fila. | `AchievementToast`, `AchievementCatalog` |
| Giro de conversa | NPC | Modelo em repouso, rotação comandada após abertura do diálogo. | `NpcRoutine`, `PlayerOptionalActions` |

## Glossário e consulta rápida

| Termo | Aplicação |
|---|---|
| GUID e .meta | Identificam recursos mesmo quando mudam de pasta. Controle os dois arquivos ao versionar. |
| Prefab e override | O prefab define a origem reutilizável. A instância pode definir diferenças locais de nome, posição, material e referência. |
| AnimationEvent | Função chamada em um instante do clip, como áudio ou revelação de item ao fim do movimento. |
| Avatar e rig | Vínculo dos ossos importados com animação e hierarquia; a malha responde aos nós animados. |
| Culling Mask | Camadas consideradas por câmera, luz ou consulta, conforme o componente. |
| Volume | Configuração de efeitos de cena e tratamento de imagem usada pela URP. |
| Hit e trigger | Resultado de uma linha de mira e volume que detecta passagem sem necessariamente bloquear a cápsula. |
| Timeline e PlayableDirector | Editor de sequência e componente que toca a sequência e mantém os bindings no objeto da cena. |
| PlayerPrefs | Armazenamento local de preferências e valores da campanha; os IDs são parte do contrato de dados. |
| Smoke test | Deu partida no executável e verificou a entrada em execução; tem escopo menor que o teste de campanha. |

### Onde conferir catálogos e evidências

O [inventário de colecionáveis](Inventarios/Colecionaveis.tsv) identifica época, lugar, regra, asset, ícone e evidência dos doze segredos. O [inventário de conquistas](Inventarios/Conquistas.tsv) mapeia as 14 condições aos gatilhos, metas, ícones e chaves. [O relatório de entrega](../Docs/ENTREGA_OFICIAL.md) indica o que foi comprovado nesta revisão e quais casos vêm de versões anteriores.

## Perguntas frequentes e preparação para avaliação acadêmica

### 1. Game Design · Qual é o ciclo principal?

**Para responder na apresentação.** Explorar, trocar de época, cruzar pistas, executar a solução e guardar uma memória.

**Em termos técnicos.** Um evento narrativo condiciona a regra local. O Run aceita a ação, a interface mostra o retorno e o sistema de progresso consome a conclusão. O leitor do Arquivo sintetiza a ficha e os símbolos. Consulte a seção Fases por dentro e `ArchiveRun.cs`.

### 2. História · O que motivou Lia?

**Para responder na apresentação.** Lia volta ao Cine Aurora com o ingresso da mãe para entender a troca do filme.

**Em termos técnicos.** O relatório oficial de falha elétrica é confrontado com o extrato estável, a ordem anterior à sessão e o fotograma da entrega. Ligue os capítulos Saguão, Administração e Arquivo na seção Fases por dentro.

### 3. Level Design · Como se ensina a alternância temporal?

**Para responder na apresentação.** O jogador reconhece a sala e encontra pistas ou acessos diferentes na outra época.

**Em termos técnicos.** O piso é compartilhado e as bancadas e pistas relevantes mudam de grupo. A Cabine ensina com acessos oeste/leste e fragmentos. Veja `CinemaProjector.cs` e a planta do capítulo.

### 4. Level Design · Como o jogador se orienta no escuro?

**Para responder na apresentação.** Ele lê o posto no Passado, equipa a lanterna e registra marcas no labirinto do Presente.

**Em termos técnicos.** `CorridorMark` respeita feixe e obstrução. O registro usa a ordem do cartão e confirma com sinalização de retorno. Confira a seção do Corredor.

### 5. Modelagem 3D · Como foi feito o mobiliário?

**Para responder na apresentação.** As fontes Blender usam formas reconhecíveis e módulos que voltam como prefabs.

**Em termos técnicos.** Abra a bomboniere em `Arte/`, compare molde e FBX. A parte interativa recebe pivô e colisor coerentes. Consulte Modelagem autoral e ciclo Blender–Unity.

### 6. Blender · Como editar um modelo sem quebrar uma cena?

**Para responder na apresentação.** Preserve o asset e seu .meta, e reexporte com o mesmo pivô e escala.

**Em termos técnicos.** Valide UV, normais e nomes dos bones quando há rig. Teste um FBX substituído em uma instância, mantenha GUID e confira overrides. Use `Modelos.tsv` para localizar dependentes.

### 7. Direção artística · Por que low-poly e Cel Shading?

**Para responder na apresentação.** A silhueta e o contraste ajudam a reconhecer utensílio, setor e período.

**Em termos técnicos.** A paleta reduz ruído visual e deixa as placas e testemunhas em primeiro plano. `CinemaToon.shader` controla os passes de cor e sombras em URP. Compare o cinza do Passado com a recepção azul do Presente.

### 8. Shaders · Como o pôster segura a proporção?

**Para responder na apresentação.** O shader encaixa a imagem dentro do papel mantendo o aspecto original.

**Em termos técnicos.** `MolduraDePoster` compara proporções e faz override individual por MaterialPropertyBlock. O importador mantém NPOT. Troque para uma arte 2:3 e compare com uma quadrada no capítulo de pôsteres.

### 9. Iluminação · Qual parte da monocromia é feita pela câmera?

**Para responder na apresentação.** A câmera aplica o tratamento configurado, com suporte das luzes e dos grupos de época.

**Em termos técnicos.** O shader de monocromia atua na imagem de câmera. `EraAtmosphere` e `EraFog` podem mudar intensidade e densidade. Abra o Passado com efeitos opcionais desativados e confira as pistas que usam forma.

### 10. Unity · Como o projeto encontra as cenas?

**Para responder na apresentação.** A build recebe a lista ordenada de cenas e SceneFlow escolhe o destino.

**Em termos técnicos.** Menu Principal abre, o fluxo verifica `CampaignProgress`, e uma região de resultado permite ir à cena seguinte. Inspecione `ProjectSettings/EditorBuildSettings.asset` e `Assets/Scripts/UI/SceneFlow.cs`.

### 11. Programação · Qual é a diferença entre Station e Run?

**Para responder na apresentação.** Station recebe a ação de um objeto. Run decide se a ação vale naquele estado.

**Em termos técnicos.** `ArchiveStation` carrega o enum Action e o número de slot. `ArchiveRun` define seleção, combinação, animação, leitura e desbloqueio. Veja a seção de interação e o código do Arquivo.

### 12. Arquitetura · Como os sistemas conversam?

**Para responder na apresentação.** Referências de Inspector ligam cena e prefabs, eventos propagam ocorrências e o perfil guarda os dados persistentes.

**Em termos técnicos.** O projetor emite `EraChanged`, consumido por efeitos e atmosfera. O catálogo emite `Unlocked` para a apresentação da conquista. Os objetos podem consultar `Run` diretamente sem duplicar a regra no HUD.

### 13. Física · Por que Lia usa CharacterController e as caixas Rigidbody?

**Para responder na apresentação.** A cápsula dá controle de caminhada e a caixa precisa responder a forças e obstruções.

**Em termos técnicos.** `FirstPersonController` atualiza posição e gravidade. `PushRigidbody` usa colisão para empurrar, e `DepotCrateBay` consulta o encaixe da caixa. Experimente uma caixa errada e uma certa.

### 14. Animação · Quais partes são keyframes e quais partes são código?

**Para responder na apresentação.** A pose e o curso vêm dos clipes. Regras, contato e sincronização são controlados no jogo.

**Em termos técnicos.** A tampa do Arquivo anima `Folha`; `RevealContents` libera o rolo no fim. O giro do NPC fica em `NpcRoutine`. Compare clipe, eventos e usos no inventário de clipes.

### 15. Keyframes · Qual o efeito de mudar a duração de um clipe de tampa?

**Para responder na apresentação.** É preciso manter a liberação depois de o mecanismo sair da frente.

**Em termos técnicos.** O Animator pode completar o curso antes do AnimationEvent, como na tampa de 89 cm. Se a edição mudar o curso, confira os quadros 50 e 53 e observe as duas capturas de mira.

### 16. Interações · Como as mãos seguram a caixa e a lanterna?

**Para responder na apresentação.** O esqueleto anima os braços e o ajuste de contato aproxima as mãos do objeto.

**Em termos técnicos.** `LiaContactPose` calcula alvos a partir do colisor, normal e hit. `LiaFlashlightGrip` mantém a lanterna na mão. Teste corpo e mão na aproximação lateral, no empurrão e ao se afastar.

### 17. Interações · Por que as páginas opcionais usam E?

**Para responder na apresentação.** O mesmo controle que abre a leitura pode avançar páginas ou encerrar a ação.

**Em termos técnicos.** `PlayerOptionalActions` prende o contexto de entrada enquanto o painel está aberto. `OptionalPanel` desenha o cartão. Teste pausa durante uma conversa e veja se a página é preservada.

### 18. Entradas e interfaces · Como se garante que o teclado navegue no menu?

**Para responder na apresentação.** O EventSystem recebe um botão ativo com foco ao abrir o painel.

**Em termos técnicos.** Os scripts de UI configuram e restauram seleção durante abertura, pausa e retorno. No epílogo, use setas entre Jogar novamente e Encerrar campanha. Veja `FinaleHud.cs`.

### 19. Puzzles · Uma resposta errada perde todas as pistas?

**Para responder na apresentação.** Cada fase define o que precisa ser refeito e indica o motivo da recusa.

**Em termos técnicos.** Administração limpa a ordem incorreta, mas conserva documentos. O Arquivo preserva a disposição até a troca de dois porta-rolos. Compare `AdministrationRun` e `ArchiveRun`.

### 20. Coletáveis · Qual a diferença entre um item de puzzle e uma relíquia?

**Para responder na apresentação.** O item de puzzle vale na tentativa e guarda uma conclusão. A relíquia fica na coleção do perfil.

**Em termos técnicos.** Estados locais são recriados ao recarregar a fase. `SecretDefinition` grava por ID ao descobrir. A Lata do prólogo e o rolo B são um exemplo visível no Arquivo.

### 21. Conquistas · Como evitar registrar duas vezes?

**Para responder na apresentação.** O catálogo aumenta apenas o melhor progresso por ID.

**Em termos técnicos.** `AchievementDefinition.RecordProgress` limita o valor e rejeita retrocesso ou duplicação. A releitura de uma nota já descoberta não faz o contador avançar de novo.

### 22. Salvamento · O que é conservado depois de Novo Jogo?

**Para responder na apresentação.** Coleção, conquistas e preferências ficam. A nova campanha reinicia as memórias.

**Em termos técnicos.** `CampaignProgress.Reset` limpa os estados de campanha. `SecretDefinition` e `AchievementDefinition` usam prefixos próprios. Valide em perfil isolado antes de comparar dados antigos.

### 23. Áudio · Como foram produzidos os sons?

**Para responder na apresentação.** Todo o conteúdo sonoro foi gerado com ferramentas de IA em uma experimentação acadêmica.

**Em termos técnicos.** Há 61 clipes e geradores editáveis para passos e ambiências. A documentação recuperada não identifica ferramentas, modelos, prompts e licenças por arquivo. Consulte Áudio, IA e implantação e `Audio.tsv`.

### 24. Áudio · Como a mudança temporal muda o som?

**Para responder na apresentação.** O ambiente anterior perde volume enquanto o próximo entra, com um efeito na carcaça do projetor.

**Em termos técnicos.** `EraAmbience` usa ganho de potência constante, fontes em loop e misturador. Mude apenas o slider Ambiência e confirme que Música e Efeitos mantêm seus níveis.

### 25. Projeção · O que aparece nas telas?

**Para responder na apresentação.** A Sala 2 mostra a entrega da lata. A última fase reúne os depoimentos nos dois rolos.

**Em termos técnicos.** Resultado da Sala 2 depende da lente e do fotograma. No fim, `FinaleCase` associa cada imagem à legenda e à duração. Pular invoca a mesma conclusão, com a imagem final de Helena.

### 26. Desempenho · Quais decisões controlam custo gráfico?

**Para responder na apresentação.** Prefabs reaproveitam materiais e malhas, e o modo Econômica reduz efeitos.

**Em termos técnicos.** Verifique contagem de luzes, atlas de sombras, partículas e qualidade no Profiler. Métricas antigas têm cenário identificado. Use uma nova coleta para falar de hardware mínimo.

### 27. Teste · O que o ensaio automatizado cobre com confiança?

**Para responder na apresentação.** Cobre estados e componentes reais, alcance da mira quando o percurso é conduzido e resultados persistidos.

**Em termos técnicos.** O log identifica cena, mecanismo, seleção e destino. A conferência humana acrescenta escuta, legibilidade, tensão e facilidade das rotas. Veja o relatório de entrega.

### 28. Build · Qual arquivo deve ser enviado para jogar?

**Para responder na apresentação.** O ZIP completo da versão Windows x64, porque o executável depende dos dados e DLLs ao lado.

**Em termos técnicos.** O Build Profile seleciona onze cenas, com menu primeiro. Use `The Last Section.exe` após extrair e compare o SHA-256 do ZIP.

### 29. Git e GitHub · Por que uma tag além do commit?

**Para responder na apresentação.** A tag nomeia a edição distribuída e liga a Release ao código daquela edição.

**Em termos técnicos.** O commit de segurança preserva o layout anterior. Os binários ficam nos anexos da Release e o projeto Unity fica versionado com seus .meta.

### 30. Limitações · O que ainda exige análise humana?

**Para responder na apresentação.** Escuta no equipamento da apresentação, clareza da investigação e sensação de tensão.

**Em termos técnicos.** Os registros da auditoria descrevem testes do Editor e do executável. O próximo ensaio humano confere volume, entrada, contraste e entendimento das pistas em tempo real.

### 31. Continuidade · Por onde começar uma alteração sem introduzir regressão?

**Para responder na apresentação.** Escolha a cena, leia a seção do sistema e preserve o prefab e seus vínculos.

**Em termos técnicos.** Verifique `Scripts_Detalhado.tsv`, a lista de GUIDs, a época de exibição e a tentativa antiga. Faça um teste positivo e outro de erro antes de distribuir.
