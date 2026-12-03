# The Last Section

> Registro anterior. A edição oficial ampliada está em [Documentação Técnica](Documentacao_Tecnica.md) e [PDF](Documentacao_Tecnica.pdf).

**Documento técnico e caderno de apresentação**
Projeto de Jogos Digitais II · UNITRI · Entrega V2
Versão do projeto v1.146 · 02/12/2026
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

A trilha, ambiências e efeitos foram produzidos ou sintetizados para o projeto. No Inspector, escolha a fonte e siga o roteamento até o AudioMixer. `AudioVolumeSettings` grava os níveis. `EraAmbience` alterna os loops por época. `AnimationSound` chama o som no frame registrado no clip. `PlayerMovementAudio` consulta a superfície real pelo contato e ajusta passos ou aterrissagem. Faça a demonstração da ação duas vezes e confirme que o evento volta a tocar.

### Interface e textos

As telas usam Canvas com escalonamento e textos SDF. Use o **EventSystem** para foco de teclado. `SceneFlow`, `MainMenuPhases`, `MainMenuSettings`, `AchievementsMenu`, `MemoryArchive` e a pausa conectam botões a estados. No HUD, o valor vem de Run ou do inventário. Em **Conquistas**, o contador responde a ScriptableObjects e PlayerPrefs. O sprite da logo no menu não intercepta cliques.

### Origens e créditos

| Recurso | Origem/uso |
|---|---|
| Logo do jogo | Arte fornecida por Igor Filipi. `Assets/Logos/Logo do Jogo.png`. A variante com fundo e o ícone do aplicativo têm usos distintos. |
| Cinema, personagens e relíquias | Produção da equipe. Fontes em `Arte/`, recursos importados em `Assets/Art/` e prefabs em `Assets/Prefabs/`. |
| Música, efeitos, ambiências e passos | Síntese e edição para o projeto. Geradores, relatórios e amostras nas pastas de arte e áudio. |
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
