# Documentação técnica

O prefab **Menu de pausa** da v1.136 inclui o cartão de confirmação e os botões editáveis pelo Inspector. [Pausa e validação](../Docs/VALIDACAO_PAUSA_V1_136.md)

## Coleção e conquistas v1.141

Os ScriptableObjects SecretArchive e AchievementCatalog enumeram as definições pelo ID. SecretPickup e OptionalReading registram descobertas quando a ação é concluída. PuzzleAchievementAttempt acompanha as dicas e as trocas confirmadas dentro da fase. A lanterna consulta o raio e o primeiro colisor atingido para revelar o anel. O compartimento usa um Animation Event para liberar a placa. [Definições, prefabs e perfis](../Docs/VALIDACAO_SEGREDOS_V1_141.md)

## Elenco e interações opcionais v1.140

O componente OptionalTarget acrescenta alvos de gatilho atrás da verificação do cenário e das interações da campanha. PlayerOptionalActions controla conversas, exames e a entrada e saída de assentos no prefab Jogador. Os mecanismos usam Animator e áudio posicional. Cada rotina combina o ponto principal, uma estação opcional, os clipes e o tempo de espera. [Como editar e testar](../Docs/VALIDACAO_NPCS_V1_140.md)

## Sequências narrativas v1.139

O pacote Timeline 6.6.0 é fixado no manifesto. Os PlayableDirectors de abertura e exibição usam o tempo do jogo e acompanham a pausa. A exibição reaproveita os tempos e as legendas do caso da fase. A transição de capítulo usa tempo real e um prefab com a curva de fade. Os vestígios usam canvases de mundo sem colisores. [Como editar](../Docs/VALIDACAO_NARRATIVA_V1_139.md#edição-no-unity)

## Iluminação por fase v1.138

Cada cena jogável instancia um prefab em `Assets/TheLastSection/Atmosphere/Cenas`. O componente `EraAtmosphere` recebe a troca de época do projetor, ativa o conjunto local e ajusta a intensidade das luzes vinculadas. Os clipes do relé e da emergência guardam as curvas de intensidade. Os emissores recebem o limite do preset e seguem a opção de pós-processamento. [Validação e capturas](../Docs/VALIDACAO_ATMOSFERA_V1_138.md)

## Fechamento técnico v1.137

Os clips da Bomboniere acionam áudio posicional pelo componente AnimationSound. As peças da lanterna usam malhas FBX com os mesmos encaixes de primeira pessoa. O ensaio Windows mede as dez fases nos dois presets. [Resultados](../Docs/FECHAMENTO_V1_137.md)

## Ensaio no executável Windows

A v1.135 usa Direct3D 11 na validação da Cabine e coleta tempos de quadro em três cenas. O executável de ensaio usa outro nome de produto para que a Unity mantenha o perfil separado. [Procedimento e medições](../Docs/VALIDACAO_APRESENTACAO_V1_135.md)

## Base técnica da reestruturação

A base jogável 1.76.1 usa Unity 6000.6.6f1 e tem 95 scripts, 29 prefabs e 13 clips com seus controllers. A troca de época usa a checagem de espaço do projetor. A interface está nas cenas e nos prefabs. O plano inclui TextMeshPro para os textos e a prova de exportação do Blender para a Unity na etapa 3. O Blender 5.2.2 LTS está acessível no PowerShell do Windows. A execução direta pelo Codex retornou `0xC0000022`. A análise das dependências está na [auditoria atualizada](../Docs/AUDITORIA.md#retomada-da-reestruturação).

A etapa 2 mapeou o conteúdo editável, o uso dos prefabs e as relações entre scripts e Animator. Os modelos futuros devem expor encaixes e pivôs no prefab. Os clips existentes dependem dos caminhos e dos eventos listados no inventário. [Estrutura](../Docs/ESTRUTURA_DO_PROJETO.md) · [Animações](../Docs/ANIMACOES.md)

A prova de integração da v1.83 preserva um arquivo fonte Blender ao lado do gerador e importa apenas sua exportação FBX em Assets. As três chaves autoradas e as 25 amostras exportadas foram conferidas. O validador pode ser aberto pelo menu Tools do Editor. [Fluxo Blender → Unity](../Docs/PIPELINE_BLENDER_UNITY.md)

O comando de circulação da v1.90 abre `CinemaPrototipo` em uma cena temporária. Ele usa a cápsula configurada no jogador, consulta os colisores nativos e amostra as poses finais dos clips de porta e grade. Os pontos no script descrevem a rota de referência do mapa e devem acompanhar as mudanças de layout. O resultado fica em `Logs/CirculacaoCabine.log`. [Circulação da Cabine](../Docs/VALIDACAO_7_CABINE.md)

Na v1.91 a cena usa as dimensões da Cabine ampliada e os clips de abertura da porta, da grade e do compartimento. O comando inclui a verificação dos acessos impedidos por época, as rotas de coleta e o alcance dos volumes de gatilho. [Cabine ampliada na campanha](../Docs/VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha)

Na v1.92, `Saguao.unity` usa prefabs com FBX de mobiliário, sinalização e iluminação produzidos no Blender. As superfícies de arte são malhas com UVs próprias e usam materiais URP editáveis pelo campo **Base Map**. Os colisores pertencem aos prefabs do mobiliário e à arquitetura na cena. [Modelos e validação do Saguão](../Docs/VALIDACAO_7_SAGUAO.md)

Na v1.93, `ConcessionEquipment` usa o Animator de cada prefab para abrir, fechar ou acionar o equipamento. Os movimentos ficam nos nove clips de `Animations/Bomboniere` e usam os pivôs nos FBX. O recibo usa a leitura de `LobbyHud` e tem texto editável no asset `CasoSaguao`. [Modelos, keyframes e validação da Bomboniere](../Docs/VALIDACAO_7_BOMBONIERE.md)

Na v1.94, as duas pistas e as três gavetas foram reposicionadas na cena da Bilheteria. Na v1.118, `TicketOfficeDrawer` verifica o fim do estado **Abrir** para liberar a leitura. A pasta e quatro colisores ficam sob a folha móvel. Os guichês e as estantes têm colisores no prefab. O quadro de sessões usa placas Unity editáveis sobre a malha do modelo. [Bilheteria ampliada](../Docs/VALIDACAO_7_BILHETERIA.md)

Na v1.95, a cena Manutencao organiza a arquitetura em entrada, oficina e consulta, e galeria. O quadro, o módulo instalado, o compartimento e o registro foram movidos juntos para preservar o alinhamento do Animator e dos comandos. O evento original **RevealContents** no quadro 35 foi confirmado em Play Mode. [Manutenção ampliada](../Docs/VALIDACAO_7_MANUTENCAO.md)

Na v1.96, os vínculos de DepotCrateBay conservam as duas versões de cada caixa. A cena reposiciona os corpos rígidos, os gatilhos de vaga, os sinais e os pisos de manobra. O ensaio em Play Mode moveu as caixas com CharacterController e PushRigidbody e confirmou a consulta de ocupação. [Depósito ampliado](../Docs/VALIDACAO_7_DEPOSITO.md)

Na v1.97, PlayerInteraction e PlayerFlashlight consultam PlayerRaycast. A consulta ignora o jogador e seus filhos e preserva a menor distância do primeiro colisor do cenário. A luminária anima o campo **Intensity** do componente Light por um clip de 4,50 s em loop. [Corredor ampliado](../Docs/VALIDACAO_7_CORREDOR.md)

Na v1.98, o Animator Override Controller do projetor amplia o clip do obturador com rotações nos pivôs dos dois rolos. O Canvas da tela permanece em 16:9, e o evento **CompleteReveal** continua vinculado ao clip de revelação que ativa o registro. [Sala 2 ampliada](../Docs/VALIDACAO_7_SALA2.md)

Na v1.99, o gabinete usa o modelo de madeira ao redor da gaveta original. O Animator desloca a folha em 0,46 m. AdministrationRun mantém o registro oculto até o fim do estado Abrir. A validação percorreu a interface com eventos do teclado virtual do Unity. [Administração ampliada](../Docs/VALIDACAO_7_ADMINISTRACAO.md)

## Auditoria técnica v1.38 — 17/11/2026

Esta versão documenta a base de código `098c42d` / aplicativo `1.37.1`. Não altera scripts, cenas, prefabs, shaders, pacotes ou PlayerSettings. A [auditoria](../Docs/AUDITORIA.md) concentra os achados e a matriz de validação; [STATUS](../Docs/STATUS.md) define a retomada.

Inspeção: 91 scripts próprios, 11 cenas, 20 prefabs e demais recursos, com 247 arquivos inventariados e hashes inalterados na retomada. Compilação isolada Roslyn dos scripts passou para Player e `UNITY_EDITOR` com 349 referências, sem executar a Unity. A checagem de 17.511 referências serializadas encontrou quatro scripts não localizados no perfil padrão e sete recursos antigos de depuração no Renderer PC. A v1.54 removeu os dados órfãos e preservou as referências usadas pelo pipeline. O [roteiro da URP](../Docs/VALIDACAO_2D.md) detalha a resolução e a conferência pendente no Editor.

Pontos a preservar: controlador e interação existentes, estados de cada puzzle, conteúdo em assets, Animator/keyframes e contratos de progresso. Riscos para a próxima revisão: empurrão precisa de Play Mode; alternância não verifica ocupação do destino; colliders de algumas passagens liberam antes do fim da abertura. Não refazer esses sistemas sem reproduzir o problema.

O modo Padrão usa **Forward+** e o Econômico usa **Forward**, ambos na URP. Todos os materiais próprios usam URP/Lit. Toon Shading ainda não existe e deverá suportar ambos, luzes adicionais e a lanterna. P&B não pode depender exclusivamente de pós-processamento desativável. A implementação do corpo completo deve preservar o controlador e suas referências.

O save atual usa PlayerPrefs para conclusões/memórias e preferências. Continuar não restaura tentativa intermediária. Alterar `companyName`/`productName`, nomes de cenas ou IDs persistidos requer avaliar migração. Não apagar o progresso pessoal durante testes. As etapas de implementação e seus critérios estão no [ROADMAP](../Docs/ROADMAP.md); métricas de desempenho, build e execução integral ainda não foram obtidas.

## Ambiente

| Item | Configuração |
|---|---|
| Editor | Unity 6000.6.6f1 |
| Plataforma-alvo | Windows x64 |
| Configuração da versão | The Last Section 1.76.1, padrão de 1920 × 1080 em tela cheia sem bordas |
| Renderização | URP 17.6.0 |
| Entrada | Input System 1.20.0 |
| Interface | Unity UI 2.6.0, Canvas, EventSystem e Input System UI Input Module |
| Código | C# |
| Física | CharacterController, BoxCollider e Rigidbody 3D |

As dependências ficam em `Packages/manifest.json` e no arquivo de lock. O mapa `Player` do template fornece os controles. `ProjectSettings/EditorBuildSettings.asset` registra `MenuPrincipal` como cena inicial, seguida de `CinemaPrototipo`, `Bilheteria`, `Manutencao`, `Deposito`, `CorredorServico`, `Sala2`, `Saguao`, `Administracao`, `ArquivoFechado` e `UltimaSessao`.

## Organização

| Local em `Assets/TheLastSection` | Uso |
|---|---|
| `Scenes` | Menu, Cabine, Bilheteria, Manutenção, Depósito, Corredor de Serviço, Sala 2, Saguão, Administração, Arquivo Fechado e Última Sessão editáveis |
| `Prefabs` | Jogador, projetor, carrinho, poltrona, fragmento, chave, programa de sessão, painel de projeção, gaveta de bilheteria, módulo de manutenção, caixa de arquivo, lanterna, projetor de fotogramas, espectadora Marta, gaveta de protocolo e porta-rolos de arquivo |
| `Materials` | Materiais URP de cores sólidas |
| `Fonts` | Liberation Sans e licença SIL OFL 1.1 |
| `Animations` | Controllers Grade, PortaTecnica, Compartimento, GavetaBilheteria e PainelManutencao, Obturador, Marta e Arquivo, com os respectivos clips de abertura |
| `Audio` | Trilha, troca de rolo, ambiências de época, sons de mecanismos, movimentação, coleta, painel e resultado em WAV |
| `Content` | Assets MemoriaCabine, CasoBilheteria, CasoManutencao, CasoDeposito, CasoCorredor, CasoSala2, CasoSaguao, CasoAdministracao, CasoArquivo e CasoUltimaSessao, com textos das pistas, recompensas e soluções |
| `Textures` | Fotogramas da Sala 2 e da Última Sessão em PNG |
| `Scripts` | Componentes de jogador, cinema e UI |

Na Hierarchy, **Cenário compartilhado** contém geometria e colisões fixas. **Versões do cinema → Passado** contém a chave, o primeiro fragmento e o programa de sessão. **Presente** contém a porta técnica, o carrinho, a placa, o painel, o compartimento com o segundo fragmento e a saída. **Objetos interativos** reúne projetor, grade e estado da partida.

## Componentes e fluxo

Em v1.40, `CinemaProjector.SwitchEra` consulta `EraCollisionCheck` antes de ativar o grupo de destino. A verificação combina o `CharacterController` atual com os BoxColliders que ficariam ativos, calculando a menor distância entre o eixo da cápsula e cada caixa. Ignora triggers e objetos ou colisores desligados. Uma recusa mantém os dois grupos no estado anterior e usa o texto de interação já exibido pelo HUD. Os casos de teste e os limites estão em [VALIDACAO_2B1](../Docs/VALIDACAO_2B1.md).

| Componente | Entrada ou condição | Efeito |
|---|---|---|
| `FirstPersonController` | Move, Look, Sprint, Jump e Crouch do mapa Player | Aplica movimento, salto, corrida e gravidade. Ao agachar, fixa a base da cápsula e limita a altura da câmera. A postura em pé exige espaço até o topo da cápsula. |
| `PlayerMovementAudio` | Deslocamento no chão, impulsão e velocidade da aterrissagem | Reproduz passos, salto e impacto do contato com o chão |
| `PlayerInteraction` | Projetor, programa ou porta técnica na mira e E pressionado | Exibe a ação e chama o `CinemaInteractable` encontrado |
| `CinemaProjector` | Interação válida | Alterna os grupos de época e reproduz o efeito sonoro |
| `KeyPickup` | Jogador entra no trigger da chave | Registra a chave na tentativa e esconde o objeto |
| `CabinPickupAudio` | Eventos de coleta do `CinemaRun` | Reproduz o efeito correspondente pelo grupo **Efeitos** |
| `CabinResultAudio` | Evento `CinemaRun.Finished` | Reproduz o clipe de vitória ou derrota uma vez por tentativa |
| `TechnicalDoor` | Interação com a chave obtida | Libera a colisão e aciona o Animator da porta |
| `PushRigidbody` | Deslocamento horizontal solicitado pelo jogador e contato com um Rigidbody dinâmico | Aplica um impulso horizontal por corpo durante cada movimento do controlador, proporcional ao tempo do quadro |
| `CartPressurePlate` | Collider do carrinho configurado entra no trigger | Muda a cor da placa, libera a grade e inicia a contagem regressiva |
| `ProjectionButton` | Botão na mira e E pressionado | Envia o símbolo selecionado ao painel |
| `ProjectionPanelAudio` | Ordem incorreta ou projeção restaurada | Reproduz o aviso correspondente pelo grupo **Efeitos** |
| `ProjectionPanel` | Sequência fornecida pelos botões com energia e pista descoberta | Valida o símbolo, atualiza o progresso e inicia a abertura ao completar a sequência |
| `CompartmentRelease` | Evento `RevealFragment` em `AbrirCompartimento` | Ativa o grupo de conteúdo ao fim do deslocamento da tampa |
| `FilmFragment` | Jogador toca o trigger durante a partida | Registra a coleta e desativa a instância |
| `ExitZone` | Jogador entra no trigger | Solicita vitória ao estado da partida |
| `CinemaClue` | Interação com o programa no passado ou a ficha no presente | Entrega conteúdo ao painel de leitura e identifica o tipo da pista |
| `CinemaReadingPanel` | Abertura da fase, interação com a pista, J ou H | Exibe o ingresso, o documento encontrado ou a dica solicitada. Coordena a leitura com o estado da tentativa. |
| `CinemaRun` | Coleta, leitura, saída ou fim do cronômetro | Controla chave, pista descoberta, pontuação, suspensão durante a leitura e resultado |
| `CinemaHud` | Estado da partida e coleta na Cabine | Exibe a meta de investigação e o estado da partida. Consulta o asset `CabinGuidance` para a etapa atual. |
| `PhaseOneProgress` | Vitória na cabine | Salva a memória e a ficha opcional de modo cumulativo com PlayerPrefs |
| `MemoryArchive` | Botão Memórias no menu | Exibe uma página por fase concluída e habilita Anterior e Próxima quando aplicável |
| `SceneFlow` | Ações de navegação no menu e no resultado | Abre cenas, repete a fase atual e aplica a ordem de desbloqueio ao avanço |

## Objetivos e dicas da Cabine

O asset **OrientacaoCabine** relaciona cada estado da investigação a uma meta e a até três dicas. `CinemaHud` resolve a meta com base na época, nas coletas e no estado dos mecanismos. `CinemaReadingPanel` usa a mesma pausa de leitura do programa e mantém os níveis revelados em memória durante a tentativa. **Revelar próxima dica** é um botão da cena ligado ao leitor. [Puzzles e dicas da Cabine](../Docs/VALIDACAO_8_DICAS_CABINE.md)

## Bilheteria

Em **Estrutura da bilheteria**, dois **Divisores de fila** definem a chegada e deixam os lados livres junto ao projetor. O prefab usa MeshRenderer e BoxCollider nos postes e na travessa. A mudança de piso e a travessa marcam a entrada do arquivo. O prefab **Placa de orientação** é compartilhado com a Cabine. Nas instâncias, edite **Texto** para ajustar os rótulos, ou mova a instância na hierarquia de época.

A cena **Bilheteria** usa os prefabs **Jogador**, **Projetor** e três instâncias de **Gaveta de bilheteria**. O projetor alterna os grupos **Presente** e **Passado**. O canhoto e as gavetas pertencem ao presente. O mapa pertence ao passado.

| Componente | Responsabilidade |
|---|---|
| `TicketOfficeCase` | Define abertura, textos das pistas, registro e gaveta correta no asset CasoBilheteria. |
| `TicketOfficeRun` | Controla a descoberta das duas pistas, a leitura, a tentativa nas gavetas e a conclusão. |
| `TicketOfficeEvidence` | Abre a leitura do documento associado ao collider. |
| `TicketOfficeDrawer` | Consulta as pistas e a posição aberta em `TicketOfficeRun` para montar o aviso da mira. Envia a escolha e aciona o Animator se ela for aceita. |
| `TicketOfficeHud` | Apresenta objetivo atual, progresso, consulta das pistas e resultado. |
| `TicketOfficeProgress` | Salva a descoberta uma vez em `TheLastSection.Bilheteria.Record`. |

Na v1.103, **CasoBilheteria** também guarda os objetivos e as dicas. Ao ajustar o caso, confira o código no mapa, a etiqueta e o nome de interação da gaveta na cena. A Cabine e a Bilheteria usam `PuzzleHintProgress` para limitar e conservar os níveis durante a tentativa. [Pistas e dicas da Bilheteria](../Docs/VALIDACAO_8_DICAS_BILHETERIA.md)

No menu, `SceneFlow` usa a memória já salva da cabine para habilitar a bilheteria. A leitura do registro salva a descoberta da Fase 2, e o menu **Memórias** passa a exibi-la. Para alterar a solução, edite **CasoBilheteria** e sincronize o texto do mapa com o GDD.

## Manutenção

As ramificações da faixa de serviço e as marcas de aproximação ficam em **Estrutura da manutenção**. No **Presente**, o grupo **Ligação de serviço** tem dois trechos verticais, o trecho horizontal e o cabeçalho do registro. São malhas editáveis na cena. Cada rótulo usa o prefab **Placa de orientação**. **Linha ativa** é filha de **Indicador energizado** e acompanha a ativação feita pelo quadro. O cabeçalho do registro está acima da folha aberta.

A cena **Manutencao** usa o jogador e o projetor existentes. O prefab **Módulo de manutenção** aparece na bancada, em mãos e no quadro. **MaintenanceRun** move a representação em mãos para a câmera e alterna as três representações conforme o estado da peça.

| Componente | Responsabilidade |
|---|---|
| `MaintenanceCase` | Define os textos e a origem e o destino corretos no asset CasoManutencao. |
| `MaintenanceRun` | Controla a peça, os seletores e o teste. Ao energizar o quadro, abre o compartimento. A conclusão exige que `CompartmentRelease` tenha revelado o registro. |
| `MaintenanceStation` | Vincula cada collider interativo à ação configurada no Inspector. |
| `MaintenanceHud` | Exibe a meta, os seletores, o resultado da continuidade, o diagrama com J e as dicas com H. |
| `MaintenanceProgress` | Salva a descoberta uma vez na chave `TheLastSection.Manutencao.Record`. |

`SceneFlow` habilita Manutenção a partir do registro salvo da Bilheteria. Para ajustar a solução, sincronize **Required Source**, **Required Destination**, a linha do horário no diagrama e as placas **Entradas** e **Saídas**. Os textos de ajuda ficam em **Guidance**, no mesmo asset. [Pistas e dicas da Manutenção](../Docs/VALIDACAO_8_DICAS_MANUTENCAO.md)

## Depósito

Na v1.105, `CasoDeposito` define o mapa e três dicas para cada uma das cinco metas. `DepotHud` oferece **H** durante a exploração, **J** para consultar o mapa lido e um botão nativo para solicitar o próximo nível. No grupo **Passado**, edite **Placa · VAGA D-12** e **Placa · VAGA D-07** em conjunto com as correspondências do mapa. Os símbolos ativos ficam nas frentes e nos tampos das caixas. [Pistas e dicas do Depósito](../Docs/VALIDACAO_8_DICAS_DEPOSITO.md)

Em `Deposito.unity`, selecione **Estrutura do depósito** para editar a marca no piso e a placa da triagem. Em **Passado**, as faixas acompanham o eixo de cada vaga, as duas placas ficam nas faces internas das estantes e os cabeçalhos são filhos do mapa e da reposição. Em **Presente**, a verga, a faixa da passagem e a placa **Transferência** antecedem a etiqueta. Cada placa é uma instância de **Placa de orientação**. Ajuste seu texto no componente Text e a posição no Rect Transform. Os sete elementos adicionais são malhas sem Collider e o texto tem Raycast Target desmarcado. O [roteiro do mapa do Depósito](../Docs/VALIDACAO_3D_DEPOSITO.md) cobre as duas ordens de encaixe, a reposição e a transição.

**Deposito** reutiliza os prefabs **Jogador**, **Projetor** e os materiais URP. Na Hierarchy, **Estrutura do depósito** agrupa piso, teto e paredes compartilhadas. **Versões do depósito → Passado** contém o mapa, a reposição, duas caixas móveis e suas vagas. **Presente** contém a passagem, as caixas com colisão estática e a etiqueta.

O prefab **Marcador de carga** contém uma placa escura e o símbolo claro. A malha do símbolo é Cube para o quadrado, com override para Cylinder no círculo. As instâncias são filhas das caixas e das vagas e não acrescentam colisores. A pista em `CasoDeposito.asset` e o HUD usam as mesmas formas.

| Componente | Responsabilidade |
|---|---|
| `DepotCase` | Guarda a abertura, o mapa e a etiqueta no asset CasoDeposito. |
| `DepotCrateBay` | Aceita o Rigidbody vinculado com o centro na vaga e espaço para seu BoxCollider na posição final. Encaixa a caixa, move a correspondente do presente e acende a marca verde. |
| `DepotRun` | Conta vagas, controla as leituras e libera a conclusão no presente quando as duas caixas estão estacionadas. |
| `DepotStation` | Associa mapa, reposição e etiqueta aos colliders de interação. |
| `DepotHud` | Exibe objetivo, época, progresso, ações e consulta do mapa com J. |
| `DepotProgress` | Salva a descoberta em `TheLastSection.Deposito.Record`. |

O prefab **Caixa de arquivo** contém o modelo low poly. As instâncias são filhas dos objetos com BoxCollider. No passado, esses objetos têm Rigidbody e respondem ao `PushRigidbody` do jogador. Para alterar uma vaga, selecione-a no passado e confira o BoxCollider, **Crate**, **Present Crate** e **Parked Indicator**. A consulta de espaço usa o BoxCollider no mesmo objeto do Rigidbody. Ela ignora o trigger da vaga, a própria caixa e colisões desativadas pela configuração de física. O comando de reposição restaura as posições iniciais das duas épocas e limpa o aviso de obstrução. `SceneFlow` usa o registro salvo da Manutenção para habilitar o Depósito, e `MemoryArchive` apresenta a etiqueta quando salva.

## Corredor de Serviço

Em `CorredorServico.unity`, os objetos **Piso do posto de vigia** e **Placa · POSTO DE VIGIA** ficam em **Estrutura do corredor**. A placa **LANTERNA** fica no **Passado**. No **Presente**, três malhas compõem as faixas antes, durante e após a curva até o registro. As outras quatro placas identificam a curva, a porta interditada, a saída lateral e o registro. Edite as instâncias de **Placa de orientação** pelo Rect Transform e pelo conteúdo do Text. As quatro malhas são visuais e o texto tem Raycast Target desmarcado. Confira o [roteiro do mapa do Corredor de Serviço](../Docs/VALIDACAO_3E_CORREDOR.md) para verificar feixe, grade e avanço na Unity.

A cena **CorredorServico** tem um posto de vigia, um corredor principal e a saída lateral. **Versões do corredor → Passado** contém a lanterna da bancada e a porta fechada. **Presente** contém as três marcas, a luz de emergência e o registro. A grade integra a estrutura compartilhada.

| Componente | Responsabilidade |
|---|---|
| `PlayerFlashlight` | Acompanha o item selecionado no inventário, ativa o modelo em mãos e controla o Spot Light que é filho da câmera. Verifica alcance, ângulo e o primeiro collider atingido pelo feixe. |
| `CorridorMark` | Revela o símbolo sob o feixe e troca para o indicador verde quando a marca é registrada. |
| `CorridorRun` | Verifica a época, a ordem e os estados de leitura. Aciona o Animator ao registrar a última marca. |
| `CorridorStation` | Associa os colliders da lanterna, da ficha de ronda e do registro final às ações de interação. |
| `CorridorCase`, `CorridorHud` e `CorridorProgress` | Fornecem os textos de CasoCorredor, exibem objetivos e ajuda opcional e salvam o registro em `TheLastSection.Corredor.Record`. |

O prefab **Lanterna** contém o modelo low poly usado na bancada e em mãos. No prefab **Jogador**, em **Câmera → Equipamento da lanterna → Feixe da lanterna**, ajuste alcance, intensidade e abertura do componente **Light**. Em **Investigação do corredor**, a lista **Route** segue a ordem da ficha no asset **CasoCorredor**. Cada marca tem o próprio collider e as duas versões editáveis do símbolo. **J** consulta a ficha lida, e **H** abre três níveis de ajuda para cada meta. [Pistas e dicas do Corredor](../Docs/VALIDACAO_8_DICAS_CORREDOR.md)

### Inventário da campanha

`PlayerInventory` no prefab **Jogador** grava os IDs dos cinco itens na chave PlayerPrefs `TheLastSection.Inventory`. A leitura aceita o layout da v1.88 e inicia cada cena de mãos vazias. `LanternaInventario.asset` define o ID persistente `flashlight`. Nas quatro primeiras cenas, **Flashlight Available** fica desativado no Inspector e esconde a lanterna do inventário local. A disponibilidade retorna nas cenas seguintes. As ferramentas opcionais podem ser cadastradas no campo **Other Items** quando tiverem comportamento ou coleta implementados.

`InventoryControls` usa as ações **Slot1** a **Slot5**, **EmptyHands** e **ToggleFlashlight** no mapa **Player**. O prefab **InventarioHUD** recebe a referência do inventário de cada cena. Os textos e fundos podem ser ajustados no prefab. A barra se oculta durante pausas e leituras. [Roteiro de validação](../Docs/VALIDACAO_INVENTARIO.md)

A **Grade da saída lateral** reutiliza o Animator **Grade** e o clip **AbrirGrade**. O BoxCollider está na **Folha**, que se move entre os quadros 0, 15 e 51. O bloco acima da passagem esconde a folha aberta. A etiqueta do Depósito habilita a fase no menu, e o registro da saída é lido pelo arquivo **Memórias**.

## Sala 2

Em `Sala2.unity`, **Arquitetura da Sala 2** agrupa a passadeira, a área de observação e a placa da tela. Em **Passado**, a marca no piso leva à ficha e o cabeçalho e a placa são filhos de **Ficha de Helena**. Em **Presente**, **Console de projeção** contém as três placas dos comandos. **Registro do fotograma** contém a faixa de acesso, o cabeçalho e a placa de registro, habilitados com o objeto original no evento `CompleteReveal`. Edite posição e texto das instâncias de **Placa de orientação** no Inspector. As oito malhas novas são visuais e as placas ficam fora do raycast. O [roteiro do mapa da Sala 2](../Docs/VALIDACAO_3F_SALA2.md) registra os testes de enquadramento e a validação do clipe em jogo.

A cena **Sala2** contém a estrutura da sala, as fileiras de poltronas e o projetor de épocas já usado nas outras fases. **Versões da Sala 2 → Passado** contém a ficha de Helena. **Presente** reúne o console, a tela em Canvas World Space e o registro final.

| Componente | Responsabilidade |
|---|---|
| `ScreeningCase` | Armazena ficha, dicas, ajustes da solução e as três texturas no asset CasoSala2. |
| `ScreeningProjection` | Controla os seletores e escolhe a textura. Aciona os Animators e disponibiliza o registro pelo evento do clipe. |
| `ScreeningRun` | Coordena leituras, consulta com J, restrições de época e conclusão. |
| `ScreeningStation` | Liga o BoxCollider da ficha, de cada controle ou do registro à ação correspondente. |
| `ScreeningHud` | Exibe ajustes, objetivo, ajuda opcional e a imagem recuperada no resultado. |
| `ScreeningProgress` | Salva a descoberta em `TheLastSection.Sala2.Record`. |

Para mudar a solução, ajuste **Required Lens** e **Required Frame** em **CasoSala2** e sincronize a ficha, as dicas diretas e as duas instâncias de **Placa de orientação** no **Console de projeção**. Os três PNGs em **Textures → Sala2** alimentam as respostas da projeção. A textura da entrega também aparece no resultado e em **Memórias**. [Pistas e dicas da Sala 2](../Docs/VALIDACAO_8_DICAS_SALA2.md)

No prefab **Projetor_de_Fotogramas_Sala2**, abra **Window → Animation → Animation** e selecione **ProjetarFotogramaSala2**. A trilha **Folha → Position.y** vai de 0,22 a 0,56 m em sete chaves. A folha carrega a chapa e o rebite. O grupo **Guias do obturador** contém dois trilhos e os respectivos suportes e batentes fixos.

Em **Fotograma projetado**, edite **RevelarFotogramaSala2**. O comando **Projetar** inicia **Abrir** no obturador e **Revelar** no controller `ProjecaoSala2`. A curva **Canvas Group → Alpha** fica em zero até o quadro 22 e chega a 1 no quadro 50. O evento `CompleteReveal` no quadro 53 libera o registro quando o resultado está em **Revealing**. Os dois Animators conservam o progresso ao desativar o grupo Presente durante uma troca de época. [Curvas e validação](../Docs/VALIDACAO_9_OBTURADOR_SALA2.md)

- [Curvas e keyframes na janela Animation](https://docs.unity3d.com/6000.0/Documentation/Manual/animeditor-AnimationCurves.html)

## Saguão

Em `Saguao.unity`, **Arquitetura do saguão** contém o prefab **Balcão de recepção**, os pisos das duas áreas de espera e o grupo **Acesso administrativo**. Edite os materiais e os Box Colliders do corpo e do tampo no prefab. As seis placas são instâncias de **Placa de orientação**. No **Presente**, o cabeçalho e a placa do mural pertencem a **Mural do relatório**, e o painel e a placa da mesa pertencem a **Mesa de comparação**. No **Passado**, a faixa à esquerda se une ao piso da espera. O fundo administrativo usa a parede existente. A troca para a cena seguinte usa **Próxima fase** no resultado. Consulte o [roteiro do mapa do Saguão](../Docs/VALIDACAO_3G_SAGUAO.md).

A cena **Saguao** reutiliza o jogador, o projetor e o fotograma da Sala 2. **Versões do saguão → Passado** contém Marta. **Presente** contém o relatório e a mesa. O **Totem de programação** tem um **Lobby Station** ligado ao BoxCollider do prefab compartilhado pelas duas épocas. [Pistas e dicas do Saguão](../Docs/VALIDACAO_8_DICAS_SAGUAO.md)

| Componente | Responsabilidade |
|---|---|
| `LobbyCase` | Guarda a abertura, as três fontes, o recibo, os textos de ajuda e a conclusão em CasoSaguao. Referencia CasoSala2 para consultar o fotograma. |
| `LobbyRun` | Registra as leituras, verifica a época, habilita a comparação e valida a opção escolhida. |
| `LobbyStation` | Encaminha as ações do mural, de Marta, do totem, do recibo e da mesa. |
| `LobbyHud` | Exibe o objetivo, a consulta com J, as escolhas e a ajuda com H. Restaura a seleção ao retornar da ajuda para a comparação. |
| `LobbyProgress` | Salva o depoimento em `TheLastSection.Saguao.Record`. |

Na v1.116, `LobbyRun` dispara **MostrarIngresso** ao aceitar o depoimento de Marta no Passado. No prefab **Espectadora Marta**, o Animator **Marta** alterna entre **Marta_Aguardar** e **GestoMarta** sobre o rig Blender. **LobbyHud** apresenta a conversa no cartão inferior. [Modelo, clipes e validação](../Docs/VALIDACAO_9_MARTA.md)

Os botões de **Comparação de fontes** passam os valores 0, 1 e 2 a **SelectConclusion**. O valor 2 corresponde a **Replacement** em `LobbyConclusion`. A navegação explícita conecta as três respostas, **Dicas** e **Voltar**. O menu de pausa recebe o foco enquanto a exploração está suspensa. O registro da Sala 2 habilita a fase no menu. A conclusão inclui uma página textual em **Memórias**, depois da página ilustrada da Sala 2.

## Administração

Em `Administracao.unity`, **Arquitetura da administração** contém uma instância do **Balcão de recepção**. As faixas se unem à passadeira nos grupos **Passado** e **Presente**. As instâncias de **Placa de orientação** ficam sob as estações que identificam, com a placa da recepção na arquitetura compartilhada. Sob **Cópia do protocolo**, ajuste a faixa de leitura e o grupo **Protocolo sobre a pilha**. O grupo desloca só a folha e suas linhas em relação ao colisor da cópia. A faixa, a pilha e a folha aparecem quando `AdministrationRun` ativa a cópia. O [roteiro do mapa da Administração](../Docs/VALIDACAO_3H_ADMINISTRACAO.md) cobre a validação da gaveta na Unity.

A cena **Administracao** reutiliza o jogador e o projetor. **Versões da administração → Passado** contém a ordem de recolhimento. **Presente** contém os outros dois documentos, o quadro e o armário. Os documentos e estações usam BoxColliders para interação.

| Componente | Responsabilidade |
|---|---|
| `AdministrationCase` | Armazena os documentos, as hipóteses, as dicas, a abertura e o protocolo em CasoAdministracao. |
| `AdministrationRun` | Registra leituras por época, valida cronologia e conclusão e ativa o protocolo ao fim do estado `Base Layer.Abrir`. |
| `AdministrationStation` | Liga cada collider à ação configurada no Inspector. |
| `AdministrationHud` | Exibe os documentos com J, as dicas com H e as escolhas. Restaura a seleção ao retornar ao quadro. |
| `AdministrationProgress` | Salva a conclusão em `TheLastSection.Administracao.Record`. |

Os botões passam 0, 1 e 2 a **SelectBoardOption**. Na primeira etapa correspondem à ordem, ao controle da rede e ao relatório. Na segunda correspondem às três hipóteses de **CasoAdministracao**. O prefab **Gaveta de protocolo** usa **GavetaDaAdministracao** e o clipe **AbrirGavetaAdministracao**. **Folha → Position.z** tem chaves nos quadros 0, 4, 13, 27, 37 e 48. A pilha e a mira acompanham a folha. O fim do curso ativa o ponto de leitura e a faixa fixa no chão. O Animator preserva o estado ao trocar de época. [Gaveta e protocolo](../Docs/VALIDACAO_9_GAVETA_ADMINISTRACAO.md) A navegação do quadro pula documentos já inseridos e conecta **Dicas**, **Documentos** e **Voltar**. [Pistas e dicas da Administração](../Docs/VALIDACAO_8_DICAS_ADMINISTRACAO.md)

## Cobertura e sinalização da Cabine

Em `CinemaPrototipo`, o objeto **Teto acústico** pertence a **Estrutura e colisões** e começa a 3,50 m do piso. O BoxCollider fica acima do alcance nominal do salto. O renderer do teto recebe sombras e mantém o preenchimento direcional existente ao ficar com **Cast Shadows** desligado. A **Verga da porta técnica** tem malha com profundidade de 0,50 m. O tamanho local do BoxCollider compensa a escala e conserva profundidade física de 0,29 m.

O prefab **Placa de orientação** usa Canvas em World Space, Image e Text com Liberation Sans. O texto é alterado no filho **Texto**. As placas têm eventos e raycast desativados. Em **Estrutura e colisões** ficam Projeção e Cabine. As outras quatro pertencem à hierarquia do Presente.

## Arquivo Fechado

Em `ArquivoFechado.unity`, **Estrutura do arquivo** reúne a chegada, a bancada do catálogo, os acervos laterais e a galeria de conferência. Os seis FBX têm prefabs com materiais Toon e colisores de mobiliário. A moldura acompanha os armários do Passado e do Presente. A faixa de acesso ao leitor fica à esquerda. A faixa e a placa de coleta são filhas de **Rolo B** e aparecem quando o evento `RevealContents` ativa o objeto. [Arquivo Fechado ampliado](../Docs/VALIDACAO_7_ARQUIVO.md)

A cena **ArquivoFechado** reutiliza o jogador e o projetor. **Versões do arquivo → Passado** contém a ficha e os porta-rolos interativos. **Presente** contém o armário espelhado, o leitor e o compartimento.

| Componente | Responsabilidade |
|---|---|
| `ArchiveCase` | Guarda a ficha, as dicas, a sequência das posições e a sequência esperada de símbolos em CasoArquivo. |
| `ArchiveRun` | Aplica as trocas, mantém a disposição nas duas épocas, valida o leitor e impede novas trocas depois da aceitação. Quando o compartimento libera o rolo B, permite a coleta no Presente. |
| `ArchiveSlotDisplay` | Mostra o símbolo e o indicador de seleção no prefab Porta-rolos de arquivo. |
| `ArchiveStation` | Liga cada BoxCollider à sua ação e ao índice do porta-rolos no Inspector. |
| `ArchiveHud` | Exibe a disposição, a ficha e o progresso da abertura. Restaura o foco dos botões de resultado fora da pausa. |
| `ArchiveProgress` | Salva a coleta em `TheLastSection.Arquivo.Record`. |

Em **Investigação do arquivo**, as listas **Past Slots** e **Present Slots** seguem a ordem física das posições 1, 2 e 3. Em **CasoArquivo**, os campos **First/Second/Third Position** configuram a sequência do leitor e **First/Second/Third Marker** definem o símbolo esperado em cada leitura. Use cada posição e cada símbolo uma vez e atualize a ficha, as dicas diretas e o GDD. **Reader Order Label**, no HUD, recebe do mesmo asset o texto da placa. [Pistas e dicas do Arquivo Fechado](../Docs/VALIDACAO_8_DICAS_ARQUIVO.md)

No objeto **Compartimento do rolo B**, o Animator **Arquivo** aciona **AbrirArquivo**. A trilha **Folha → Position.y** tem chaves nos quadros 0, 4, 12, 25, 39, 50 e 57. A folha e o puxador levam BoxColliders. As guias, o alojamento e o apoio da lata ficam fixos na cena.

No quadro 4, **PlayAnimationSound** toca o efeito 3D no alojamento. Depois de a tampa parar no quadro 50, **RevealContents** chama **CompartmentRelease** no quadro 53. O campo **Contents** aponta para **Rolo B**, que inclui a faixa e é ativado pelo evento. O Animator conserva a posição ao desativar o Presente. [Clipes, medidas e validação](../Docs/VALIDACAO_9_TAMPA_ROLO_B.md)

## A Última Sessão

Em `UltimaSessao.unity`, **Sala principal do Cine Aurora** reúne o vestíbulo, a preparação, as poltronas, os corredores e o palco. A tela tem 9,60 × 5,40 m. O Canvas World Space de 640 × 360 unidades tem escala 0,015 e a câmera enquadra a tela e o letreiro. As bancadas e o mobiliário usam seis prefabs de modelos Blender. [A Última Sessão ampliada](../Docs/VALIDACAO_7_ULTIMA_SESSAO.md)

A cena **UltimaSessao** reutiliza os prefabs **Jogador**, **Projetor** e **Projetor de fotogramas**. As fileiras instanciam **Poltrona_da_Sala_Principal**. **Versões da sala principal → Passado** contém o rolo A e o comando de alinhamento. **Presente** contém os encaixes, o interruptor e a tela em Canvas World Space.

| Componente | Responsabilidade |
|---|---|
| `FinaleCase` | Guarda a máscara exigida, a orientação, os fotogramas, as legendas e as durações em CasoUltimaSessao. Reutiliza a anotação de CasoArquivo. |
| `FinaleRun` | Controla a coleta do rolo A, as três máscaras, a montagem A → B, a conferência e o encerramento. |
| `FinaleStation` | Associa cada BoxCollider a uma ação de investigação. |
| `FinaleScreening` | Troca para a câmera da tela, aciona o obturador e a entrada do primeiro fotograma e percorre a sequência do asset. |
| `FinaleHud` | Exibe a máscara atual, a anotação, a ajuda e o resultado. Inicializa as duas placas a partir do asset, alterna o HUD de investigação com as legendas e restaura o foco após a pausa. |
| `FinaleProgress` | Salva a memória final em `TheLastSection.UltimaSessao.Record` após a última imagem. |

Em **CasoUltimaSessao**, a lista **Shots** determina a ordem, a textura, a identificação, a legenda e o tempo de cada depoimento. A última textura é usada no arquivo de memórias. Para editar a abertura do obturador, selecione o projetor de fotogramas e abra o clip **AbrirObturador** na janela **Animation**.

Na Hierarchy de **UltimaSessao**, selecione **Fotograma exibido** e abra **Window → Animation → Animation → RevelarProjecaoFinal**. O estado **Revelar** do controller `ProjecaoFinal` anima **Canvas Group → Alpha** nos quadros 0, 22, 30, 46, 60 e 72, a 60 fps. A tela permanece escura até a objetiva ficar livre. `FinaleScreening` começa a contar a duração do primeiro depoimento quando a imagem fica visível por completo. A opacidade se mantém nos três cortes seguintes, e o tempo escalado preserva o estado durante a pausa. [Obturador final](../Docs/VALIDACAO_LOTE_V1_124.md#a-última-sessão)

## Menu e HUD da Cabine

Em **MenuPrincipal**, o Canvas **Menu principal** tem referência de **1920 × 1080**. O componente `MainMenuPhases` abre o painel **Seleção de fases** e devolve o foco a **Selecionar fase** ao fechar. `SceneFlow` alimenta o destino de **Continuar** e os avisos das fases bloqueadas a partir do progresso salvo.

Em **CinemaPrototipo**, os campos de `CinemaHud` referenciam `TMP_Text` na **Interface da partida**. O atlas estático **LiberationSans SDF** foi gerado a partir da fonte já incluída e inclui acentos do português. As duas telas usam Canvas em **Screen Space Overlay**. [Recursos e ensaio](../Docs/VALIDACAO_INTERFACE_V1_125.md)

## Leitura, pausa e resultado

Em **CinemaPrototipo → Interface da partida**, edite os cartões **Leitura** e **Resultado**. O texto e a quebra de linhas usam TextMeshPro. **Ações do resultado** centraliza os botões ativos com um Horizontal Layout Group. O script `CinemaHud` foca **Ir à Bilheteria** ou **Tentar novamente** ao abrir o resultado. O prefab **Menu de pausa** concentra o cartão e os três botões de todas as fases. [Capturas e validação](../Docs/VALIDACAO_PAINEIS_V1_126.md)

## Textos da campanha

Cada fase depois da Cabine usa componentes **TextMeshProUGUI** no Canvas principal. O atlas compartilhado é **LiberationSans SDF**, e o comando da mira usa o material **Contorno do comando**. Edite o tamanho, a faixa de ajuste automático e a quebra de linhas no Inspector. Em **UltimaSessao**, os campos **Title** e **Line** de `FinaleScreening` apontam para as legendas do Canvas. [Validação e capturas](../Docs/VALIDACAO_CAMPANHA_UI_V1_127.md)

## Telas auxiliares e transições

**Configuracoes.prefab** define vídeo, áudio e a navegação explícita entre os controles. Em **MenuPrincipal**, edite **Arquivo de memórias** e **Cartão de créditos**. Os prefabs **Transicao de epoca** e **InventarioHUD** usam o atlas Liberation Sans SDF. A transição usa o estado **Exibir** no Animator e o Canvas Group do cartão. [Validação e capturas](../Docs/VALIDACAO_TELAS_V1_128.md)

## Plano inicial de Novo Jogo

Em **CinemaPrototipo**, selecione **Plano de entrada da Cabine → Câmera do plano**. O Animator usa `PlanoEntradaCabine.anim` para mover e girar a câmera em 4,6 s. A **Abertura cinematográfica** fica no Canvas da Cabine, abaixo do menu de pausa. `CabinOpening` alterna a câmera e entrega o mesmo cartão de leitura após o fim ou o skip. [Plano e testes](../Docs/VALIDACAO_LOTE_V1_129.md)

## Abertura da Cabine

Na cena **CinemaPrototipo**, **Interface da partida → Leitura** contém o cartão de abertura e o objeto **Entrada do Cine Aurora**. O controller `AberturaCabine` toca `EntradaCineAurora` ao ativar o objeto. Selecione esse objeto e abra **Window → Animation → Animation** para editar os cinco keyframes de **Canvas Group → Alpha**, nos quadros 0, 9, 24, 45 e 63 a 60 FPS.

Edite **Opening Title** e **Opening Text** no componente `CinemaReadingPanel`, e o texto **Cine Aurora** no cartão. A abertura preserva a trava de leitura da fase. **Continuar** ou **Enter** fecha a leitura mesmo durante a transição. A animação acompanha o tempo da partida e é usada somente na abertura de cada tentativa da Cabine.

- [Curvas na janela Animation da Unity](https://docs.unity3d.com/6000.0/Documentation/Manual/animeditor-AnimationCurves.html)

## Menu de pausa

O prefab **Menu de pausa** fica como último filho do Canvas de interface em cada fase. O objeto **Painel de pausa** começa desativado. Os botões **Continuar**, **Configurações** e **Voltar ao menu principal** e suas ações são editáveis pelo Inspector. Cada instância referencia o **SceneFlow** da fase e usa o **EventSystem** da cena. A navegação explícita liga os botões pelas setas. A página **Configurações** mantém a partida pausada e devolve o foco a **Configurações** ao voltar.

`PauseMenu` guarda e restaura a escala de tempo e a pausa de áudio. Ao continuar, também restaura o cursor e a seleção anteriores, inclusive quando uma pista já estava aberta. Os componentes de exploração e leitura consultam o estado da pausa antes de processar teclas. O cronômetro e a exibição final suspendem seu avanço. O aviso de troca de época e o Animator da projeção final acompanham o tempo da partida. O retorno chama **SceneFlow.OpenMenu** após restaurar o tempo e o áudio.

- [Escala de tempo na Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Time-timeScale.html)
- [Pausa de áudio na Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioListener-pause.html)

## Página compartilhada de configurações

O prefab `Configuracoes` é usado na cena **MenuPrincipal** e dentro do prefab **Menu de pausa**. Edite os rótulos, controles e navegação nesse prefab para atualizar os dois acessos. Cada instância aponta para o componente **AudioVolumeSettings** de seu contexto. `MainMenuSettings` troca o painel de seleção de fases pela página e restaura o foco em **Configurações** ao voltar. O botão **Voltar** emite `BackRequested`, que cada menu recebe. **Esc** também fecha a página.

## Configurações de vídeo

O componente `DisplaySettingsMenu` controla a seleção e os rótulos da página. O serviço `DisplaySettings` aplica a resolução e o modo no executável Windows e grava as chaves `TheLastSection.Display.Resolution` e `TheLastSection.Display.Mode`. O executável carrega as preferências antes da primeira cena. O padrão nos Player Settings e no código é 1920 × 1080 em tela cheia sem bordas. O atalho de tela cheia do Player fica desativado para centralizar a mudança no menu.

As opções disponíveis são 1280 × 720, 1920 × 1080 e 3840 × 2160. Em janela, o menu verifica a área útil do monitor antes de aceitar a combinação. Se uma janela salva exceder a área útil em outro monitor, o jogo usa tela cheia sem bordas até o usuário aplicar uma escolha compatível. Na Game View, o menu permite testar a seleção e o salvamento. Para verificar a mudança de janela, use **Build And Run** no Windows.

- [Resolução da tela na Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Screen.SetResolution.html)

**Qualidade gráfica** alterna os níveis existentes em **Project Settings → Quality**. **Padrão** usa `PC`, com escala de renderização 1, sombras suaves e sombras de luzes adicionais. **Econômica** usa `Mobile`, com escala 0,8, sombras nítidas da luz principal, sem sombras de luzes adicionais ou oclusão de ambiente em espaço de tela do renderer PC. Ambos os níveis estão incluídos no build Standalone e são encontrados pelo nome. A resolução selecionada continua sendo a resolução de saída. Os dois Render Pipeline Assets usam `SampleSceneProfile.asset` como perfil de qualidade e o perfil `DefaultVolumeProfile.asset` como padrão global. Os recursos de APV ficam nas configurações globais da URP. Os dois níveis selecionam **Legacy Light Probes**.

**Pós-processamento** altera `UniversalAdditionalCameraData.renderPostProcessing` pelo componente `CameraPostProcessingPreference` no prefab **Jogador** e na **Câmera da exibição** de **UltimaSessao**. Desligar a opção retira bloom e vinheta nas duas épocas. A névoa sob `RenderSettings` e o sistema da lanterna continuam ativos. Os dois ajustes podem ser testados em Play Mode.

`GameGraphicsSettings` lê as chaves `TheLastSection.Graphics.ReducedQuality` e `TheLastSection.Graphics.PostProcessing`. **Aplicar** atualiza as preferências de vídeo e áudio e chama `PlayerPrefs.Save()` uma vez, após a validação da resolução e do modo. **Esc** e **Voltar** descartam as edições pendentes ao fechar a página.

- [Níveis de qualidade da Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/QualitySettings.SetQualityLevel.html)
- [Pós-processamento da câmera na URP](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/api/UnityEngine.Rendering.Universal.UniversalAdditionalCameraData.html)

## Configurações de áudio

O asset **Assets/TheLastSection/Audio/Mixagem.mixer** contém **Geral** e seus três filhos. **Música** recebe a trilha **Sala Vazia**, **Efeitos** recebe **Troca de Rolo** e os sons das ações, e **Ambiente** recebe os dois loops do prefab **Projetor**. A janela **Audio Mixer** expõe `MasterVolume`, `MusicVolume`, `EffectsVolume` e `AmbienceVolume`. Configure **Output** nas novas fontes com o grupo correspondente.

Na cena **MenuPrincipal** e no prefab **Menu de pausa**, `AudioVolumeSettings` restaura em `Start` as chaves com prefixo `TheLastSection.Audio.` e sufixos `Master`, `Music`, `Effects` e `Ambience`. Se Ambience ainda estiver ausente, o ganho vem de Effects. Os sliders do prefab **Configuracoes** usam valores de 0 a 1, convertidos para a faixa de −80 dB a 0 dB. **Aplicar** ajusta o mixer e grava as quatro preferências. Em pausa, o áudio volta na ação **Continuar**.

- [Parâmetros expostos no Audio Mixer da Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Audio.AudioMixer.SetFloat.html)

## Continuação da campanha

O botão **Continuar** de **MenuPrincipal** chama `SceneFlow.ContinueCampaign`. `CampaignProgress.FirstIncompletePhase` consulta as dez conclusões na ordem narrativa. `IsPhaseUnlocked` aplica essa ordem aos botões e aos métodos de abertura. A primeira fase pendente e as anteriores ficam acessíveis. Registros posteriores a uma lacuna permanecem armazenados e a campanha precisa completar a lacuna para liberar os acessos seguintes.

Nos resultados das nove primeiras fases, o prefab **Próxima fase** usa Button, Image e Text da Unity. Na cena, arraste seu Button para **Campaign Advance Button**, no `SceneFlow`. O componente usa o índice da cena em execução e exige que a sucessora esteja desbloqueada. O prefab da Cabine também está referenciado em **Next Phase Button**, no `CinemaHud`, para aparecer apenas após vitória. As demais fases exibem o prefab no grupo de resultado. **Jogar novamente** chama `ReplayPhase`, que usa a cena em execução. **Encerrar campanha** chama `OpenMenu` no epílogo da Última Sessão. No Inspector de `FinaleHud`, o campo **End Campaign Button** indica o foco inicial. A navegação explícita aponta à esquerda para **Jogar novamente** e à direita para **Encerrar campanha**. O mesmo componente valida o destino no build e ignora cliques posteriores à primeira solicitação aceita.

O atalho inicia uma tentativa da fase selecionada. O rótulo mostra o destino e **Do início da fase**. A conclusão das dez fases desativa **Continuar** e mostra **Campanha concluída**. O ensaio integrado conferiu o destino após a Cabine e a reabertura com as dez conclusões no mesmo perfil. [Validação da campanha](../Docs/VALIDACAO_8_PROGRESSAO_CAMPANHA.md). Para acrescentar uma fase, atualize a ordem de conclusões em `CampaignProgress`, os destinos em `NextCampaignPhase`, as referências de **SceneFlow**, o reset e a lista de cenas do perfil de build.

As dez chaves de progresso e o uso de PlayerPrefs são compatíveis com a base anterior. As funções de gravação de cada fase continuam idempotentes e a Cabine acumula a ficha opcional por bits. A repetição das páginas de Memórias reconstrói a lista após limpá-la. Consulte os testes isolados e as verificações de persistência nativa pendentes em [VALIDACAO_2C1](../Docs/VALIDACAO_2C1.md).

## Novo Jogo

Na cena **MenuPrincipal**, o componente `NewGameMenu` abre a confirmação, oculta o painel de seleção e coloca o foco em **Cancelar**. **Esc** e **Cancelar** fecham a confirmação e restauram o foco em **Novo Jogo**. O texto de aviso e os eventos dos botões estão nos objetos da cena e podem ser editados pelo Inspector.

**Reiniciar campanha** chama `CampaignProgress.Reset`. O método remove as dez chaves de campanha em `PlayerPrefs` usando as constantes dos responsáveis por cada fase, incluindo os registros opcionais armazenados no progresso da Cabine. O método salva as alterações uma vez e o menu chama `SceneFlow.PlayCinema`. As chaves de vídeo e áudio ficam preservadas. Se uma fase passar a usar outra chave de progresso, inclua-a nesse reset.

- [Exclusão de chaves PlayerPrefs na Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerPrefs.DeleteKey.html)

## Segredos e conquistas

`AchievementDefinition` guarda o ID, o nome, a descrição, o ícone, a regra e a meta. O catálogo `Resources/Conquistas.asset` determina a ordem das páginas. A gravação de uma memória reconcilia os marcos e salva o melhor valor por ID. Ao abrir o menu, a mesma reconciliação aproveita as memórias existentes e mantém o estado silencioso. **Além do balcão** usa `exploracao.alem-do-balcao` com o prefixo `TheLastSection.Achievements.` em PlayerPrefs. A ficha lê esse mesmo estado para ficar disponível até a primeira coleta. O reset de campanha usa suas chaves próprias.

A instância de **Ficha de cortesia** aponta para o aviso do Saguão. **ConquistaDescoberta** define por keyframes a opacidade, a entrada e a saída do cartão. O som está em **Efeitos**. O prefab **Aviso de conquista** recebe os marcos nas fases e apresenta desbloqueios simultâneos em sequência. No menu principal, `AchievementsMenu` mostra os totais, percorre as páginas e preserva o foco ao voltar. [Conquistas e validação](../Docs/VALIDACAO_CONQUISTAS_V1_134.md) [Segredo e validação](../Docs/VALIDACAO_SEGREDO_V1_133.md)

## Créditos e saída

Na cena **MenuPrincipal**, os textos da equipe ficam no **Cartão de créditos** e podem ser editados pelo Inspector. Atualize também a seção **Equipe** do GDD se alguma função mudar. `MainMenuCredits` abre a tela, seleciona **Voltar** e restaura o foco em **Créditos** quando o jogador usa **Voltar** ou **Esc**.

O botão **Sair** chama `SceneFlow.QuitGame`. No executável Windows, a ação encerra o jogo. No Editor, termina o Play Mode.

- [Encerramento do Player da Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application.Quit.html)

## Ambiências de época

Abra **Projetor** no Inspector. Os filhos **Aurora - Presente** e **Aurora - Passado** têm AudioSources 2D em loop. O prefab traz os clipes de oito segundos da Cabine. Nas demais fases, as instâncias substituem os clipes por pares de doze segundos em **Audio/Ambiencias**. Os volumes dos AudioSources definem os níveis de chegada da mistura. O componente `EraAmbience` inicia os loops conforme a época atual e responde ao evento `CinemaProjector.EraChanged`. O campo **Crossfade Seconds** define a duração da transição de uma época à outra. O padrão é 0,85 s. Uma nova troca durante a transição muda a direção a partir do volume atual.

Os pesos são senoidais e mantêm a soma dos quadrados em 1 ao longo da mistura. Os WAV PCM usam uma emenda com o mesmo valor nas duas pontas. A fonte de síntese dos pares da v1.131 está em `Arte/Audio/gerar-ambiencias.cjs`. A pausa interrompe a reprodução pelo AudioListener e congela a transição. [Medições e testes](../Docs/VALIDACAO_AUDIO_V1_130.md)

- [Pausa de áudio na Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioListener-pause.html)

## Luz da Sala 2 e de A Última Sessão

O componente `ProjectionLight` usa a luz pontual existente perto de cada tela. A intensidade configurada na Light representa a projeção completa. **Idle Intensity** define a penumbra. O componente lê a opacidade animada do fotograma em cada quadro, com penumbra enquanto a RawImage está desativada. Na Sala 2, a luz da tela pertence ao conjunto do Presente e se desativa inteira na troca para o Passado. As duas luzes usam os mesmos presets URP do restante da cena e têm sombras desativadas. [Atmosfera e validação](../Docs/VALIDACAO_ATMOSFERA_V1_131.md)

## Sons da porta técnica e das grades

Na cena `CinemaPrototipo`, selecione **Porta técnica** ou **Grade do corredor técnico**. Na cena `CorredorServico`, selecione **Grade da saída lateral**. Os três objetos têm `Animator`, `AudioSource` 3D e `AnimationSound` no mesmo GameObject. O grupo **Efeitos** recebe as fontes, com **Min Distance** de 3 e **Max Distance** de 13 unidades para a atenuação linear. **Volume** regula cada mecanismo separadamente.

Na janela **Animation**, os clipes `AbrirPortaTecnica` e `AbrirGradeCabine` têm um Animation Event nos quadros 4 e 6, respectivamente (60 fps). O marcador chama `AnimationSound.PlayAnimationSound` com o AudioClip que está no campo **Object**. A batida final e o decaimento estão no próprio áudio. Se a duração do movimento mudar, ajuste o ponto de disparo na janela **Animation** e revise a duração do áudio para alinhar a batida ao fim do movimento.

- [Animation Events na Unity](https://docs.unity.com/en-us/engine/6000.6/manual/animation-section/animation-mecanim/animation-clips/animation-editor-guide/script-animation-window-event)

## Sons de movimentação de Lia

O prefab **Jogador** reúne `PlayerMovementAudio` e um `AudioSource` de uso exclusivo para os sons de movimentação. O campo **Clips** contém quatro variações originais para concreto. **Wood**, **Carpet** e **Metal** definem sequências e aterrissagens próprias. A fonte é 2D e usa o grupo **Efeitos** no mixer.

O `FirstPersonController` mede quanto o jogador avançou no plano horizontal após `CharacterController.Move`, quando havia entrada de movimento e contato com o chão durante o quadro. `PlayerMovementAudio` soma essa distância em `LateUpdate`. Empurrar contra uma parede ou permanecer no ar não acumula passos. A pausa suspende o áudio e a contagem da distância.

`FootstepSurface` indica o material. Com **Overlay** desmarcado, associe o componente ao mesmo objeto do colisor. Para uma passadeira sem colisor, marque **Overlay** no objeto da malha cúbica, com seus eixos locais alinhados à superfície. O teste usa a área horizontal definida pela escala local da malha e só aceita revestimentos até 10 cm acima do contato real. Entre revestimentos sobrepostos, vale o de maior altura. Sem marcação, o sistema usa concreto. [Passos e validação](../Docs/VALIDACAO_PASSOS_V1_132.md)

Os campos **Walk Step Distance**, **Sprint Step Distance** e **Crouch Step Distance** controlam a distância por passo. Com as velocidades do prefab, os intervalos em piso plano são aproximadamente 0,43 s, 0,29 s e 0,62 s, respectivamente. Os campos **Gain** regulam a intensidade por postura.

O `FirstPersonController` emite `Jumped` ao iniciar um salto válido e `Landed` no primeiro contato com o chão durante uma descida, com a velocidade vertical de chegada. A acomodação inicial da cápsula é ignorada. O campo **Jump Clip** recebe a impulsão. A chegada usa o clipe **Landing** da superfície e recorre a **Landing Clip** para concreto ou configuração incompleta. Os campos **Gain** regulam os níveis. **Minimum Landing Speed** define o limiar de impacto e **Full Landing Speed** estabelece a velocidade para o volume máximo. Os valores iniciais são 4 e 8 unidades por segundo.

- [Movimento e colisões do CharacterController](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/CharacterController.Move.html)
- [Velocidade do CharacterController](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/CharacterController-velocity.html)

## Sons de coleta da Cabine

Em `CinemaPrototipo`, selecione **Estado da partida**. O componente `CabinPickupAudio` recebe os eventos `KeyCollected` e `FragmentCollected`, emitidos pelo `CinemaRun` depois de atualizar a chave ou a pontuação. As coletas recusadas não emitem eventos.

O `AudioSource` 2D do mesmo objeto usa o grupo **Efeitos**. A fonte permanece ativa quando o prefab coletado é desativado. Use **Key Clip**, **Fragment Clip** e seus campos **Gain** para ajustar os sons pelo Inspector.

## Sons do painel de projeção

Abra o prefab **Painel de projeção** no Inspector. O componente `ProjectionPanelAudio` tem os campos **Accepted Clip** e **Rejected Clip**. A fonte 2D do mesmo objeto usa o grupo **Efeitos**. Ajuste o nível no campo **Volume** do `AudioSource`.

O `ProjectionPanel` emite `SequenceRejected` após zerar uma ordem incorreta e `ProjectionRestored` após restaurar a projeção e abrir o compartimento. Cada novo aviso substitui a reprodução anterior do painel. O som de coleta do fragmento tem sua própria fonte.

## Sons de vitória e derrota na Cabine

Em `CinemaPrototipo`, selecione **Estado da partida**. O componente `CabinResultAudio` usa a mesma fonte 2D das coletas, ligada ao grupo **Efeitos**. Os campos **Victory Clip**, **Defeat Clip** e **Gain** configuram os sons no Inspector.

O `CinemaRun` emite `Finished` após atualizar o estado, desabilitar o controle e registrar a vitória quando aplicável. O áudio começa nesse momento, junto à apresentação do resultado no HUD.

## Navegação em Memórias

`MemoryArchive` oculta o painel de seleção de fases ao abrir o arquivo e direciona o foco para **Voltar**. Os três botões do arquivo usam navegação horizontal no Inspector. Se **Anterior** ou **Próxima** perder disponibilidade enquanto está em foco, a seleção volta para **Voltar**. Ao fechar o arquivo, o painel de seleção volta e recupera o foco anterior.

## Aviso de troca de época

O prefab **Transição de época** fica sob o Canvas das dez fases, atrás das interfaces de leitura e resultado. **EraTransition** recebe o evento **EraChanged** de **CinemaProjector** após a troca dos objetos da cena. Cada instância referencia o projetor e o componente **PlayerInteraction** da fase. O aviso some quando a interação do jogador é desativada.

No Inspector do prefab, ajuste **Past Color**, **Present Color**, **Past Background**, **Present Background** e a curva **Opacity**. A curva usa tempo normalizado entre 0 e 1. Em **Window → Animation → Animation**, selecione o clip **ExibirEpoca** para editar a escala do cartão nos quadros 0, 12, 20, 63 e 87 a 60 FPS. A duração do clip define o tempo do aviso. O **CanvasGroup** deixa os cliques passarem pela interface.

## Prova visual na Cabine

O shader `CinemaToon.shader` expõe cor base, emissão, preenchimento e dois limiares que separam três faixas de luz. O passe direto percorre luzes da URP nos renderers Forward e Forward+. Os passes ShadowCaster, DepthOnly e DepthNormals participam de sombras, profundidade e normais. Na cena `CinemaPrototipo`, ajuste os materiais na pasta `Materials/Cabine`. As instâncias na cena usam overrides. O foco do Passado usa Spot Light com ângulo de 66° para observar o mesmo tipo de feixe usado pela lanterna. Padrão mantém sombra de luz adicional e Econômica mantém a sombra da luz principal, conforme os dois assets da URP do projeto.

A câmera do jogador nessa cena tem `CabinEraCamera` com a referência ao projetor. `CabinMonochromeFeature` reutiliza o Full Screen Pass da URP nos assets `PC_Renderer` e `Mobile_Renderer`. O passe é inserido após o pós-processamento da câmera quando a época é Passado. Ele converte a imagem de câmera para tons de cinza e usa o contraste do material `Cabine - Preto e branco`. O HUD Screen Space Overlay permanece separado. O cartão de troca do Passado tem override próprio em cinza. Na v1.66, a classe define `fetchColorBuffer` ao enfileirar o passe da Cabine no Passado. A migração da URP pode derivar esse campo de `requirements` e desabilitar a cópia em um asset mais antigo. O [roteiro da prova visual](../Docs/VALIDACAO_4A_CABINE.md) descreve as verificações e o custo a medir no Profiler.

## Kit Low-Poly do Cine Aurora

As malhas nativas estão em `Assets/TheLastSection/Arts/KitCinema`. Os prefabs correspondentes ficam em `Assets/TheLastSection/Prefabs/KitCinema`. Cada peça referencia partes com `MeshFilter` e `MeshRenderer` próprios e compartilha materiais Toon da Cabine. Os `BoxCollider` ficam em filhos separados das malhas, para permitir ajustes independentes.

Os eixos das bobinas são pivôs próprios no prefab, disponíveis para futuros clips. A cena `Assets/TheLastSection/Scenes/KitCinema.unity` serve para inspeção no Editor. As fontes OBJ e MTL estão em `Arte/KitCinema`. [Dimensões, pivôs e roteiro de validação](../Docs/VALIDACAO_4B_KIT.md)

Na Cabine, as 12 instâncias usam o `BoxCollider` da nova poltrona com as mesmas medidas e camada da original. Os colisores do pórtico e da rebobinadeira ficam desativados por override de cena. O primeiro pertence ao grupo **Passado** e mantém o vão da alvenaria. A segunda é filha de **Compartimento de Helena**, fora do volume da animação da tampa. O cartaz pertence à estrutura compartilhada. [Roteiro da integração](../Docs/VALIDACAO_4C_CABINE.md)

Na Bilheteria, os materiais Toon usam overrides na cena e nas instâncias de prefabs. Os dois focos existentes destacam o mapa no Passado e as gavetas no Presente. A câmera do jogador usa o mesmo `CabinEraCamera`, com referência ao projetor da Bilheteria. O componente aciona o passe monocromático já registrado nos dois renderers. [Roteiro da Bilheteria](../Docs/VALIDACAO_4C_BILHETERIA.md)

Na Manutenção, as peças e os overrides Toon ficam em `Manutencao.unity`. O pórtico compartilhado usa os três BoxColliders do prefab. A rebobinadeira é filha do grupo **Passado**, com seus colisores desativados na instância. A câmera usa `CabinEraCamera` com o projetor local. Os focos existentes foram ajustados para iluminar a bancada e o quadro nas épocas correspondentes. [Roteiro da Manutenção](../Docs/VALIDACAO_4C_MANUTENCAO.md)

No Depósito, o pórtico e seus três BoxColliders ficam no **Presente**, junto às paredes da Passagem. A rebobinadeira é decorativa e aparece sobre a estante do **Passado**. Os materiais Toon usam overrides na cena, e os overrides de malha dos círculos continuam nos marcadores correspondentes. A câmera usa `CabinEraCamera` com o projetor do Depósito. [Roteiro do Depósito](../Docs/VALIDACAO_4C_DEPOSITO.md)

No Corredor, a luz direcional de preenchimento fica no grupo **Presente**. A lanterna continua usando sua luz Spot e o raio de interação original. O pórtico e a rebobinadeira têm seus BoxColliders desativados nas instâncias. O pórtico fica depois da folha da grade e a câmera reutiliza o passe monocromático. [Roteiro do Corredor](../Docs/VALIDACAO_4C_CORREDOR.md)

Na Sala 2, as instâncias de `Poltrona Aurora` usam os mesmos volumes de colisão nas três fileiras. O pórtico tem os BoxColliders do prefab ativos. A rebobinadeira é decorativa no **Presente**. O `RawImage` do fotograma usa o Canvas em World Space, e o evento `CompleteReveal` ativa o registro e sua sinalização. A câmera usa `CabinEraCamera` com o projetor temporal da entrada. [Roteiro da Sala 2](../Docs/VALIDACAO_4C_SALA2.md)

No Saguão, o pórtico e as duas poltronas usam os BoxColliders dos prefabs. A rebobinadeira fica no grupo **Passado**, no tampo do balcão. Os overrides Toon usam a paleta comum e mantêm as referências próprias do casaco e da pele de Marta. A câmera usa `CabinEraCamera` com o projetor local. [Roteiro do Saguão](../Docs/VALIDACAO_4C_SAGUAO.md)

Na Administração, `CabinEraCamera` acompanha o projetor da cena. A paleta compartilhada fornece materiais Toon para 112 MeshRenderers e 28 slots de prefabs. O pórtico pertence ao grupo **Presente**, com os três BoxColliders do prefab. A rebobinadeira fica no grupo **Passado**, com os dois BoxColliders desativados no Inspector dessa instância. O cartaz e a poltrona ficam no grupo comum. A gaveta preserva o Animator, os keyframes e o vínculo de revelação da cópia. [Roteiro da Administração](../Docs/VALIDACAO_4C_ADMINISTRACAO.md)

No Arquivo Fechado, `CabinEraCamera` acompanha o projetor local. O pórtico, a moldura e a poltrona ficam no grupo comum, e a rebobinadeira fica no Passado com os dois BoxColliders desativados nessa instância. Os 106 MeshRenderers da cena e 83 slots de prefabs usam a paleta Toon. Os porta-rolos mantêm os símbolos geométricos e o clipe `AbrirArquivo` mantém os keyframes e o evento `RevealContents`. [Roteiro do Arquivo Fechado](../Docs/VALIDACAO_4C_ARQUIVO.md)

Em A Última Sessão, `CabinEraCamera` acompanha o projetor temporal na câmera de exploração. A câmera da exibição, o Canvas dos fotogramas e os Animators conservam seus vínculos. As 24 poltronas Aurora reproduzem os volumes de colisão das instâncias anteriores. Os BoxColliders dos batentes do novo pórtico foram ajustados no Inspector da instância. A rebobinadeira não tem colisão ativa nessa bancada. [Roteiro de A Última Sessão](../Docs/VALIDACAO_4C_ULTIMA_SESSAO.md)

## Iluminação das épocas

Nas dez cenas, os objetos **Passado** e **Presente** têm um filho **Iluminação da época**. O projetor ativa o grupo da época junto com os objetos correspondentes. Cada grupo tem um **Spot Light** com **Soft Shadows** apontado para um ponto de investigação. O **Directional Light** dá preenchimento de baixa intensidade. No Presente do Corredor de Serviço, o grupo contém somente o foco voltado para o registro da saída lateral.

Para ajustar uma cena, abra o grupo da época no Inspector e edite **Color**, **Intensity**, **Range** e **Spot Angle**. As luzes da lanterna, do circuito de manutenção e do alinhamento da Última Sessão continuam nos respectivos objetos de jogabilidade. A configuração PC usa **PC_RPAsset** para sombras das luzes adicionais e sombras suaves. A configuração Mobile mantém os focos e usa a configuração de sombras do próprio pipeline.

- [Referência do componente Light na URP](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/light-component.html)

## Edição e manutenção

- Ajuste velocidades de caminhada, corrida e agachamento, altura do salto e sensibilidade no prefab **Jogador**. O agachamento mantém os pés na mesma altura e testa espaço acima da cápsula ao levantar.
- Na instância **Projetor**, confira **Present Set**, **Past Set** e **Initial Era**. O AudioSource da troca pertence ao prefab.
- Em **Estado da partida**, edite **Duration Seconds** e use **Required Fragments** de acordo com o número de fragmentos na fase.
- Nas instâncias de **Fragmento de filme**, vincule **Estado da partida**. O trigger com Rigidbody cinemático detecta entrada ou permanência, com coleta única. Na instância **Fragmento final**, os overrides do BoxCollider estendem o alcance para a frente do compartimento.
- No prefab **Carrinho de rolos**, ajuste massa e amortecimento. O BoxCollider usa o material físico **Rolagem do carrinho**, com atrito estático 0,12 e dinâmico 0,10. A força por contato fica no prefab **Jogador**.
- Em **Placa de pressão**, confira o carrinho aceito, o Animator e a superfície da placa. O BoxCollider fica na **Folha** da grade, movida pelo clipe **AbrirGradeCabine**. O HUD lê a borda inferior do colisor e mostra a abertura até a folga chegar a 1,82 m.
- Na instância **Chave da cabine**, vincule **Estado da partida**. Em **Porta técnica**, confira o Animator, o BoxCollider e o estado da partida.
- Na instância **Painel de projeção**, configure **First**, **Second** e **Third**. Cruze as marcas do programa com a ordem da placa para conferir a combinação e atualize também a ajuda direta em **OrientacaoCabine**. Confira as referências do estado da partida, Animator, BoxCollider da tampa e grupo de conteúdo.
- No prefab **Programa de sessão**, edite **Title** e **Content**. Na instância do passado, vincule **Reader** ao componente **CinemaReadingPanel** da interface.
- Em **Content → MemoriaCabine**, edite o título e o texto da memória e da ficha. A vitória, a leitura da ficha e o arquivo do menu usam esse asset. O programa continua sendo a pista consultada com J.
- Na **Interface da partida**, edite **Opening Title** e **Opening Text** para alterar a abertura. Mantenha os textos jogáveis sincronizados com o [GDD](GDD.md#história-do-jogo).
- Atribua **LiberationSans** no campo **Font** ao criar um texto Unity UI nas cenas. A referência à fonte local é serializada no componente Text.
- Mantenha os `.meta` junto dos assets.

## Atmosfera das épocas

Em cada fase, abra **Passado** ou **Presente → Iluminação da época → Atmosfera do Passado** ou **Atmosfera do Presente**. A instância de **Volume de atmosfera** tem um Volume global na camada **Default**. O projetor ativa o grupo de uma época por vez, e o Volume acompanha o estado desse grupo. Para alterar vinheta e bloom em todas as fases, edite o perfil correspondente em `Assets/TheLastSection/Atmosphere`. Os dois perfis usam bloom em um quarto da resolução com até quatro iterações. O override de Tonemapping em **None** mantém o tratamento de cor das cenas anterior ao pós-processamento.

O componente `EraFog` do prefab **Projetor** lê a época inicial e responde a `CinemaProjector.EraChanged`. A cor e as distâncias estão no Inspector. A névoa é linear e começa a 6 m no Presente e 8 m no Passado. O Presente está salvo em **Lighting → Environment → Fog** nas cenas da campanha para a prévia do editor e para incluir a variante linear no build. Ao alterar o padrão do Presente no prefab, atualize também a prévia das cenas.

O pós-processamento está habilitado na câmera do prefab **Jogador** e na **Câmera da exibição** em `UltimaSessao`. Na aba Game, use **Play** e troque o rolo para conferir os efeitos em cada época.

- [Volumes na URP](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/volumes-landing-page.html)
- [Inspector da câmera na URP](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/camera-component-reference.html)

## Progresso da cabine

A tentativa guarda em memória o programa descoberto, a ficha lida, o cronômetro e os demais estados da cena. `PhaseOneProgress` usa a chave `TheLastSection.Cabine.Progress` para salvar a memória e a ficha em um único valor. Cada vitória acumula os desbloqueios existentes. A derrota e o reinício preservam o arquivo já conquistado.

## Keyframes na Unity

Selecione **Porta técnica**, **Grade do corredor técnico** ou **Compartimento de Helena** na Hierarchy. Abra **Window → Animation → Animation** e selecione o clip de abertura correspondente. A trilha **Folha → Position** tem seis keyframes na porta e na grade, e três no compartimento. Os clipes usam 60 fps.

| Clip | Quadros | Altura local da folha |
|---|---|---|
| `AbrirPortaTecnica` | 0, 4, 12, 27, 43 e 54 | 1,15 → 1,15 → 1,33 → 2,70 → 3,53 → 3,57 |
| `AbrirGradeCabine` | 0, 6, 15, 31, 48 e 66 | 1,24 → 1,24 → 1,46 → 2,65 → 3,60 → 3,82 |
| `AbrirCompartimento` | 0, 4, 12, 26, 40, 52 e 57 | 0,67 → 1,83 |

Na Bilheteria, selecione uma gaveta e abra **AbrirGavetaBilheteria** na janela Animation. **Folha → Position.z** tem chaves em 0, 3, 10, 22, 33 e 42, com curso de 0,46 m. O som usa o grupo **Efeitos** e começa no quadro 3. [Gavetas da Bilheteria](../Docs/VALIDACAO_9_GAVETAS_BILHETERIA.md)

Na Manutenção, selecione **Compartimento do registro** e abra **AbrirPainelManutencao**. A trilha **Folha → Position.y** tem chaves nos quadros **0, 4, 13, 28, 43, 56 e 63**. O deslocamento local vai de **0 a 1,43 m**, a partir da altura de repouso de **1,16 m**. **Tampa** e **Friso da tampa** levam seus BoxColliders. As guias e o alojamento ficam fixos.

O evento `PlayAnimationSound` toca o efeito 3D na base do alojamento no quadro 4. O evento `RevealContents` chama `CompartmentRelease` no quadro 59, depois de a tampa parar no quadro 56. **Registro de continuidade** fica dentro do compartimento e o Animator conserva a posição quando o Presente é desativado. [Tampa da Manutenção](../Docs/VALIDACAO_9_TAMPA_MANUTENCAO.md)

O Animator aciona o estado **Abrir** após o evento de jogabilidade. A posição inicial do objeto **Folha** corresponde ao primeiro keyframe.

Na Cabine, **Folha** carrega a chapa e o puxador com dois colisores. **AbrirCompartimento** toca o efeito no quadro 7 e dá **1,16 m** de curso. A tampa para no quadro 52 e `RevealFragment` ativa a coleta por contato no quadro 55. Porta e compartimento preservam a pose quando o Presente é desativado. [Tampa de Helena](../Docs/VALIDACAO_LOTE_V1_124.md#cabine)

### Rolos do projetor temporal

No prefab **Projetor**, `ProjectorReelAnimation` escuta `CinemaProjector.EraChanged` e ativa o trigger **GirarRolos**. A transição **Parado → Girar** consome o trigger. O clipe dura **0,95 s** e volta a **Parado** no fim. Se houver outra troca enquanto o giro está em curso, o trigger fica pendente até a volta terminar. `CinemaProjector` efetua a troca e toca o som espacial na carcaça ao aceitar a interação. [Rolos e validação](../Docs/VALIDACAO_9_ROLOS_PROJETOR.md)

Para editar, abra o prefab **Projetor**, selecione a raiz e escolha **Window → Animation → Animation → GirarRolosProjetor**. As trilhas **Rolo esquerdo/Eixo** e **Rolo direito/Eixo** animam a rotação local **Y** a 60 fps. O rolo esquerdo tem chaves nos quadros 0, 6, 13, 28, 43, 52 e 57. O direito usa 0, 5, 11, 25, 39, 50 e 57. Cada rolo completa uma volta, em sentidos opostos. Os colliders ficam nos objetos **Rolo esquerdo** e **Rolo direito**, enquanto as malhas e as marcas giram nos filhos **Eixo**.

- [Rotação nos clips de animação da Unity](https://docs.unity3d.com/6000.0/Documentation/Manual/AnimationRotate.html)

## Execução e build

Abra `MenuPrincipal` e use **Play**. O [README](../README.md#instalação-e-execução) tem o percurso de teste.

Para compilar, abra **File → Build Profiles**, selecione **Windows** e a arquitetura **Intel 64-bit**. Confira a ordem das cenas `MenuPrincipal`, `CinemaPrototipo`, `Bilheteria`, `Manutencao`, `Deposito`, `CorredorServico`, `Sala2`, `Saguao`, `Administracao`, `ArquivoFechado` e `UltimaSessao`. Use **Build And Run** e salve em `Builds/Windows/TheLastSection.exe`. Mantenha a pasta de saída completa da Unity e confira o percurso, os áudios e os reinícios no executável.

O projeto-fonte da apresentação inclui `Assets`, `Packages`, `ProjectSettings`, os `.meta`, o README e os três documentos. A pasta de saída da build fica separada do código-fonte.

## Modelo da personagem jogável

Em **Jogador.prefab**, **Lia · Corpo** traz o Avatar Humanoid e quatro malhas com skin. A camada **CorpoLia** fica fora da máscara de renderização da câmera do jogador. A câmera tem dois antebraços com rigs próprios. **PlayerFlashlight** usa o vínculo opcional **Free Right Hand** para trocar a mão livre pela empunhadura como parte do estado de equipamento do inventário.

O FBX do corpo inclui o clipe **Lia_Prova_Deformacao**. Abra **Rig → Configure** no Inspector para conferir o mapeamento. A fonte Blender guarda a malha em escala métrica, os pesos e a Action em três quadros. [Modelo, fonte e ensaios](../Docs/VALIDACAO_9_LIA.md)

### Locomoção

**LiaLocomotion** lê a velocidade planar do CharacterController depois do movimento, a postura de **FirstPersonController** e o contato com o chão. Envia **Velocidade**, **Agachada** e **NoChao** aos dois Animator Controllers. O sentido medido orienta o corpo. A câmera usa as curvas das âncoras dos antebraços e da empunhadura.

Os clipes nativos vinculam as transformações do rig. O Avatar Humanoid continua no FBX para edição e reaproveitamento. Na instância do jogador, o Animator do corpo lê as curvas diretas de posição e rotação. A cápsula conduz o movimento com Root Motion desligado. [Locomoção e transições](../Docs/VALIDACAO_9_LOCOMOCAO_LIA.md)

### Gestos e equipamento

**PlayerInteraction** executa a ação do objeto pelo mesmo caminho da mira. Os mecanismos com gesto informam alcance, toque ou coleta depois de processar a ação. Os gatilhos de chave e fragmento e o evento de coleta do inventário informam as coletas confirmadas. **PushRigidbody** mantém o apoio dos braços enquanto há contato de empurrão, com uma tolerância de 110 ms entre contatos.

A camada **Gestos** existe nos Animators do corpo e das mãos. A camada **Lanterna** anima o modelo visível. O feixe é controlado pelo estado lógico em **PlayerFlashlight**. Ao guardar, o clipe baixa a representação antes de trocar para a mão direita livre. Reequipar, abrir um documento ou trocar de época resolve a representação pendente pelo estado atual do inventário. [Clipes e validação](../Docs/VALIDACAO_9_GESTOS_LIA.md)
