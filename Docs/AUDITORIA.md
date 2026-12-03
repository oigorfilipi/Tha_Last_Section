# Auditoria — Passado e Presente / The Last Section

A inspeção da v1.146 percorreu as dez fases, mediu os colisores de construção e conferiu enquadramentos nas duas épocas. [Medições e evidências](VALIDACAO_ARTE_V1_146.md)

O playtest da v1.145 levou à revisão da montagem de cartazes, móveis e equipamentos nas dez fases, à postura fixa dos NPCs e à ocultação da pasta nas gavetas fechadas da Bilheteria. [Escopo e verificações](VALIDACAO_CENARIO_V1_145.md)

Inspeção iniciada em **16/11/2026**, consolidada em **17/11/2026**. Base: commit `098c42d`, tag `v1.37.1`. Esta entrega modifica somente documentação. O relatório encerra a inspeção dos arquivos e o planejamento; **não certifica a campanha em execução**. Os testes na Unity permanecem pendentes e estão definidos na seção 9.

Na Bilheteria, o colisor do guichê obstruía a mira no canhoto e o suporte do carimbo ficava atrás da parede. A prateleira foi ajustada para um trecho da parede com acesso livre junto ao projetor. [Validação](VALIDACAO_9_GAVETAS_BILHETERIA.md#layout-editado-em-02122026)

Na Manutenção, a revisão encontrou uma cópia de Raul fora da sala e o NPC original atravessando a bancada. As capturas também mostraram duas placas parcialmente encobertas. O teste revalidou as sete estações e as duas luminárias. [Conferência da Manutenção](VALIDACAO_7_MANUTENCAO.md#conferência-do-layout-atual)

Na Manutenção, a cena estava salva com o cenário do Passado em edição, e a ramificação do bilhete estava desativada no prefab. A revisão do layout conferiu o estojo da agulha e o bilhete fora do Play Mode. [Edição dos colecionáveis](VALIDACAO_7_MANUTENCAO.md#edição-dos-colecionáveis)

No Depósito, os códigos do mapa e das dicas divergiam da numeração das placas. A revisão alinhou as referências e conferiu a leitura dos dois números a partir da área de manobra. [Conferência do Depósito](VALIDACAO_7_DEPOSITO.md#conferência-do-layout-atual)

A revisão da Sala 2 e do Saguão identificou saídas de assento obstruídas após o redesenho e dificuldade de aproximação do refrigerador. Os ajustes passaram na Unity junto dos dois puzzles. [Validação da Sala 2](VALIDACAO_7_SALA2.md#conferência-do-layout-atual) · [Validação do Saguão](VALIDACAO_7_SAGUAO.md#conferência-do-layout-atual)

Na Administração, o grupo Interface estava inativo em uma cópia anterior. O salvamento mais recente abriu a introdução e passou no percurso entre épocas até o Arquivo Fechado. A inspeção encontrou zero scripts e prefabs desvinculados. [Conferência da Administração](VALIDACAO_7_ADMINISTRACAO.md#conferência-do-layout-atual)

No Arquivo Fechado, a linha de mira frontal confirmou o bloqueio físico da tampa fechada e o alcance ao rolo após a abertura. A captura do mesmo ponto verificou a revelação. [Conferência do Arquivo Fechado](VALIDACAO_7_ARQUIVO.md#conferência-do-layout-atual)

Em A Última Sessão, a interface inativa ocultava a introdução e impedia fechar o painel. O ajuste na cena restaurou a entrada da fase. O ensaio verificou a exibição e o retorno ao menu com Memórias 10/10. [Conferência de A Última Sessão](VALIDACAO_7_ULTIMA_SESSAO.md#conferência-do-layout-atual)

A auditoria v1.147 abriu as 15 cenas e carregou os 265 prefabs na Unity. Os inventários atuais têm referências serializadas de modelos, clipes, scripts, conquistas, segredos e áudio. O relatório identifica a revisão aplicável a cada verificação. [Entrega oficial](ENTREGA_OFICIAL.md)

## Retomada da reestruturação

Base conferida em 23/11/2026, commit `92a4367`. O inventário atual inclui 95 scripts, 29 prefabs, 13 Animation Clips e 13 Animator Controllers. São 12 cenas sob `Assets/TheLastSection/Scenes`, sendo 11 no perfil de build e uma cena de inspeção do kit. As evidências da auditoria original e do ensaio da campanha continuam nos registros próprios.

| Sistema existente | Preservação e conflito a resolver |
|---|---|
| Movimento e interação | `FirstPersonController` vincula a câmera ao jogador. `PlayerInteraction` verifica mira, alcance e pausa antes de chamar o objeto. Integrar corpo, rig e animação a esse controlador e validar a posição da mira e os colisores. |
| Épocas e puzzles | `CinemaProjector` verifica espaço no destino da troca. Porta, grade e projetor acionam Animation Clips. Preservar verificação espacial, ordem dos eventos e vínculos de pistas quando ampliar os mapas ou alterar os clips. |
| Lanterna e inventário | A lanterna já tem prefab e um `PlayerFlashlight` com modelo, luz, cone e raycast. O estado equipado é direto e o Corredor depende dele. Usar essa lógica no inventário e garantir recuperação da lanterna após guarda, perda ou inventário cheio. A necessidade visual do feixe é um retorno do jogador a ser testado em jogo. |
| Progressão | `CampaignProgress` ordena dez conclusões e `SceneFlow` usa essa ordem no menu. Novas ferramentas persistentes, relíquias e uma possível fase na Bomboniere precisam de regras próprias de gravação. Preservar acesso aos saves e às fases atuais. |
| Cena, arte e animação | Há quatro modelos OBJ com fonte em Arte e prefabs de cenário. O jogador ainda usa meshes de mãos e braços. A câmera usa ajustes procedurais de mira e agachamento. Os mecanismos conferidos usam Animator. A próxima auditoria detalha quais movimentos serão tratados com clips e quais pertencem ao controle responsivo. |
| Interface | Menu e HUD da Cabine estão serializados com Unity UI Text, fonte Liberation Sans e Canvas de referência 1280 × 720. A inspeção anterior conferiu posição dos elementos em 720p e 1080p. O relato de texto borrado ainda precisa ser reproduzido na aba Game ou no executável. A migração prevista para TextMeshPro deve preservar referências dos scripts e acentos, revisar escala e comparação visual. |

A leitura atual se limitou ao inventário, arquivo de build, dependências, Canvas e pontos de integração do código. O planejamento e os critérios estão no [Roadmap](ROADMAP.md#reestruturação-geral--sequência-de-entregas).

### Auditoria de estrutura e animações

A v1.82 conferiu 7.379 documentos de cenas e prefabs, os 13 clips e seus 13 controllers. As 14 curvas originais somam 54 keyframes. A inspeção rastreou os eventos até os scripts que recebem cada chamada. O caso prioritário da Bilheteria foi reproduzido em teste isolado. O registro aceita leitura e gravação com a gaveta no início da abertura. A confirmação por mira e colisão depende da Unity. [Inventário de animações](ANIMACOES.md) · [Estrutura do projeto](ESTRUTURA_DO_PROJETO.md)

## 1. Diagnóstico executivo

Existe uma campanha de dez fases, com investigação temporal, objetivos, puzzles distintos, memórias persistentes, menus e configurações. O projeto não precisa ser recriado. Os 91 scripts próprios têm responsabilidades relativamente pequenas; cenas, prefabs, materiais, textos e animações já são recursos editáveis. Os problemas principais são a falta de evidência recente do percurso completo, riscos físicos e temporais, interrupção do avanço pelo menu e distância entre a apresentação atual e a nova direção artística.

As prioridades são validar e estabilizar Cabine e Depósito; conferir a campanha e o salvamento; revisar os mapas individualmente; somente então integrar Low-Poly Stylized e Toon Shading, preservando a leitura dos puzzles. O passado monocromático exige eliminar dependência exclusiva de cores antes da troca de materiais. A nova atmosfera também exige conciliar o presente acolhedor com a história atual do cinema fechado.

Nenhum bloqueio novo de execução foi reproduzido nesta auditoria. Isso não significa ausência de bloqueios. Há **11 referências externas não resolvidas** na inspeção das configurações gráficas, sendo quatro scripts de um perfil de Volume vinculado à URP e sete recursos de depuração de probe volumes. Seu efeito real precisa ser conferido no Editor.

## 2. Cobertura, método e limites

### 2.1 Inventário e evidências

O [inventário](INVENTARIO_AUDITORIA.csv) registra 247 arquivos de Assets, Packages e ProjectSettings, com tamanho, SHA-256 e tipo de inspeção. Inclui arquivos do template; não inclui cada arquivo gerado de Library nem cada `.meta` como linha. Os `.meta` foram usados na resolução de GUIDs. Em 17/11, os 247 hashes foram comparados: **nenhuma diferença** em relação à inspeção anterior. A modificação preexistente em `Pele quente.mat` integra essa fotografia e foi preservada, sem entrar na entrega documental.

| Recursos próprios em Assets/TheLastSection | Quantidade | Inspeção realizada |
|---|---:|---|
| Scripts C# | 91 | Leitura de lógica, eventos, estados, dependências, persistência e integração |
| Cenas | 11 | Menu e dez fases: hierarquia serializada, objetos, referências, colisores, UI e fluxo |
| Prefabs | 20 | Componentes, geometria, materiais, reutilização e referências de instâncias |
| Materiais | 13 | Todos os shaders próprios referenciam URP/Lit; propriedades e vínculos inspecionados |
| Animation Clips / Animator Controllers | 13 / 13 | Curvas, keyframes, duração, eventos e integração dos estados |
| Áudio WAV / Audio Mixer | 18 / 1 | Metadados, amostras, grupos, referências e lógica; sem avaliação por escuta |
| PNG | 7 | Inspeção visual dos fotogramas da Sala 2 e retratos da sessão final, todos 640 × 360 |
| Assets de conteúdo e atmosfera | 12 | Dez conjuntos de dados narrativos e dois perfis de atmosfera |
| Fonte / licença | 1 / 1 | Liberation Sans, referência nos textos e licença incluída |

Também foram analisados configurações do projeto, manifest e lock de pacotes, recursos do template, documentação existente e a cópia local do guia acadêmico. Assets contém dois scripts adicionais do template, fora dos 91 próprios. Os pacotes foram conferidos como dependências; não se afirma revisão linha a linha de todo o código de terceiros ou de arquivos gerados.

### 2.2 Verificações efetivamente realizadas

| Verificação | Resultado e alcance |
|---|---|
| Compilação isolada dos 91 scripts | Passou para Player e para Editor com `UNITY_EDITOR`, usando Roslyn e 349 referências da instalação Unity. Bibliotecas resultantes preservadas na área temporária. Aviso de campos serializados CS0649 suprimido. Não é build nem compilação/importação integral pelo Unity Editor. |
| Leitura estruturada de YAML | 118 arquivos examinados; 117 inteiramente lidos pelo parser auxiliar. `ProjectSettings.asset` exigiu leitura textual: o parser não aceitou um escalar hexadecimal. Não há evidência de corrupção desse arquivo pela Unity. |
| Referências serializadas | 17.511 ocorrências verificadas, incluindo referências distribuídas em várias linhas. Nenhum ID local ausente ou duplicado detectado; 11 GUIDs externos não resolvidos, listados adiante. Não valida todos os subassets internos de pacotes. |
| GUIDs de .meta | Nenhum GUID duplicado encontrado nos diretórios de Assets e pacotes inspecionados. |
| Ligações de UI | 69 componentes Button examinados: os destinos/métodos serializados verificados existem. 223 componentes Text examinados: nenhum sem fonte. Contagem de recursos serializados, não de todas as instâncias expandidas em execução. |
| Referências de componentes próprios | Inspeção dos campos de cena e overrides de prefabs não encontrou referência obrigatória nula identificável. Campos opcionais, como fontes de pistas e botões de fases ausentes de cenas jogáveis, foram distinguidos. |
| Áudio | 18 WAV PCM de 16 bits, mono, total de 1.699.152 bytes; nenhuma amostra no limite digital. Isso não avalia clipping da mixagem, espacialização percebida ou qualidade musical. |
| Logs disponíveis | Busca no `Logs/Editor.log` local não encontrou os padrões consultados de erro C#, NullReference, MissingReference, erro de shader ou script ausente. É uma inspeção de log, não uma certificação do Console atual. |
| Continuidade em 17/11 | Base Git, alteração preexistente e os 247 hashes conferidos. Resultados anteriores reaproveitados; testes de compilação não repetidos desnecessariamente. |

Não foram executados nesta auditoria: Play Mode, percurso manual das dez fases, build Windows, testes em outro computador, escuta dos sons, inspeção do resultado 3D renderizado, Profiler, Frame Debugger ou medição de memória/FPS. Um crash anterior relatado pelo usuário não foi reproduzido nem teve causa comprovada aqui.

### 2.3 Organização e arquitetura

As pastas separam Player, Cinema, UI e os sistemas de cada fase. `Run` concentra estado da tentativa; HUD/leitura apresentam esse estado; interagíveis recebem ações; assets de conteúdo guardam pistas e soluções; classes `Progress` persistem conclusões. `SceneFlow` coordena menu/cenas. Há repetição entre famílias de fases, mas não um script que constrói e controla todo o jogo: os maiores scripts próprios têm menos de 200 linhas na base examinada.

Preservar `FirstPersonController`, `PlayerInteraction`, o contrato de `CinemaInteractable`, os dados narrativos, os prefabs reutilizados e as animações por keyframes. Melhorias de compartilhamento devem ser pequenas e motivadas por mudanças reais, sem reescrever toda a arquitetura.

As hierarquias agrupam arquitetura, versões temporais, iluminação, investigação/estado, interface e áudio. A arquitetura de várias salas permanece diretamente nas cenas e repete conjuntos de primitivas. Isso facilita edição local, mas ainda não constitui um kit modular de ambientes com identidade visual. Recursos do template e configurações sem uso aparente não devem ser removidos sem conferir dependências.

## 3. Problemas e oportunidades por prioridade

**P0:** bloqueio reproduzido, perda de progresso ou impossibilidade de abrir/jogar; nenhum novo caso comprovado nesta inspeção. **P1:** risco alto para gameplay, integridade ou validação. **P2:** qualidade e requisitos novos do produto. **P3:** manutenção e refinamento. “Confirmado” abaixo significa constatado no código/dado; somente um teste executado pode comprovar seu efeito perceptível.

| ID | Prioridade / evidência | Achado, impacto e encaminhamento |
|---|---|---|
| A-001 | P1 · pendência de execução | O empurrão foi alterado em v1.37.1 após relato de falha. `PushRigidbody` agora aplica impulso horizontal por corpo/movimento e limita velocidade. Em 23/11, o jogador relatou que o carrinho não saiu do lugar na Cabine. A v1.76.1 reduziu o atrito do BoxCollider. O jogador confirmou movimento e grade aberta no reteste. A recuperação do carrinho junto à parede e os cenários de reposição das caixas ainda precisam de conferência. [Validação 2A](VALIDACAO_2A.md#retorno-da-cabine-em-v1761) |
| A-002 | P1 · risco fundamentado | Na base auditada, `CinemaProjector.SetEra` ativava e desativava grupos sem consultar espaço livre ou apoio do jogador. A inspeção 2B.1 confirmou sobreposições geométricas em cinco cenas e v1.40 adicionou a checagem de colisão. Falta validar em [Play Mode](VALIDACAO_2B1.md). |
| A-003 | P1 · corrigido em v1.43, Play Mode pendente | Os resultados oferecem repetição/menu; o avanço usa Menu → Continuar. Não há transição direta para a próxima fase. A continuidade narrativa fica fragmentada. Planejar avanço respeitando desbloqueios, depois de estabilizar a campanha. Etapa 2C. |
| A-004 | P1 · confirmado / contrato | PlayerPrefs registra conclusões e memórias, não posição, inventário e puzzle no meio da fase. Continuar significa primeira fase incompleta. Testar abandono/reabertura e comunicar esse contrato; checkpoints dependem de decisão de escopo. Etapa 2C. |
| A-005 | P1 · corrigido nos arquivos em v1.54 | Quatro subassets tinham GUIDs de script ausentes e outros cinco tinham script nulo. Os nove estavam fora da lista de componentes do perfil global e foram removidos. A conferência no Inspector e no Console permanece pendente. |
| A-006 | P3 · corrigido nos arquivos em v1.54 | Os sete GUIDs antigos estavam no campo obsoleto de APV de `PC_Renderer.asset`. A URP lê os recursos válidos nas configurações globais. O bloco antigo foi removido e a conferência em jogo permanece pendente. |
| A-007 | P1 · confirmado | Não foi encontrado registro atual de execução completa das dez fases nem suíte própria versionada que a comprove. Os roteiros históricos não substituem resultados observados. Registrar percurso, reinícios, save e bloqueios por cena. Etapas 2A–2C. |
| A-008 | P1 · corrigido na Cabine | O jogador encurralou o carrinho contra as paredes do fundo e da direita, depois confirmou a reposição local. A v1.86 também amplia a mira da reposição. Resta conferir o volume de mira e a ativação física da placa na versão final. [Recuperação e mira na Cabine](VALIDACAO_2A.md#recuperação-e-mira-na-v186) |
| A-009 | P2 · geometria corrigida em v1.55 | Um teto compartilhado cobre a Cabine a 3,50 m. A verga técnica cobre a profundidade da fechadura quando a porta sobe. As duas épocas e o movimento das folhas ainda precisam de conferência visual no Editor. |
| A-010 | P1 · dependência de design | Na base auditada, o Depósito associava caixas e vagas por cor. Em v1.41, quadrado e círculo foram adicionados às caixas, vagas, mapa e texto de objetivo. Conferir leitura monocromática em [Play Mode](VALIDACAO_2B2.md). |
| A-011 | P2 · confirmado | Na base auditada, os três mecanismos da Cabine desativavam o bloqueio ao iniciar a animação. Em v1.41 seus BoxColliders passaram para as folhas e a abertura da tampa passou a liberar o fragmento ao fim do movimento. Conferir passagens e coleta em [Play Mode](VALIDACAO_2B2.md). |
| A-012 | P2 · avaliação de design | Várias soluções são transcrição direta de pistas ou escolhas curtas. Há variedade de regras, porém pouca exploração secundária e consequência espacial prolongada. Aumentar raciocínio e descoberta, preservando soluções legíveis. Etapa 3, uma fase por entrega. |
| A-013 | P2 · confirmado | Modelos próprios usam malhas primitivas da Unity; não há modelos importados/rigs próprios. Low-poly simplificado existe, acabamento Low-Poly Stylized ainda não. Criar linguagem de silhuetas, kit arquitetônico e prefabs substituíveis. Etapa 4. |
| A-014 | P2 · confirmado | Os 13 materiais usam URP/Lit; não há Toon Shader próprio. Padrão usa Forward+; Econômico usa Forward. O shader futuro deve atender ambos e luzes adicionais/lanterna. Provar numa fase antes de propagar. Etapa 4A. |
| A-015 | P2 · conflito de direção | Atual: passado âmbar em uso, presente frio/fechado. Alvo: presente acolhedor e passado P&B opressivo. O arco de Lia/Helena precisa de revisão deliberada para sustentar esse contraste. Preservar os fatos até aprovação da revisão narrativa. |
| A-016 | P1 · dependência futura | Pós-processamento pode ser desligado. Implementar P&B apenas como desaturação opcional quebraria a identidade do passado nesse modo. Separar identidade essencial de efeitos opcionais no desenho da solução. Etapa 4A. |
| A-017 | P2 · confirmado | `Jogador.prefab` mostra quatro meshes de mangas/luvas, sem corpo completo ou Animator de locomoção. Marta é composição de 22 meshes com gesto de mão. Integrar corpo/rig mantendo câmera e controlador. Etapa 5A. |
| A-018 | P2 · confirmado | Há 13 clips com keyframes e controllers, mas não idle/caminhada/corrida/salto completos do jogador. Parte dos mecanismos só abre uma vez. Ampliar animações por ação e evitar fechar passagens necessárias. Etapa 5. |
| A-019 | Resolvido · v1.130 | O prefab de Configurações oferece Ambiência no menu e na pausa. O volume inicial dos perfis antigos herda Efeitos. [Áudio e validação](VALIDACAO_AUDIO_V1_130.md) |
| A-020 | P2 · parcialmente atendido na v1.132 | Cada fase tem um par próprio de ambiências. Quatro superfícies determinam os passos e a aterrissagem de Lia. A repetição da trilha e o balanço dos passos seguem para a escuta. [Passos e validação](VALIDACAO_PASSOS_V1_132.md) |
| A-021 | P2 · corrigido na v1.139 | Novo Jogo abre dois cartões com fade e uma tomada da Cabine. A exibição tem câmera animada e opção de pular. O progresso é gravado uma vez ao chegar ao epílogo. [Validação](VALIDACAO_NARRATIVA_V1_139.md) |
| A-022 | P2 · confirmado / avaliação | Menu é Canvas sem cenário 3D ou Animator de ambiente; a lista de fases disputa atenção com ações principais. Botões inspecionados têm métodos reais. Reformular apresentação e navegação sem inventar funcionalidades. Etapa 8B. |
| A-023 | P2 · confirmado | Existe ficha opcional e arquivo de memórias; não há sistema dedicado de conquistas, ícones/progresso nem conjunto de Easter Eggs. Criar após contrato de save estável. Etapa 9. |
| A-024 | P3 · confirmado | Run/HUD/Progress repetem padrões entre fases; strings de cena e chaves de save são distribuídas. Consolidar somente pontos que dificultarem correções reais, mantendo IDs e compatibilidade. |
| A-025 | P3 · risco de desempenho | HUDs montam textos em LateUpdate e há componentes de acompanhamento contínuo. Medir alocações/custo antes de otimizar; não inferir gargalo apenas do padrão. Etapa 10. |
| A-026 | P2 · pendência de medição | Sem números confiáveis de FPS, draw calls, triângulos renderizados, GC ou memória. HDR, SSAO, sombras e múltiplas luzes tornam necessário medir hardware-alvo e os dois níveis de qualidade. Etapas 4A/10. |
| A-027 | P2 · confirmado / avaliação pendente | Ações de interface usam teclas diretas (J/F/Enter/Esc), além do Input System; não há suporte integral comprovado a gamepad/remapeamento. Contraste, texto, mira e leitura em resoluções diferentes exigem Play Mode. Priorizar teclado/mouse e acessibilidade visual. |
| A-028 | P2 · dependência de manutenção | `companyName` é DefaultCompany e `productName` é The Last Section. Renomear por causa do novo título pode alterar localização do save. Planejar migração antes de alterar identificação técnica. |
| A-029 | P3 · documental, tratado nesta entrega | Aberturas do GDD/Projeto ainda falavam em uma fase, embora o conteúdo detalhasse dez. Atualizar escopo atual, separar histórico e direção futura, preservar histórias das fases. |
| A-030 | P1 · continuidade, não gameplay | Publicação remota não comprovada nesta auditoria. Commit/tag local não equivalem a backup no GitHub. Conferir o resultado de Git no STATUS; registrar bloqueios sem afirmar publicação. |
| A-031 | P2 · pendência documental | README declara áudio original e a fonte tem licença, mas a origem/condições das sete imagens e fontes editáveis de produção precisam de registro explícito. Completar a rastreabilidade antes de distribuição final; não inferir uso irregular. |

### 3.1 Referências externas não resolvidas

Ocorrências na base auditada, com busca em Assets e nos pacotes instalados. A resolução na v1.54 está no [roteiro da URP](VALIDACAO_2D.md).

| Arquivo | Campo/componente | GUID |
|---|---|---|
| DefaultVolumeProfile.asset | OutlineVolumeComponent | `60f3b30c03e6ba64d9a27dc9dba8f28d` |
| DefaultVolumeProfile.asset | TestAnimationCurveVolumeComponent | `0fd9ee276a1023e439cf7a9c393195fa` |
| DefaultVolumeProfile.asset | OasisFogVolumeComponent | `5a00a63fdd6bd2a45ab1f2d869305ffd` |
| DefaultVolumeProfile.asset | TestVolume | `74955a4b0b4243bc87231e8b59ed9140` |
| PC_Renderer.asset | probeVolumeDebugShader | `e5c6678ed2aaa91408dd3df699057aae` |
| PC_Renderer.asset | probeVolumeFragmentationDebugShader | `03cfc4915c15d504a9ed85ecc404e607` |
| PC_Renderer.asset | probeVolumeOffsetDebugShader | `53a11f4ebaebf4049b3638ef78dc9664` |
| PC_Renderer.asset | probeVolumeSamplingDebugShader | `8f96cd657dc40064aa21efcc7e50a2e7` |
| PC_Renderer.asset | probeSamplingDebugMesh | `57d7c4c16e2765b47a4d2069b311bffe` |
| PC_Renderer.asset | probeSamplingDebugTexture | `24ec0e140fb444a44ab96ee80844e18e` |
| PC_Renderer.asset | probeVolumeBlendStatesCS | `b9a23f869c4fd45f19c5ada54dd82176` |

O GUID do perfil padrão (`ab09877e2e707104187f6f83e2f62510`) aparece nas configurações globais URP. O código instalado da URP inicializa o VolumeManager com o perfil padrão global. Na v1.54, o perfil continua vinculado e contém os 19 componentes de origem. A revisão removeu somente os nove subassets fora da lista de componentes e o bloco de depuração obsoleto do Renderer PC.

## 4. Revisão individual das cenas e fases

As medidas abaixo são escalas X/Z dos pisos principais serializados, em unidades Unity; não são medição de área navegável. Objetos e instâncias não incluem a expansão de todos os filhos dos prefabs. Carregar uma cena não comprova que ela é solucionável.

| Ordem / nome mostrado | Cena | Piso principal X × Z | Objetos / instâncias de prefab |
|---|---|---|---|
| Menu | MenuPrincipal | — | 88 / 1 |
| 1 · Cabine | CinemaPrototipo | 12,2 × 15,2 | 122 / 25 |
| 2 · Bilheteria | Bilheteria | 11,24 × 13,34 | 112 / 9 |
| 3 · Manutenção | Manutencao | 11,8 × 13,34 | 106 / 9 |
| 4 · Depósito | Deposito | 13,42 × 13,34 | 113 / 10 |
| 5 · Corredor de Serviço | CorredorServico | 14,2 × 15,1 | 126 / 8 |
| 6 · Sala 2 | Sala2 | 12,9 × 15,35 | 111 / 25 |
| 7 · Saguão | Saguao | 13,2 × 14,2 | 120 / 7 |
| 8 · Administração | Administracao | 11,4 × 13,4 | 159 / 7 |
| 9 · Arquivo Fechado | ArquivoFechado | 11,8 × 13,7 | 155 / 12 |
| 10 · A Última Sessão | UltimaSessao | 13,1 × 15,42 | 131 / 31 |

### Menu e fluxo de campanha

`EditorBuildSettings.asset` começa em MenuPrincipal. Novo Jogo pede confirmação, limpa as conclusões/memórias da campanha e abre CinemaPrototipo. Continuar encontra a primeira fase não concluída e fica desativado após completar todas. Seleção de fase respeita a conclusão anterior. Créditos, Memórias, Configurações e Sair possuem implementações.

`SceneFlow` usa carregamento síncrono por nome. Cada fase tem estado próprio; memórias e desbloqueios conectam a campanha, mas o deslocamento para a próxima depende de retornar ao menu. Não é um cinema contínuo carregado como mundo único. O resultado atual deve ser explicado ao jogador até que a transição seja revista.

### 4.1 Cabine — CinemaPrototipo

- **Motivação e história:** Lia retorna com o ingresso de Helena e investiga a troca deliberada do filme. Recompensa: memória da sessão e indicação da Bilheteria; ficha de ocorrência opcional complementa a memória.
- **Ciclo implementado:** ler abertura → projetor → Passado → programa Estrela/Círculo/Lua, chave e primeiro fragmento → Presente → porta técnica → carrinho na placa → painel de símbolos → compartimento/segundo fragmento → saída. Há HUD de objetivo, pontuação e cronômetro de 180 s, iniciado pela placa. Derrota por tempo e repetição preservam o desafio acadêmico.
- **Preservar:** pista consultável com J, dois usos do prefab de fragmento, interação física com consequência, animações e resultado sonoro.
- **Riscos:** A-001/002/008/009/011. A placa permanece ativada após receber o carrinho; não exige manter peso. Chave/fragmentos são coletados por contato, outros itens usam E: a apresentação precisa deixar a diferença clara. O carrinho não possui reset local.
- **Validação específica:** alcançar a placa com caminhada e corrida; pressionar em cantos; alternar épocas antes/depois; coletar o item no compartimento agachado e em pé; ganhar/perder/reiniciar sem pontuar duas vezes; consultar pista sem consumir tempo indevidamente.
- **Revisão 3A:** chegada marcada pelo tapete, sala de projeção coberta, placas para cabine, acesso técnico, corredor e saída. A placa Registros ajuda a localizar a ficha opcional. Pendências em jogo no [roteiro do mapa da Cabine](VALIDACAO_3A_CABINE.md).

### 4.2 Bilheteria

- **História/recompensa:** canhoto e mapa levam ao registro de Inês às 22h17, desbloqueando Manutenção.
- **Ciclo:** canhoto B04 no Presente → mapa no Passado → gaveta central correspondente no Presente → leitura do registro. Escolhas erradas solicitam rever a pista.
- **Preservar:** dedução entre informações de épocas diferentes e gavetas reutilizadas/animadas.
- **Risco de design:** espaço compacto e solução curta; falta demonstrar orientação visual, alcance das gavetas e ausência de bloqueio por interagir fora da ordem prevista.
- **Teste:** tentar as três gavetas antes/depois das pistas; fechar/reabrir J; ler o registro apenas quando disponível; repetir sem duplicar progresso.
- **Revisão 3B:** dois divisores formam a fila. Os guichês numerados ajudam a localizar o canhoto no Presente e o mapa no Passado. A travessa e o piso separam o arquivo, e as posições das gavetas ficam identificadas no Presente. O [roteiro do mapa da Bilheteria](VALIDACAO_3B_BILHETERIA.md) registra as verificações e os casos pendentes em jogo.

### 4.3 Manutenção

- **História/recompensa:** diagrama e registro demonstram que a falha elétrica oficial não explica os eventos; a rota de serviço leva ao Depósito.
- **Ciclo:** obter módulo e diagrama no Passado → transportar módulo entre épocas → instalar no quadro no Presente → selecionar Cabine/Corredor → testar continuidade → ler registro.
- **Preservar:** ferramenta com função, peça visível em mãos e causalidade temporal compreensível.
- **Risco:** reconhecimento dos seletores e feedback de tentativa errada precisam de teste real. A Manutenção liberava o registro no início da animação. A v1.46 adia a disponibilidade até a tampa liberar a abertura.
- **Teste:** testar sem peça, sem pista e com seletores errados; alternar carregando o módulo; instalar uma vez; concluir/reiniciar e conferir módulo/quadros restaurados.
- **Revisão 3C:** as faixas levam à bancada e à leitura do diagrama. As placas identificam o quadro e o registro. O conduíte liga os dois objetos, e Linha ativa confirma a energização sem depender apenas da luz verde. O [roteiro do mapa da Manutenção](VALIDACAO_3C_MANUTENCAO.md) registra a validação em jogo.

### 4.4 Depósito

- **História/recompensa:** a posição das caixas revela a rota usada por Inês; a etiqueta libera Corredor de Serviço.
- **Ciclo:** mapa no Passado → empurrar quadrado à vaga esquerda e círculo à direita → as versões do Presente mudam de lugar → atravessar e ler etiqueta. Comando de reposição devolve as duas caixas.
- **Preservar:** consequência espacial direta entre épocas e recuperação explícita de puzzle.
- **Riscos:** empurrão compartilhado com a Cabine e colisões durante a troca aguardam Play Mode. A v1.41 diferenciou as vagas por símbolo. Na v1.47, o encaixe preserva a exigência de entrada do centro da caixa e verifica a ocupação na posição final.
- **Teste:** caixa errada, aproximação lateral, duas caixas juntas, reset após encaixar uma/duas, alternância com caixa em movimento e travessia final. Confirmar que reset recompõe as duas épocas.
- **Mapa revisado na v1.58.** O piso destaca a triagem, as duas fileiras acompanham as vagas e a verga identifica a passagem no Presente. A geometria estática foi conferida nos quatro estados de encaixe em cada época. A validação física permanece pendente. Consulte o [roteiro do mapa do Depósito](VALIDACAO_3D_DEPOSITO.md).

### 4.5 Corredor de Serviço

- **História/recompensa:** as marcas de Inês levam à saída lateral e à Sala 2.
- **Ciclo:** coletar lanterna no Passado → Presente → iluminar e examinar três marcas em sequência → abrir grade → ler registro.
- **Preservar:** ferramenta que condiciona a investigação. A validação considera alcance, cone e obstrução por raycast, não apenas lanterna ligada.
- **Riscos:** a luz precisa continuar legível nos dois níveis de qualidade e no futuro Toon Shader. O raycast até o centro do alvo pode falhar se outro collider o encobrir; ainda não reproduzido. Confirmar alcance das marcas baixas e guia visual da curva.
- **Teste:** F desligado, iluminar fora do cone, obstáculo entre luz e marca, ordem errada, retorno após abrir grade; comparar Padrão/Econômico e efeitos desligados.
- **Mapa revisado na v1.59.** O piso do posto leva à bancada. No Presente, a faixa muda de direção na curva, a porta principal é identificada como interditada e a sinalização da saída lateral marca o caminho ao registro. A análise manteve as linhas de mira das três marcas. Consulte o [roteiro do mapa do Corredor de Serviço](VALIDACAO_3E_CORREDOR.md) para o Play Mode.

### 4.6 Sala 2

- **História/recompensa:** imagem de Helena entregando a lata a Inês às 22h17 situa a entrega antes da versão oficial; libera Saguão.
- **Ciclo:** ficha no Passado → console no Presente → lente 50 e fotograma 17 → projeção → leitura do registro. Nove combinações; imagens erradas de corredor/desfoque dão retorno sobre o ajuste.
- **Preservar:** imagens reais diferentes, puzzle de equipamento, obturador e revelação animada do fotograma.
- **Riscos:** leitura à distância, fidelidade da pista e relação entre console/tela; possibilidade de resolver por tentativa sistemática, a avaliar por playtest.
- **Teste:** combinações erradas, solução sem consultar ficha, repetição de projeção, pausa durante revelação, acesso ao registro e memória ilustrada.
- **Mapa revisado na v1.60.** A consulta e o console têm áreas próprias. A passadeira se alarga num ponto com visão integral do quadro em 16:9 e leva à faixa do registro após a revelação. Consulte o [roteiro do mapa da Sala 2](VALIDACAO_3F_SALA2.md) para a verificação em jogo.

### 4.7 Saguão

- **História/recompensa:** Marta confirma que a sessão continuou com outro filme; o depoimento contradiz o cancelamento e libera Administração.
- **Ciclo:** relatório no Presente → conversa com Marta no Passado → comparar fontes na mesa do Presente → concluir pela substituição do filme → arquivar depoimento.
- **Preservar:** testemunha temporal, comparação de fontes e gesto de Marta. A interface possui ação de voltar; não foi identificado painel inevitavelmente sem saída.
- **Riscos:** interação muito dependente de leitura e escolha de resposta; clareza das opções precisa ser testada. Não há comportamento autônomo amplo do NPC.
- **Teste:** mesa sem pistas, respostas incorretas, voltar da comparação, revisitar testemunha e memória, pausa/cursor em leitura.
- **Mapa revisado na v1.61.** O balcão marca a chegada. Os bancos têm áreas próprias e as faixas saem da passadeira em direção ao mural no Presente e à espera no Passado. A mesa sinalizada fica diante do acesso restrito. O [roteiro do mapa do Saguão](VALIDACAO_3G_SAGUAO.md) reúne os casos de navegação e resultado pendentes em jogo.

### 4.8 Administração

- **História/recompensa:** ordem das 21h40, continuidade elétrica 22h17–22h19 e relatório das 22h26 revelam encobrimento; protocolo libera Arquivo Fechado.
- **Ciclo:** encontrar documentos nas duas épocas → ordenar três evidências (índices 0/1/2) no quadro → abrir gaveta → ler protocolo.
- **Preservar:** cronologia sustentada por dados concretos e confronto de evidências da campanha.
- **Riscos:** o desafio pode reduzir-se a ordenar horários escritos; contextualizar por que a sequência contradiz o relato. O quadro permite ordenar documentos e voltar à exploração com o teclado desde v1.51.
- **Teste:** os ensaios isolados cobriram documentos incompletos, consulta com J, ordem errada, saída e retorno ao quadro e o bloqueio de leitura durante a abertura. Confira no Editor se a aproximação e a mira alcançam o registro pela frente do armário.
- **Mapa revisado na v1.62.** O balcão organiza a chegada. As faixas e as placas identificam as três fontes, a cronologia e o armário de protocolos. A folha foi elevada e deslocada 6 cm para dentro da gaveta para ficar visível acima da frente após a abertura. Consulte o [roteiro do mapa da Administração](VALIDACAO_3H_ADMINISTRACAO.md).

### 4.9 Arquivo Fechado

- **História/recompensa:** material foi separado para preservação; recuperar rolo B permite recompor A Última Sessão.
- **Ciclo:** tabela no Passado → permutar três porta-rolos (inicial Círculo/Barra/Triângulo; alvo Triângulo/Círculo/Barra) → verificar no leitor do Presente → abrir compartimento e recuperar B.
- **Preservar:** geometria e símbolos compartilhados entre épocas, permuta sem depender exclusivamente de cor, seleção cancelável ao repetir o slot.
- **Riscos:** em v1.52, a mira distingue cancelar de escolher o destino e o leitor bloqueia comandos repetidos após aceitar a ordem. Falta conferir em jogo a retomada da abertura com a troca de época.
- **Teste:** os ensaios isolados cobriram as seis disposições, o cancelamento da seleção, os bloqueios por época, a espera pelo evento e o avanço. O [roteiro do Arquivo Fechado](VALIDACAO_2C3_ARQUIVO.md) inclui os casos de mira, abertura e salvamento na Unity.
- **Mapa revisado na v1.63.** A faixa do catálogo indica a bancada no Passado. As estantes identificam matrizes e cópias. As três posições do armário foram numeradas nas duas épocas. No Presente, a faixa do leitor fica à esquerda e a do rolo B aparece à direita com a revelação. Consulte o [roteiro do mapa do Arquivo Fechado](VALIDACAO_3I_ARQUIVO.md).

### 4.10 A Última Sessão

- **História/recompensa:** recompor o material preserva os depoimentos que seriam retirados e encerra a investigação de Lia.
- **Ciclo:** coletar A e alinhar projetor no Passado → Presente → montar A e B → exibir quatro fotogramas/depoimentos → salvar conclusão. B depende do progresso persistido no Arquivo; abrir esta cena isoladamente sem esse save não representa a entrada normal da campanha.
- **Preservar:** consequência das fases anteriores, montagem de dois rolos, câmera da exibição e memória final.
- **Riscos:** montagem simples para uma fase final; encenação atual é sequência de imagens/textos, não cinematográfica com movimentos de câmera ou falas gravadas. Sem skip da exibição; retorno ao menu encerra a progressão. Não confundir o texto narrativo “ouvir” com áudio de voz implementado.
- **Teste:** os ensaios isolados exercitaram bloqueios de montagem, as quatro pausas, gravação única, epílogo, Memórias e retorno ao menu. O [roteiro de A Última Sessão](VALIDACAO_2C3_ULTIMA_SESSAO.md) mantém os casos de execução no Editor, incluindo teclas, câmera, áudio e retorno após reabrir o jogo.
- **Mapa revisado na v1.64.** O pórtico marca a sala principal. As faixas distinguem a preparação no Passado e os rótulos localizam os encaixes e o botão de exibição no Presente. O letreiro do Cine Aurora fica acima do fotograma. O ajuste das poltronas das pontas ampliou de cerca de 0,70 m para 0,85 m o vão junto às colunas. Consulte o [roteiro do mapa de A Última Sessão](VALIDACAO_3J_ULTIMA_SESSAO.md).

## 5. Jogabilidade, persistência e experiência

O core loop já existe: explorar pistas nas duas épocas, resolver um desafio, acessar um registro e desbloquear a fase seguinte. As recompensas são majoritariamente conhecimento narrativo e acesso, não habilidades/XP. A lacuna principal é aprofundar a observação e tornar a consequência mais espacial, mantendo a motivação de recuperar o filme.

O jogador usa CharacterController: caminhada 4, corrida 6,8, agachamento 2, salto de 0,85, gravidade 20; cápsula de 1,78 de altura e raio 0,34. Há verificação de espaço acima para levantar. O pedido antigo de correr/pular/agachar já possui código; não recriar controles. Testar responsividade, degraus, cabeceio sob teto, câmera e empurrão nos cenários reais. Interação por E usa raio de 3 unidades e ignora triggers; coleta por contato é um fluxo diferente.

O salvamento utiliza PlayerPrefs. A Cabine acumula memória e ficha opcional; outras fases guardam conclusão. Não há sistema de arquivos de checkpoint, migração versionada ou conquista. Novo Jogo apaga as dez conclusões e preserva configurações. Não executar reset no save pessoal do usuário só para testar: usar dados de teste/copiar os valores antes e restaurar ao final.

Pausa, leitura, resultado e exibição suspendem partes do controle. Há limpeza de eventos e reinicialização estática de pausa; isso precisa ser conferido com entradas sucessivas em Play Mode, especialmente com opções de recarga de domínio alteradas no Editor. Conferir `Time.timeScale`, cursor, câmera, callbacks e sons, sem concluir que há vazamento apenas pela existência de eventos.

CanvasScaler usa escala relativa a 1280 × 720 e ajuste intermediário entre largura/altura; isso é compatível com saída 1920 × 1080, não um erro por si só. A existência da fonte nos 223 textos resolve a referência, mas não prova tamanho, contraste, recorte ou seleção corretos. Validar 720p, 1080p e 4K; letras e símbolos não podem depender da cor da época.

## 6. Arte, animação, narrativa e áudio

### Direção artística e história

A composição de primitivas tem materiais coerentes de cores sólidas, mas não atende ainda à modelagem estilizada detalhada solicitada. Não foram encontrados FBX, OBJ, Blender, malhas próprias, Shader Graphs ou shaders próprios nos recursos do projeto. Isso não impede continuar aproveitando os prefabs: substituir o visual mantendo lógica, pivôs, colisores e referências reduz regressões.

Os sete PNG inspecionados têm estética ilustrada simplificada, compatível com fotogramas narrativos. Precisam de avaliação de nitidez/tamanho no jogo. Modelos e imagens têm papéis diferentes; um fotograma não substitui cenário ou personagem 3D trabalhado.

O arco atual de Lia, Helena, Inês, Marta e a ordem de retirar os depoimentos está detalhado no [GDD](../Documentacao/GDD.md). As dez fases já contribuem para esse arco. A narração depende fortemente de cartões, documentos e memórias; a nova versão precisa transmitir informações também por espaço, objetos, comportamento e som. Passado opressivo/presente acolhedor é direção aprovada, mas sua justificativa ficcional ainda precisa ser desenvolvida: não foi inventado outro enredo como se estivesse no jogo.

### Animações e apresentação

Os 13 clips têm curvas com três ou cinco keyframes e taxa de amostragem 60. Sete animam aberturas: Arquivo, Compartimento, Gaveta, Grade, Obturador, PainelManutencao e PortaTecnica (0,55–0,85 s). Os demais são EntradaCineAurora (1,05 s), ExibirEpoca (1,45 s), GestoMarta (2,6 s em loop), GirarRolosProjetor (1,5 s), RevelarFotogramaSala2 (0,9 s) e RevelarProjecaoFinal (1,2 s).

Grade e PortaTecnica possuem evento `PlayAnimationSound`; rolos giram em sentidos opostos. Esses são recursos reais, editáveis na janela Animation, e cumprem estruturalmente a solicitação de keyframes. Demonstração do movimento e ausência de falhas visuais continuam pendentes. O personagem não tem conjunto de locomoção/interação; não se deve confundir o gesto isolado de Marta com um sistema completo de animação corporal.

O aviso central de época já existe, com animação e opacidade, mas usa âmbar/azul. A troca ativa/desativa grupos imediatamente, complementada por iluminação, névoa, Volume e áudio. Não há Timeline/Cinemachine configurados nem arquivos `.playable` próprios. O módulo `timelinefoundation` no pacote da engine não comprova o pacote Unity Timeline nem uma sequência autorada. Planejar cutscene com skip, pausa e restauração da câmera antes de produzir cenas longas.

### Som e procedência

O mixer separa Geral, Música e Efeitos. Ambiências por época fazem crossfade de aproximadamente 0,85 s. Há áudio espacial para porta/grade, efeitos do projetor, passos, salto, aterrissagem, coleta, painel e resultado da Cabine. Não presumir que todos os puzzles tenham o mesmo conjunto de feedback sonoro.

Os WAV têm taxas de 22.050, 24.000 ou 32.000 Hz. Trilha e ambiências são curtas; quatro passos variam em sequência e ritmo, sem consultar material da superfície. A qualidade percebida, emenda dos loops, balanço e localização dos sons não foram ouvidos nesta revisão. Criar Ambiente independente, definir identidades por área/época e medir a mixagem antes de aumentar volume/quantidade de efeitos.

README atribui os sons à síntese original para o projeto; a fonte acompanha licença SIL OFL 1.1. A origem/condições de uso das sete imagens e eventuais fontes editáveis de produção devem ficar explicitamente rastreáveis antes da entrega final. A presença do arquivo não prova titularidade; esta auditoria não afirma uso irregular. Evitar incorporar qualquer novo asset sem registrar origem e condições.

## 7. Pipeline, compatibilidade e desempenho

Base mantida: Unity **6000.6.6f1**, URP **17.6.0**, Input System **1.20.0**, Unity UI **2.6.0**, Windows x64, espaço de cor Linear. Não atualizar engine ou pacotes durante correções de gameplay sem motivo comprovado.

| Configuração | Padrão / PC | Econômica / Mobile |
|---|---|---|
| Renderer | Forward+ (`m_RenderingMode: 2`) | Forward (`m_RenderingMode: 0`) |
| Render scale | 1 | 0,8 |
| HDR | Ativo | Ativo |
| Sombra principal | 2048, quatro cascatas | 1024, uma cascata |
| Sombras adicionais / suaves | Ativas | Desativadas |
| Recursos adicionais | Depth/Opaque Texture e SSAO configurados | Perfil reduzido |

O nome Mobile é o nome do asset usado pela qualidade Econômica, não uma plataforma-alvo adicional. A correspondência dos modos foi conferida no código instalado da URP. O futuro Toon Shader precisa funcionar com o modo de luzes de cada renderer, iluminação adicional e a lanterna do Corredor. Não basta testar uma luz direcional no Editor.

O padrão atual tem sombras suaves, bloom/vinheta e névoa linear (`RenderSettings`), sem efeito volumétrico próprio. Não foram encontrados sistemas próprios de partículas. SRP Batcher está configurado; ele não garante automaticamente baixo custo de todos os objetos. As cenas têm de oito a onze componentes de luz serializados, incluindo grupos de épocas inativos: esse número não representa luzes simultaneamente renderizadas.

Não equiparar número de MeshRenderers a draw calls; não estimar triângulos, memória ou FPS sem renderização. Os dois níveis usam vSyncCount 0; não foi encontrado limitador próprio por `Application.targetFrameRate`. Isso é item para medição de consumo e frame pacing, não bug comprovado. A arte low-poly não elimina custo de sombras, luzes, SSAO, transparência e UI.

Verificações futuras: CPU/GPU/frame time, GC, memória entre cenas repetidas, carregamento síncrono, quantidade efetiva de passes, instâncias de materiais, resolução de sombras, efeito do modo Econômico e construção do shader em build. Evitar otimização antecipada que retire luz necessária ao puzzle.

## 8. Checklist acadêmico e escopo obrigatório

Fonte efetivamente lida: cópia local **Projeto de Jogos Digitais II - Guia de Desenvolvimento 3D com Unity _ V2.html**, em `C:/Users/Igore/OneDrive/Área de Trabalho/`, correspondente ao [guia UNITRI informado](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html). Não foi necessário presumir requisitos a partir de um link inacessível. Esta leitura não confirma atualizações posteriores do portal.

O guia indica evolução em **12/11, 19/11 e 26/11** e apresentação presencial em **03/12**, diferente de 05/12 mencionado inicialmente pelo usuário. Uma fase curta completa basta à rubrica; dez fases, Toon Shading, conquistas e cutscenes são escopo do usuário. Build é recomendada, apresentação no Editor é válida; não há envio obrigatório no AVA. Git é exigência do projeto do usuário, mas não atribui pontos na rubrica.

Cada uma das vinte verificações abaixo vale 0,5 ponto no guia. Todas permanecem **pendentes de demonstração atual**: evidência no arquivo não é pontuação concedida. O checklist original também permanece em [Projeto](../Documentacao/Projeto.md#checklist-da-v2).

| ID | Conferência obrigatória | Evidência existente / teste pendente |
|---|---|---|
| AC-01 | [ ] Controle do personagem conforme comandos informados | FirstPersonController e instruções; T-02 |
| AC-02 | [ ] Mecânica principal permite avançar | Alternância e puzzles temporais; T-03/04/05 |
| AC-03 | [ ] Interação C# altera estado | Porta, placa, coleta e painel; T-02/03 |
| AC-04 | [ ] Pontuação correta, sem duplicar evento | CinemaRun e fragmentos; T-03 |
| AC-05 | [ ] Chão e obstáculo bloqueiam passagem | Colliders de cenário; T-02/04 |
| AC-06 | [ ] Colisão/trigger tem consequência | CartPressurePlate, FilmFragment, ExitZone; T-03 |
| AC-07 | [ ] Rigidbody tem resposta física observável | Carrinho e caixas; T-02 |
| AC-08 | [ ] Duas instâncias reais de prefab de gameplay | Fragmento de filme e outras instâncias; Inspector + T-03 |
| AC-09 | [ ] Duas cenas e transição funcional | MenuPrincipal e CinemaPrototipo; T-01/03 |
| AC-10 | [ ] Botão de Canvas inicia jogo | SceneFlow; T-01 |
| AC-11 | [ ] HUD acompanha pontuação e indicador de estado | 0/2, objetivo, tempo; T-03 |
| AC-12 | [ ] Vitória e derrota alcançáveis e claras | Saída e cronômetro da Cabine; T-03 |
| AC-13 | [ ] Música audível | Sala Vazia e AudioSources; T-09 |
| AC-14 | [ ] Efeito por ação pode repetir | Troca de rolo; T-09 |
| AC-15 | [ ] Animation/Animator reproduz clip inspecionável | Porta/grade e outros clips; T-03 e janela Animation |
| AC-16 | [ ] Câmera/materiais tornam percurso legível | Primeira pessoa, cenário e UI; T-07/08 |
| AC-17 | [ ] Regra adaptada muda decisão do jogador | Alternância temporal, painel e rota causal; T-03/05 e GDD |
| AC-18 | [ ] Pelo menos dois desafios distintos | Chave temporal, carrinho/placa e painel; T-03 |
| AC-19 | [ ] Tentativa completa sem bloqueio/erro | T-03; as dez fases requerem também T-05/06 |
| AC-20 | [ ] Reinício após ambos os resultados restaura estados | Recarregamento de cena; T-03/10 |

Obrigações adicionais: equipe de até cinco (quatro informados), projeto-fonte e `.meta` disponíveis, GDD vivo com referências/créditos/instruções, evolução nas entregas e apresentação final. O usuário também exige **keyframes editáveis da Unity**, já presentes estruturalmente nos clips; demonstrá-los no Editor.

O guia prevê duas perguntas técnicas por integrante, com desconto de 1 ponto por pergunta não respondida e limite de 2 por integrante. Não apresentar o projeto final presencialmente aciona a regra de anulação. A cópia local menciona N1 e N2 na fórmula, mas não detalha N1 no trecho de critérios negativos disponível; não inventar sua penalidade. Manter créditos completos e confirmar essa lacuna com a disciplina se necessário. Não há desconto por ausência de build ou commits.

## 9. Plano de validação na Unity

O teste manual de 23/11/2026 confirmou o carrinho e a grade, o epílogo, as dez memórias após reabrir a Unity e o retorno a **03:00** e **0/2** após a derrota na Cabine. O log do Editor registra as fases seguintes até o retorno ao menu. As situações ainda pendentes estão no [roteiro da campanha](VALIDACAO_CAMPANHA_V1_76.md).

Antes de testar, usar o Editor da versão registrada, preservar o save pessoal, anotar commit, cena, qualidade, resolução, aparelho e sistema. Para cada caso registrar **ação, esperado, observado, aprovado/reprovado, evidência e responsável/data**. Um caso não executado permanece pendente. Usar o README para o passo a passo de cada puzzle.

| ID | Procedimento | Resultado esperado / pontos a observar |
|---|---|---|
| T-01 · Menu e entrada | Abrir MenuPrincipal; testar fase bloqueada, Novo Jogo (cancelar e confirmar em save de teste), Continuar, Memórias, Créditos e Configurações. | Cabine é primeira; cancelamento não apaga save; botões não liberam fase indevida; cursor e leitura inicial corretos. |
| T-02 · Movimento e física | Cabine: WASD, Shift, Espaço, C; levantar sob teto; empurrar carrinho de frente/lado/canto até a placa. Depósito: duas caixas, vaga errada, encaixe correto e reposição. | Sem atravessar chão/obstáculo, tremor impeditivo ou objeto irrecuperável; placa inicia relógio/abre grade; reset recompõe caixas em ambas as épocas. |
| T-03 · Cabine completa | Programa/chave/fragmento → porta → carrinho → sequência errada/correta → fragmento → saída. Repetir para derrota pelo relógio e reiniciar após ambos. | HUD verdadeiro, coleta única, memória salva, Bilheteria liberada; leitura pausa contagem; reinício restaura 03:00, 0/2, posição, pista e mecanismos sem duplicação. |
| T-04 · Alternância segura | Nas dez fases, alternar junto a geometrias exclusivas, portas, caixas, bordas e durante interação; testar repetição rápida, pausa e retorno. | Sem sobreposição, queda, aprisionamento, perda de ferramenta ou estado visual incoerente. Registrar coordenada do ponto problemático. |
| T-05 · Fases 2–5 | Seguir testes específicos das seções 4.2–4.5, incluindo erros, consultas e reset. | Cada puzzle solucionável por seus indícios; registro alcançável e próxima fase desbloqueada. |
| T-06 · Fases 6–10 | Seguir 4.6–4.10; permutar entradas, voltar de painéis e pausar projeções. Entrar no final pelo progresso normal. | Conclusões únicas, dados consistentes e encerramento; não classificar dependência de B ausente numa entrada isolada como falha do fluxo normal. |
| T-07 · UI | 1280×720, 1920×1080, 3840×2160; janela/sem bordas; teclado/mouse; pausa, leitura, configurações e Memórias. | Textos visíveis, foco coerente, botões acessíveis, sem cortes e sem input de movimento ao ler. Registrar gamepad como não validado. |
| T-08 · Renderização | Padrão/Econômico, efeitos on/off, dez fases/duas épocas; inspecionar perfil padrão URP e Renderer no Inspector/Console. | Sem material rosa, recurso ausente impeditivo ou perda das marcas da lanterna. Nova monocromia/Toon ficam para teste após implementação, não podem ser aprovados agora. |
| T-09 · Som/animação | Ouvir loops, passos, corrida, salto, coleta, porta, grade, painel e resultado; ajustar volumes; alternar época e pausar. Inspecionar clips/keyframes. | Áudio repetível sem excesso, posição compatível, sliders persistem, clips/eventos correspondem à ação. Julgar emenda/repetição por escuta. |
| T-10 · Persistência e repetição | Concluir fase, fechar/reabrir; abandonar outra incompleta; repetir fase concluída; alternar Play/Stop várias vezes; Novo Jogo em dados de teste. | Continue aponta primeira incompleta, memórias não duplicam, preferências permanecem, câmera/cursor/timeScale/eventos não ficam presos. O estado intermediário não é salvo no contrato atual. |
| T-11 · Desempenho/build | Medir CPU/GPU/GC/memória no percurso; comparar qualidades; repetir entradas/saídas de cena; gerar build Windows e testar fora do Editor quando possível. | Registrar métricas e orçamento com hardware identificado; não definir aprovação por FPS estimado. Verificar shader stripping, cenas e dados na build. |
| T-12 · Apresentação acadêmica | Executar AC-01–20; mostrar fontes, componentes, keyframes, GDD e créditos; cada integrante explica condição e efeito do código que apresenta. | Evidência observável, sem declarar requisito atendido apenas por constar no Inspector. |

## 10. Encerramento e continuidade

**Acompanhamento 2C.1 — v1.42.** Uma combinação de save fora de ordem permitia abrir uma fase posterior enquanto Continuar indicava a Cabine. A regra foi unificada em CampaignProgress e o menu passou a indicar que a tentativa começa no início da fase. A lógica de 1.024 combinações, memórias, preferências e reset foi testada com APIs substitutas. A-004 e A-007 seguem com validação de execução pendente em [VALIDACAO_2C1](VALIDACAO_2C1.md).

A inspeção estática e o planejamento estão consolidados. Não houve alterações em scripts, cenas, prefabs, materiais, pacotes ou configurações nesta entrega. A direção futura está separada do comportamento implementado. O [ROADMAP](ROADMAP.md) divide a execução em entregas pequenas; [DECISOES](DECISOES.md) registra limites e dependências; [STATUS](STATUS.md) informa o ponto exato de retomada e o resultado das operações de versão.

A tarefa **2A** foi autorizada após esta auditoria. O [registro de validação](VALIDACAO_2A.md) documenta as verificações executadas e os casos T-02/T-03 ainda pendentes de Play Mode. A-001 e A-008 aguardam reprodução em jogo.

**Acompanhamento 2C.2 — v1.43.** A-003 recebeu avanço direto nas nove primeiras fases e saída explícita pelo epílogo final. A lógica de desbloqueio, os cliques repetidos e a configuração serializada passaram na verificação isolada. Os testes de navegação e conclusão na Unity estão no [roteiro 2C.2](VALIDACAO_2C2.md).

**Acompanhamento 2C.3 · Cabine — v1.44.** O objetivo pedia ambos os itens mesmo após a primeira coleta. A correção mostra o item que falta e orienta o contato. A leitura da cena e a lógica da tentativa passaram. Os casos que dependem de colisões, cursor, renderização, Animator e save nativo estão no [roteiro da Cabine](VALIDACAO_2C3_CABINE.md).

**Acompanhamento 2C.3 · Bilheteria — v1.45.** As três gavetas anunciavam a abertura antes das pistas e compartilhavam o aviso de registro após a escolha correta. A mira agora indica as duas pistas necessárias e identifica a gaveta aberta. O teste isolado completou o fluxo até solicitar Manutenção. O [roteiro da Bilheteria](VALIDACAO_2C3_BILHETERIA.md) registra a execução pendente na Unity.

**Acompanhamento 2C.3 · Manutenção — v1.46.** A leitura antecipada do registro foi reproduzida. O Animator passa a liberá-lo no quadro 35, com a tampa nominalmente acima do collider da leitura. As instruções também distinguem o módulo do diagrama. Consulte o [roteiro da Manutenção](VALIDACAO_2C3_MANUTENCAO.md) para a execução em jogo.

**Acompanhamento 2C.3 · Depósito — v1.47.** O encaixe podia sobrepor a caixa correta à outra. A consulta de colisores sólidos impede a mudança enquanto houver um obstáculo e mantém a contraparte no lugar. Consulte o [roteiro do Depósito](VALIDACAO_2C3_DEPOSITO.md) para confirmar a física e a passagem em jogo.

**Acompanhamento 2C.3 · Corredor de Serviço — v1.48.** Com a lanterna ligada, o objetivo indica a próxima localização e lembra de mirar e pressionar E. A inspeção encontrou uma linha de visão livre para o centro de cada marca dentro do alcance de interação. O [roteiro do Corredor](VALIDACAO_2C3_CORREDOR.md) mantém os testes de obstrução real, passagem e renderização pendentes em Play Mode.

**Acompanhamento 2C.3 · Sala 2 — v1.49.** O teste isolado reproduziu a leitura permitida com a projeção ainda transparente. O registro passou a ser ativado no quadro 53 do clipe. O [roteiro da Sala 2](VALIDACAO_2C3_SALA2.md) cobre as nove combinações, a pausa, a troca de época e o avanço para o Saguão.

**Acompanhamento 2C.3 · Saguão — v1.50.** A comparação abria sem foco inicial e com navegação desativada. A cena agora liga as três respostas e Voltar, e o HUD seleciona a primeira opção ao abrir. O [roteiro do Saguão](VALIDACAO_2C3_SAGUAO.md) registra os testes de teclado e pausa pendentes no Editor.

**Acompanhamento 2C.3 · Administração — v1.51.** Ensaios isolados reproduziram o quadro sem foco e a leitura durante o início da abertura. A gaveta libera o protocolo ao fim do clipe de 0,55 s. O quadro permite navegar pelas opções disponíveis, e o resultado prioriza o avanço. O [roteiro da Administração](VALIDACAO_2C3_ADMINISTRACAO.md) registra os testes em jogo que aguardam a Unity.

**Acompanhamento 2C.3 · Arquivo Fechado — v1.52.** O teste isolado reproduziu a coleta com a tampa ainda fechada, o comando de seleção incorreto e o resultado sem foco. O rolo é ativado pelo evento no quadro 35 do clipe. A mira distingue cancelar da troca, e o resultado seleciona o avanço. Consulte o [roteiro do Arquivo Fechado](VALIDACAO_2C3_ARQUIVO.md) para os casos de Play Mode.

**Acompanhamento 2C.3 · A Última Sessão — v1.53.** O epílogo abria sem botão selecionado. Encerrar campanha ganha foco e fica ligado a Jogar novamente pelas setas horizontais. Compilação, lógica isolada e configuração passaram. A campanha completa ainda precisa da execução em Play Mode. Consulte o [roteiro de A Última Sessão](VALIDACAO_2C3_ULTIMA_SESSAO.md).

**Acompanhamento 2D · URP — v1.54.** A-005 e A-006 receberam correções nos assets. Os GUIDs dos sete assets gráficos inspecionados resolvem. A configuração das qualidades Padrão e Econômica foi conferida nos arquivos, com validação visual pendente. [roteiro da URP](VALIDACAO_2D.md).

**Acompanhamento 3A · Cabine — v1.55.** A planta preserva a circulação e distingue as áreas por meio de elementos editáveis. A inspeção confirmou a altura do teto, o vão das folhas abertas e a rota nominal do carrinho. [roteiro do mapa da Cabine](VALIDACAO_3A_CABINE.md).

**Acompanhamento 3B · Bilheteria — v1.56.** A fila ganhou dois divisores compartilhados, e o percurso se divide entre guichês e arquivo. As oito placas distinguem as épocas e a posição das gavetas. A inspeção conferiu a passagem e a mira para os objetos de investigação. [roteiro do mapa da Bilheteria](VALIDACAO_3B_BILHETERIA.md).

**Acompanhamento 3C · Manutenção — v1.57.** A cena ganhou áreas de trabalho demarcadas, oito placas e uma ligação visual entre o quadro e o compartimento. A inspeção confirmou os mesmos volumes de colisão e linhas de mira para as sete interações. [roteiro do mapa da Manutenção](VALIDACAO_3C_MANUTENCAO.md).

**Acompanhamento 3D · Depósito — v1.58.** A triagem, as fileiras e o corredor recebem orientação própria. A comparação em planta confirmou a mesma circulação nos oito cenários avaliados e o acesso à etiqueta com as duas vagas ocupadas. Consulte o [roteiro do mapa do Depósito](VALIDACAO_3D_DEPOSITO.md) para o Play Mode.

**Acompanhamento 3E · Corredor de Serviço — v1.59.** A circulação foi comparada em planta no Passado e no Presente com a grade fechada e aberta. As três marcas continuam alcançáveis com a lanterna a partir dos pontos de observação avaliados. A tentativa em lote da Unity encerrou na inicialização com erro de WMI. Consulte o [roteiro do mapa do Corredor de Serviço](VALIDACAO_3E_CORREDOR.md).

**Acompanhamento 3F · Sala 2 — v1.60.** A comparação em planta conservou os acessos e os volumes de colisão. A análise de visada conferiu o centro da imagem a partir do console e os quatro cantos a partir da área de observação. A nova orientação à direita pertence ao registro que o clipe revela. Consulte o [roteiro do mapa da Sala 2](VALIDACAO_3F_SALA2.md).

**Acompanhamento 3G · Saguão — v1.61.** Em cada época, os únicos pontos de circulação ocupados são os previstos pelo balcão e pela folga da cápsula. As visadas para projetor, mural, Marta e mesa foram conferidas. O acesso administrativo sinaliza o setor, e a transição permanece no resultado da comparação. Consulte o [roteiro do mapa do Saguão](VALIDACAO_3G_SAGUAO.md).

**Acompanhamento 3H · Administração — v1.62.** A planta preserva a circulação fora do novo balcão e confirma aproximação ao quadro e aos documentos. Cinco pontos de mira na faixa permitem ver a folha sobre a pilha após a abertura. Os keyframes e o colisor da cópia foram conferidos contra a v1.61. Consulte o [roteiro do mapa da Administração](VALIDACAO_3H_ADMINISTRACAO.md).

**Acompanhamento 3I · Arquivo Fechado — v1.63.** A inspeção confirmou a circulação, as seis estações e a correspondência das posições do armário nas duas épocas. A nova sinalização do rolo acompanha o evento da tampa. Consulte o [roteiro do mapa do Arquivo Fechado](VALIDACAO_3I_ARQUIVO.md) para repetir a abertura e a transição na Unity.

**Acompanhamento 3J · A Última Sessão — v1.64.** A inspeção conferiu as rotas por época, as cinco estações, a passagem sob o pórtico e o enquadramento 16:9. No Presente, a nova folga nas laterais permite contornar a mesa e alcançar a frente da sala na análise em planta. Os dez mapas da etapa 3 foram revisados. As validações em jogo continuam nos roteiros de cada fase, incluindo o [roteiro do mapa de A Última Sessão](VALIDACAO_3J_ULTIMA_SESSAO.md).

**Acompanhamento 4B · Kit Low-Poly — v1.66.** Em relação a A-013, o pórtico, a poltrona, a rebobinadeira e a moldura receberam malhas próprias, materiais Toon compartilhados e prefabs editáveis. As fontes OBJ e a cena de amostra estão no [roteiro do kit](VALIDACAO_4B_KIT.md). A v1.67 aplicou o kit na Cabine em 4C. As poltronas preservam seus colisores e os adornos mantêm livre o vão original. A confirmação visual em jogo é acompanhada no [roteiro da integração](VALIDACAO_4C_CABINE.md).

A aplicação seguiu na Bilheteria em v1.68 e na Manutenção em v1.69. A simulação da Manutenção manteve a passagem central e os dois desvios junto aos batentes. O contraste visual entre épocas e a leitura das pistas ainda precisam de confirmação no Editor. [Roteiro da Manutenção](VALIDACAO_4C_MANUTENCAO.md)

A v1.70 estendeu o kit e o passe monocromático ao Depósito. As formas quadrado e círculo continuam associadas às respectivas caixas e vagas. A geometria e a circulação nos oito cenários de encaixe passaram em simulação. O contraste dos símbolos e a física das caixas seguem para o Editor. [Roteiro do Depósito](VALIDACAO_4C_DEPOSITO.md)

A v1.71 estendeu o kit e o passe monocromático ao Corredor de Serviço. A simulação confirmou as linhas de mira da lanterna e das marcas, além do vão da grade. A revelação das marcas e a iluminação em jogo ainda precisam de confirmação no Editor. [Roteiro do Corredor](VALIDACAO_4C_CORREDOR.md)

A v1.72 integrou o kit e o contraste temporal na Sala 2. As 18 poltronas mantiveram os volumes de colisão. Os quatro cantos do fotograma ficaram visíveis a partir dos três pontos amostrados em 16:9. A renderização e a leitura do fotograma em movimento seguem para o Editor. [Roteiro da Sala 2](VALIDACAO_4C_SALA2.md)

A v1.73 integrou o kit e o contraste temporal ao Saguão. A simulação confirmou as rotas da entrada e da espera e as linhas de mira das fontes. O casaco claro continua sendo a pista visual de Marta. A leitura, a atuação e a comparação em jogo seguem para o Editor. [Roteiro do Saguão](VALIDACAO_4C_SAGUAO.md)

A v1.74 integrou o kit e o contraste temporal à Administração. A simulação cobriu as rotas nas duas épocas, a aproximação ao quadro e cinco pontos de mira para a cópia após a abertura da gaveta. [Roteiro da Administração](VALIDACAO_4C_ADMINISTRACAO.md)

A v1.75 integrou o kit e o contraste temporal ao Arquivo Fechado. A inspeção confirmou as posições numeradas e a simulação manteve as rotas ao catálogo, às estantes e ao leitor. Quatro posições permitiram mirar no rolo no quadro de revelação e no fim do clipe. [Roteiro do Arquivo Fechado](VALIDACAO_4C_ARQUIVO.md)

A v1.76 estendeu o kit e o contraste temporal a A Última Sessão. As dez fases receberam a integração 4C. Na sala final, a simulação confirmou o acesso às cinco estações, a circulação pelos corredores laterais e o enquadramento da tela e do letreiro em 16:9. [Roteiro de A Última Sessão](VALIDACAO_4C_ULTIMA_SESSAO.md)

**Acompanhamento 4A · Cabine — v1.65.** Em relação a A-014, a Cabine recebeu materiais com três faixas de luz e sombras duras configuradas nas luzes principais. Em relação a A-016, o preto e branco do Passado é um passe da câmera registrado nos dois renderers, independente da opção de efeitos. As variantes HLSL e as referências serializadas passaram. Legibilidade e desempenho em execução continuam pendentes, conforme A-015 e A-026. Consulte o [roteiro da prova visual](VALIDACAO_4A_CABINE.md).

**Reestruturação 7 · Circulação da Cabine — v1.90.** A simulação da cena atual e a consulta nativa de colisores em uma cena temporária confirmaram os percursos nas duas épocas, o espaço para empurrar o carrinho e a travessia após a abertura da grade. O teste da resposta física em Play Mode está no [roteiro de circulação](VALIDACAO_7_CABINE.md).

**Reestruturação 7 · Cabine ampliada — v1.91.** A inspeção conferiu 66 GUIDs referenciados, 24 instâncias de poltrona e as referências locais da cena. A verificação por amostras de até 5 cm cobriu a chegada, os bloqueios de época, os gatilhos de coleta e saída, a manobra de 1,90 m do carrinho e a passagem pelo painel e compartimento. [Roteiro integrado](VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha)

**Reestruturação 7 · Saguão ampliado — v1.92.** A consulta nativa confirmou oito trechos de circulação e a validação em Play Mode cobriu as fontes, a comparação, a memória e o avanço à Administração. A fase traz nove prefabs de modelos Blender e sete materiais independentes para as artes. A Bomboniere tem fachada e planta de atendimento propostas na galeria leste. [Roteiro](VALIDACAO_7_SAGUAO.md)

**Reestruturação 7 · Bomboniere — v1.93.** O Editor confirmou as rotas em ambas as épocas e nove clips com curvas editáveis. O teste de Play Mode atravessou a área, acionou os cinco equipamentos e manteve a progressão do Saguão ao consultar o recibo opcional. [Roteiro](VALIDACAO_7_BOMBONIERE.md)

**Reestruturação 7 · Bilheteria ampliada — v1.94.** A consulta de colisores cobriu a fila, os desvios e a passagem de serviço. A fase passou em Play Mode nas duas ordens de leitura, com pausa durante a abertura da gaveta, retorno de época, gravação da memória e avanço à Manutenção. [Roteiro](VALIDACAO_7_BILHETERIA.md)

**Reestruturação 7 · Manutenção ampliada — v1.95.** Passaram a circulação nas duas épocas, a interação com as sete estações, a liberação animada do registro, a memória e a transição ao Depósito em Play Mode. [Roteiro](VALIDACAO_7_MANUTENCAO.md)

**Reestruturação 7 · Depósito ampliado — v1.96.** A cápsula passou nas quatro combinações de encaixe de cada época. O teste nativo confirmou o empurrão físico, a reposição, o bloqueio da passagem até 2/2 e o avanço ao Corredor de Serviço. [Roteiro](VALIDACAO_7_DEPOSITO.md)

**Reestruturação 7 · Corredor de Serviço ampliado — v1.97.** O Play Mode reproduziu a colisão do feixe com o jogador ao mirar para o rodapé. Os raios filtram o próprio jogador e mantêm as obstruções do cenário. Passaram o contraste em Padrão e Econômica, a ordem das marcas, a abertura da grade e a transição à Sala 2. [Roteiro](VALIDACAO_7_CORREDOR.md)

**Reestruturação 7 · Sala 2 ampliada — v1.98.** Passaram a circulação, o enquadramento em três pontos, as nove combinações, o movimento do novo projetor, o registro após a revelação e a transição ao Saguão em Play Mode. [Roteiro](VALIDACAO_7_SALA2.md)

**Reestruturação 7 · Administração ampliada — v1.99.** O ensaio confirmou a circulação, as três fontes, a escolha pelo teclado virtual, o retorno da pausa, a leitura do protocolo após os 46 cm de abertura e o avanço ao Arquivo Fechado. [Roteiro](VALIDACAO_7_ADMINISTRACAO.md)

**Reestruturação 7 · Arquivo Fechado ampliado — v1.100.** A circulação nas duas épocas, as permutas, o bloqueio na abertura e o avanço a A Última Sessão com o rolo B passaram na Unity. [Roteiro](VALIDACAO_7_ARQUIVO.md)

**Reestruturação 7 · A Última Sessão ampliada — v1.101.** A Unity conferiu a circulação, o enquadramento, os requisitos dos rolos, a pausa em cada depoimento, o epílogo, o retorno ao menu e a memória final. [Roteiro](VALIDACAO_7_ULTIMA_SESSAO.md)

**Reestruturação 8 · Puzzles e dicas na Cabine — v1.102.** O programa identifica as marcas fora de ordem e a placa do painel indica a ordem de operação. O HUD informa metas e H abre ajuda opcional. [Roteiro e curva da campanha](VALIDACAO_8_DICAS_CABINE.md)

**Reestruturação 8 · Pistas e dicas da Bilheteria — v1.103.** A dedução cruza assento, série e etiqueta. Os testes conferiram as duas ordens de leitura, as gavetas, o registro e o avanço à Manutenção. [Roteiro](VALIDACAO_8_DICAS_BILHETERIA.md)

**Reestruturação 8 · Pistas e dicas da Manutenção — v1.104.** A investigação cruza o horário de Inês com o diagrama do Passado e as placas do quadro no Presente. O ensaio conferiu a instalação, as nove combinações e o avanço ao Depósito. [Roteiro](VALIDACAO_8_DICAS_MANUTENCAO.md)

**Reestruturação 8 · Pistas e dicas do Depósito — v1.105.** O ensaio cruzou os símbolos das caixas com o mapa e as placas. Passaram as duas ordens de encaixe com a física da Unity, a solução sem ajuda, a reposição, a abertura da passagem e o avanço ao Corredor de Serviço. [Roteiro](VALIDACAO_8_DICAS_DEPOSITO.md)

**Reestruturação 8 · Pistas e dicas do Corredor de Serviço — v1.106.** A ficha de ronda orientou a leitura de três símbolos sob a lanterna. O ensaio conferiu o feixe em Padrão e Econômica, a rejeição fora de ordem, a grade e o avanço à Sala 2. [Roteiro](VALIDACAO_8_DICAS_CORREDOR.md)

**Reestruturação 8 · Pistas e dicas da Sala 2 — v1.107.** A dedução usa a ficha de Helena e as duas tabelas do console. As nove combinações, a pausa, a revelação, a leitura e o avanço ao Saguão passaram. [Roteiro](VALIDACAO_8_DICAS_SALA2.md)

**Reestruturação 8 · Pistas e dicas do Saguão — v1.108.** Programa, relatório e depoimento foram cruzados em duas ordens de leitura. Passaram as duas rejeições, a ajuda com retorno à mesma seleção, a passagem pela Bomboniere e o avanço à Administração. [Roteiro](VALIDACAO_8_DICAS_SAGUAO.md)

**Reestruturação 8 · Pistas e dicas da Administração — v1.109.** O ensaio cruzou a assinatura, a medição e o envio. Passaram a ordenação, a rejeição das hipóteses incompatíveis, a consulta e a ajuda no quadro, a espera pela gaveta e o avanço ao Arquivo Fechado. [Roteiro](VALIDACAO_8_DICAS_ADMINISTRACAO.md)

**Reestruturação 8 · Pistas e dicas do Arquivo Fechado — v1.110.** O ensaio combinou as relações da ficha de Helena com a ordem de leitura da estação. As duas partidas conferiram as trocas no Passado, a recusa no Presente, a abertura completa da tampa e a chegada a A Última Sessão com o Rolo B. [Roteiro](VALIDACAO_8_DICAS_ARQUIVO.md)

**Reestruturação 8 · Pistas e dicas de A Última Sessão — v1.111.** O ensaio relacionou o formato indicado no Presente a uma das três máscaras disponíveis no Passado. Passaram as recusas com os rolos montados, a configuração correta, a pausa de cada depoimento e o encerramento com Memórias 10/10. [Roteiro](VALIDACAO_8_DICAS_ULTIMA_SESSAO.md)

**Reestruturação 8 · Progressão da campanha — v1.112 documental.** Em Play Mode na versão 1.111.0, duas partidas atravessaram as dez fases com e sem ajuda. Passaram a derrota e a reposição na Cabine, o destino de Continuar, a passagem da lanterna e do rolo B, o epílogo e a verificação das dez memórias em outro processo. [Roteiro e curva de dificuldade](VALIDACAO_8_PROGRESSAO_CAMPANHA.md)

**Reestruturação 9 · Corpo e rig de Lia — v1.113.** A fonte Blender reabriu com 51 ossos e pesos normalizados. A Unity reconheceu o Avatar Humanoid e conferiu o clipe, a câmera e a troca de mão livre pela empunhadura. Uma passagem automatizada concluiu a campanha com o prefab novo. [Fonte, capturas e validação](VALIDACAO_9_LIA.md)

**Reestruturação 9 · Locomoção de Lia — v1.114.** O ensaio conferiu a mistura dos clipes pela velocidade da cápsula, a mudança de pose ao agachar, saltar e aterrissar e a resposta ao bloqueio de movimento. A mira e o feixe permaneceram livres, e a campanha voltou a chegar ao epílogo e a Memórias 10/10. [Clipes e validação](VALIDACAO_9_LOCOMOCAO_LIA.md)

**Reestruturação 9 · Gestos e ferramentas de Lia — v1.115.** O ensaio conferiu respostas da porta e do projetor, coletas físicas, empurrão até a placa e o retorno das mãos ao vencer. Passaram a guarda da lanterna com feixe desligado, a pausa, a troca de época e o reequipamento. Duas passagens completas chegaram a Memórias 10/10. [Clipes e demonstração](VALIDACAO_9_GESTOS_LIA.md)

**Reestruturação 9 · Marta no Saguão — v1.116.** O prefab de Marta passou de formas primitivas para cinco malhas com rig. O repouso e o gesto do ingresso usam clipes nativos. A conversa preserva o colisor, a pista e a regra das três fontes. [Evidências do Saguão](VALIDACAO_9_MARTA.md)

**Reestruturação 9 · Porta técnica e grade da Cabine — v1.117.** Os clipes têm seis chaves e efeito no início da subida. O ensaio mediu o vão e confirmou bloqueio, travessia em pé, pausa, troca de época e reinício. [Porta e grade da Cabine](VALIDACAO_9_PORTA_GRADE_CABINE.md)

**Reestruturação 9 · Gavetas da Bilheteria — v1.118.** A folha carrega frente, fundo, laterais e pasta. O fim do estado **Abrir** libera a leitura. O clipe exclusivo tem seis chaves e um evento de áudio espacial. [Gavetas da Bilheteria](VALIDACAO_9_GAVETAS_BILHETERIA.md)

**Reestruturação 9 · Gaveta do protocolo da Administração — v1.119.** Quatro colisores e a pilha estão na bandeja. O clique do quadro inicia a curva e o evento de áudio acompanha a partida. A faixa e a leitura são liberadas na pose final. [Gaveta da Administração](VALIDACAO_9_GAVETA_ADMINISTRACAO.md)

**Reestruturação 9 · Rolos do projetor temporal — v1.120.** O clipe tem sete chaves por rolo e 0,95 s de duração. O Animator segura a próxima volta enquanto o clipe atual termina. Um mesmo prefab leva as curvas, as marcas e a fonte na carcaça às dez fases. [Rolos do projetor](VALIDACAO_9_ROLOS_PROJETOR.md)

**Reestruturação 9 · Obturador da Sala 2 — v1.121.** A folha corre por duas guias, passa à frente da objetiva e mantém 34 cm de curso. A tela aparece depois de liberar o vidro nos três resultados. [Obturador e validação](VALIDACAO_9_OBTURADOR_SALA2.md)

**Reestruturação 9 · Tampa do rolo B — v1.122.** A tampa e o puxador percorrem 89 cm com dois colisores móveis. As guias deixam um vão de 93,4 × 60,5 cm. A revelação do rolo e da faixa ocorre após a tampa parar. [Tampa do rolo B](VALIDACAO_9_TAMPA_ROLO_B.md)

**Reestruturação 9 · Tampa da Manutenção — v1.123.** A chapa e o friso sobem 1,43 m atrás da frente do alojamento com dois colisores móveis. A folha fica dentro do nicho e é liberada depois da parada. [Tampa da Manutenção](VALIDACAO_9_TAMPA_MANUTENCAO.md)

**Reestruturação 9 · Cabine e A Última Sessão — v1.124.** A tampa de Helena usa uma frente recuada para manter a passagem. O obturador final libera a lente antes da imagem, e o primeiro depoimento tem o tempo de leitura preservado. [Lote de apresentação](VALIDACAO_LOTE_V1_124.md)

**Reestruturação 14 · Menu e HUD — v1.125.** A lista do menu anterior usava avisos de 13 px. A revisão separa as fases, amplia os avisos a 17 px e adota fonte SDF. A Cabine ganha objetivo de 23 px e relógio de 36 px na referência de 720p. [Interface e validação](VALIDACAO_INTERFACE_V1_125.md)

**Reestruturação 14 · Leitura, pausa e resultado — v1.126.** A pausa em Enter e Esc foi conferida em todas as fases. Na Cabine, o ensaio cobriu leitura, mudança de dica, retorno ao controle, derrota e vitória com foco no próximo comando. [Painéis e validação](VALIDACAO_PAINEIS_V1_126.md)

**Reestruturação 14 · Interface da campanha — v1.127.** A revisão migrou 146 textos e 72 campos. Os testes verificaram os textos em HUDs, cartões e resultados durante a progressão dos puzzles. [Capturas e validação](VALIDACAO_CAMPANHA_UI_V1_127.md)

**Reestruturação 14 · Telas, inventário e transições — v1.128.** A validação cobriu Configurações no menu e na pausa, as preferências após reabrir o perfil, a paginação das dez memórias, o aviso temporal e os atalhos de inventário. [Capturas e validação](VALIDACAO_TELAS_V1_128.md)

**Reestruturação 13 · Conquistas da campanha — v1.134.** Quatro marcos partem de estados já gravados pela campanha. O melhor valor do perfil fica separado da tentativa atual. [Conquistas e validação](VALIDACAO_CONQUISTAS_V1_134.md)

**Reestruturação 13 · Relíquia e conquista — v1.133.** A ficha de cortesia ganhou uma pista no Saguão e um desbloqueio único no perfil. O painel diferencia o estado oculto do estado desbloqueado. [Segredo e validação](VALIDACAO_SEGREDO_V1_133.md)

**Reestruturação 14 · Novo Jogo, abertura e apresentação — v1.129.** O lote verificou perfis novos e concluídos, as setas do menu, o fluxo entre plano e leitura, a campanha 10/10 e a restauração da v1.80. [Abertura e roteiro](VALIDACAO_LOTE_V1_129.md)

**Reestruturação 15 · Ensaio Windows — v1.135.** A Cabine passou por derrota, reinício, vitória, avanço e reabertura do perfil. A matriz de apresentação registra os pontos que ainda exigem teclado, mouse e escuta na sala. [Ensaio Windows](VALIDACAO_APRESENTACAO_V1_135.md)

**Reestruturação 14 e 15 · Pausa e saída — v1.136.** O aviso informa a perda da tentativa quando o jogador volta ao menu. Os testes de entrada e áudio são registrados no executável. [Confirmação de saída](VALIDACAO_PAUSA_V1_136.md)

**Entrega acadêmica V2 · 02/12.** O GUID de 31 caracteres em "Assets/TheLastSection/Audio/Passos.meta" foi ajustado para 32. A busca pelo GUID anterior encontrou apenas o próprio arquivo. A execução da Cabine detectou referências vazias de inventário nas fases seguintes. Os nove vínculos foram restaurados. [Ensaios e pacotes da V2](ENTREGA_V2.md)

**Fechamento técnico v1.137.** Campanha concluída com 10/10 memórias nos dois presets, 20 cenários medidos no Windows e assets de arte e áudio verificados. O mapa interligado saiu do escopo ativo. [Registro](FECHAMENTO_V1_137.md)

**Iluminação, terror e efeitos v1.138.** As onze cenas da build abriram sem componentes com scripts ausentes. O Windows registrou 40 combinações de fase, preset e época. Os ensaios conferiram os mecanismos, o Corredor, a pausa e a retomada. Duas passagens da campanha chegaram a 10/10 memórias, confirmadas em outro processo. [Registro](VALIDACAO_ATMOSFERA_V1_138.md)

**Narrativa e cutscenes v1.139.** As Timelines da abertura, da transição e da câmera final foram integradas. O Windows conferiu os vinte vestígios, nas dez fases e nos dois presets. A campanha chegou ao epílogo em duas passagens completas. [Validação](VALIDACAO_NARRATIVA_V1_139.md)

**NPCs e interações opcionais v1.140.** Oito personagens com diálogo opcional, sete rotinas com deslocamento e 21 ações testadas nos dois presets. A mira e a liberação do controle passaram nos ensaios de conversa, assento, exame e mecanismos. Marta passou pela conversa da investigação no executável. [Validação](VALIDACAO_NPCS_V1_140.md)

**Segredos, relíquias e conquistas v1.141.** O Windows conferiu a coleção de 12 itens nos dois presets e em outro processo. O Depósito passou pela recusa e pela liberação animada. Na Sala 2, um anteparo interrompeu o feixe e ocultou o anel. As duas rotas da campanha confirmaram 10/10 memórias, os marcos de puzzle e os avisos do epílogo. [Validação](VALIDACAO_SEGREDOS_V1_141.md)

**Reorganização e entrega v1.143.** A Unity abriu as quinze cenas do projeto e importou 155 prefabs. O inventário registra 12.005 objetos e 1.036 GUIDs. Os assets estão sob Assets por tipo e as cenas jogáveis usam os nomes do menu. [Inventário e documentos](VALIDACAO_ORGANIZACAO_V1_143.md)
