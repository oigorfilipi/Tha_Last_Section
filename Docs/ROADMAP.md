# Roadmap de revisão

A revisão v1.146 corrige a relíquia da Manutenção e os encaixes do Corredor e usa a bomboniere como referência para equipamentos, mobiliário e armazenamento. O contato das mãos e a leitura dos fotogramas entram no mesmo passe de acabamento. [Revisão artística e validação](VALIDACAO_ARTE_V1_146.md)

Consolidado em **17/11/2026** a partir da [auditoria](AUDITORIA.md). A etapa 1 está concluída. O usuário autorizou a tarefa 2A, que iniciou pela validação dos controles e da física. Cada entrega termina com demonstração, registro e autorização do usuário para a seguinte.

A revisão do layout local da Bilheteria restaura a interação com o canhoto e o acesso ao Carimbo de sessão. [Validação](VALIDACAO_9_GAVETAS_BILHETERIA.md#layout-editado-em-02122026)

A conferência do layout local da Manutenção ajusta a posição de Raul e a leitura das placas, com o percurso revalidado até o Depósito. [Conferência da Manutenção](VALIDACAO_7_MANUTENCAO.md#conferência-do-layout-atual)

A Manutenção agora exibe o bilhete e a relíquia na edição da cena, com o comportamento por época validado em Play Mode. [Edição dos colecionáveis](VALIDACAO_7_MANUTENCAO.md#edição-dos-colecionáveis)

O Depósito adota a numeração das vagas do layout local. O mapa, a reposição, os colecionáveis e o acesso ao Corredor de Serviço passaram no ensaio. [Conferência do Depósito](VALIDACAO_7_DEPOSITO.md#conferência-do-layout-atual)

O layout local da Sala 2 e do Saguão passou na projeção, na comparação e na progressão. A revisão ajusta os dois assentos e o acesso ao refrigerador. [Validação da Sala 2](VALIDACAO_7_SALA2.md#conferência-do-layout-atual) · [Validação do Saguão](VALIDACAO_7_SAGUAO.md#conferência-do-layout-atual)

A conferência do layout local da Administração validou o acesso às três fontes, a gaveta de apoio, a conversa com Samuel e a progressão até o Arquivo Fechado. [Conferência da Administração](VALIDACAO_7_ADMINISTRACAO.md#conferência-do-layout-atual)

A conferência do layout local do Arquivo Fechado validou os acervos, as pistas, os dois segredos e o avanço para A Última Sessão com o rolo B. [Conferência do Arquivo Fechado](VALIDACAO_7_ARQUIVO.md#conferência-do-layout-atual)

A revisão local de A Última Sessão reativou a interface e percorreu a montagem, a exibição completa e o encerramento da campanha. O atalho para pular também passou. [Conferência de A Última Sessão](VALIDACAO_7_ULTIMA_SESSAO.md#conferência-do-layout-atual)

A entrega v1.147 reúne a auditoria da versão atual, os modelos adicionados, a documentação oficial e a distribuição Windows x64. [Relatório](ENTREGA_OFICIAL.md)

## Reestruturação geral — sequência de entregas

A revisão mais recente amplia o plano da v1.80. A sequência abaixo governa as próximas entregas na branch `feature/reestruturacao-geral`. O plano anterior continua como histórico e detalhamento dos problemas levantados. Use a [auditoria de retomada](AUDITORIA.md#retomada-da-reestruturação) e o [registro de recuperação](BACKUP_E_RECUPERACAO.md).

| Etapa | Escopo e teste de saída |
|---|---|
| 0 · Backup | Cópia física, tag e branch conferidas. A prova v1.129 abriu as onze cenas da cópia de recuperação no Unity 6000.6.6f1. [Recuperação](BACKUP_E_RECUPERACAO.md) |
| 1 · Auditoria e planejamento | Inventário atual, dependências e conflitos registrados. Referências organizadas por ambiente. |
| 2 · Estrutura e animações | Inventário e vínculos conferidos na v1.82. O teste isolado reproduziu a liberação antecipada do registro da Bilheteria. A conferência em Play Mode está descrita nos docs. [Estrutura](ESTRUTURA_DO_PROJETO.md) · [Animações](ANIMACOES.md) |
| 3 · Blender e Unity | Prova validada no Editor na v1.84. A alavanca foi importada com dimensões corretas, pivô, três materiais e clip de 1 s com rotação de 70°. [Fluxo Blender → Unity](PIPELINE_BLENDER_UNITY.md) |
| 4 · Gameplay | O jogador confirmou a gaveta da Bilheteria e a reposição do carrinho. A v1.86 amplia a mira do carrinho. A v1.87 corrige o espaço para levantar e o pivô da câmera. A revisão nativa da recuperação, da placa, da câmera e da colisão permanece no roteiro. [Roteiro da Cabine](VALIDACAO_2A.md#agachamento-e-colisões-na-v187) · [Bilheteria](VALIDACAO_2C3_BILHETERIA.md#sincronização-da-gaveta-na-v185) |
| 5 · Inventário e ferramentas | A v1.88 integra cinco slots. A v1.88.1 libera a lanterna a partir do Corredor de Serviço e inicia cada cena de mãos vazias. Testar os atalhos e o feixe no Editor. [Roteiro do inventário](VALIDACAO_INVENTARIO.md) |
| 6 · Arte piloto | A v1.89 entrega a cena de comparação Unity com arte Low-Poly e Cinema Toon. A renderização passou em PC e Mobile, incluindo o reteste após o ajuste de luz. A fonte `.blend` aguarda geração no Blender local. [Cabine piloto](CABINE_PILOTO.md) |
| 7 · Arquitetura e circulação | A v1.91 amplia a Cabine, a v1.92 amplia o Saguão e a v1.93 abre a Bomboniere. A v1.94 amplia a Bilheteria. A v1.95 amplia a Manutenção, com oficina, consulta e galeria do quadro elétrico. A v1.96 amplia o Depósito e valida o puzzle das duas caixas com a física em Play Mode. A v1.97 alonga o Corredor de Serviço e valida a revelação das marcas nas duas qualidades. A v1.98 amplia a Sala 2 e valida as respostas da projeção e o enquadramento do fotograma. A v1.99 amplia a Administração, com novas áreas de consulta e arquivo e validação da cronologia pelo teclado virtual. A v1.100 amplia o Arquivo Fechado, com salas de acervo e validação do avanço com o rolo B. A v1.101 amplia A Última Sessão e conclui a ampliação arquitetônica das dez fases. A conferência manual em campanha segue pendente. A v1.102 inicia a frente de puzzles pelo cruzamento de pistas na Cabine. [Cabine](VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha) · [Saguão](VALIDACAO_7_SAGUAO.md) · [Bomboniere](VALIDACAO_7_BOMBONIERE.md) · [Bilheteria](VALIDACAO_7_BILHETERIA.md) · [Manutenção](VALIDACAO_7_MANUTENCAO.md) · [Depósito](VALIDACAO_7_DEPOSITO.md) · [Corredor de Serviço](VALIDACAO_7_CORREDOR.md) · [Sala 2](VALIDACAO_7_SALA2.md) · [Administração](VALIDACAO_7_ADMINISTRACAO.md) · [Arquivo Fechado](VALIDACAO_7_ARQUIVO.md) · [A Última Sessão](VALIDACAO_7_ULTIMA_SESSAO.md) |
| 8 · Puzzles e dicas | A v1.102 cruza as marcas do programa do Passado com a ordem do painel no Presente e oferece três níveis de ajuda na Cabine. A v1.103 cruza assento, série e etiqueta na Bilheteria. A v1.104 cruza o horário, o diagrama e os seletores na Manutenção. A v1.105 relaciona os símbolos das caixas aos códigos das vagas no Depósito. A v1.106 relaciona a ficha de ronda com os símbolos revelados pela lanterna no Corredor de Serviço. A v1.107 cruza a ficha de Helena com a tabela de lentes e o índice do rolo na Sala 2. A v1.108 cruza programação, relatório e depoimento no Saguão. A v1.109 pede a cronologia e a conclusão da Administração antes de abrir a gaveta. A v1.110 cruza a ficha e a sequência do leitor no Arquivo Fechado. A v1.111 cruza o formato da mesa com o seletor de máscaras em A Última Sessão. A v1.112 registra duas passagens completas em Play Mode, com e sem dicas, e a reabertura com dez memórias. [Cabine e curva da campanha](VALIDACAO_8_DICAS_CABINE.md) · [Bilheteria](VALIDACAO_8_DICAS_BILHETERIA.md) · [Manutenção](VALIDACAO_8_DICAS_MANUTENCAO.md) · [Depósito](VALIDACAO_8_DICAS_DEPOSITO.md) · [Corredor](VALIDACAO_8_DICAS_CORREDOR.md) · [Sala 2](VALIDACAO_8_DICAS_SALA2.md) · [Saguão](VALIDACAO_8_DICAS_SAGUAO.md) · [Administração](VALIDACAO_8_DICAS_ADMINISTRACAO.md) · [Arquivo Fechado](VALIDACAO_8_DICAS_ARQUIVO.md) · [A Última Sessão](VALIDACAO_8_DICAS_ULTIMA_SESSAO.md) · [Validação da campanha](VALIDACAO_8_PROGRESSAO_CAMPANHA.md) |
| 9 · Arte e animações | A v1.113 integra o corpo completo de Lia, o rig, as mãos de primeira pessoa e a empunhadura da lanterna. A v1.114 integra repouso, caminhada, corrida, agachamento, salto e aterrissagem. [Locomoção de Lia](VALIDACAO_9_LOCOMOCAO_LIA.md). A v1.115 acrescenta os gestos e o manuseio da lanterna. [Gestos de Lia](VALIDACAO_9_GESTOS_LIA.md). A v1.116 remodela Marta e liga o gesto do ingresso ao depoimento no Saguão. [Marta](VALIDACAO_9_MARTA.md). A v1.117 revisa a abertura e o vão da porta técnica e da grade. [Porta e grade da Cabine](VALIDACAO_9_PORTA_GRADE_CABINE.md). A v1.118 revisa as gavetas e a leitura do registro da Bilheteria. [Gavetas da Bilheteria](VALIDACAO_9_GAVETAS_BILHETERIA.md). A v1.119 integra a pilha, os colisores e a leitura na gaveta da Administração. [Gaveta da Administração](VALIDACAO_9_GAVETA_ADMINISTRACAO.md). A v1.120 revisa curvas, marcas e resposta às trocas nos rolos do projetor temporal. [Rolos do projetor temporal](VALIDACAO_9_ROLOS_PROJETOR.md). A v1.121 revisa as guias, o curso e a revelação da Sala 2. [Obturador da Sala 2](VALIDACAO_9_OBTURADOR_SALA2.md). A v1.122 revisa as guias, os colisores e a liberação do rolo B em Arquivo Fechado. [Tampa do rolo B](VALIDACAO_9_TAMPA_ROLO_B.md). A v1.123 encaixa a folha da Manutenção num nicho e sincroniza a leitura com a abertura. [Tampa da Manutenção](VALIDACAO_9_TAMPA_MANUTENCAO.md). A v1.124 integra a tampa de Helena e o obturador de A Última Sessão, com pacote Windows. [Lote de apresentação](VALIDACAO_LOTE_V1_124.md). Produzir personagens, equipamentos, móveis e mecanismos com fontes editáveis, rig ou pivôs e clips. [Modelo e rig de Lia](VALIDACAO_9_LIA.md). Conferir keyframes, colisores e encaixes. |
| 10 · Luz e terror | A v1.138 conclui o ajuste de penumbra e os focos de percurso nas dez fases. A lanterna revela as marcas do Corredor, e as luzes dos equipamentos acompanham o estado de uso. [Validação e capturas](VALIDACAO_ATMOSFERA_V1_138.md) |
| 11 · NPCs e interações | A v1.140 instala oito personagens do Passado em sete fases e 21 ações opcionais na campanha. As conversas, os assentos, as leituras e os mecanismos têm prefabs editáveis. [Elenco e controles](VALIDACAO_NPCS_V1_140.md) |
| 12 · Narrativa e cutscenes | A v1.139 integra os dois cartões de abertura, as nove passagens, os vestígios das dez fases e os depoimentos finais puláveis. [Sequências e validação](VALIDACAO_NARRATIVA_V1_139.md) |
| 13 · Segredos e recompensas | A v1.141 integra 12 descobertas em oito fases e 14 conquistas. Catálogos editáveis, avisos animados, compatibilidade com a ficha e persistência confirmados. [Validação](VALIDACAO_SEGREDOS_V1_141.md) |
| 14 · Interface e apresentação | A v1.127 aplica a fonte SDF aos HUDs e cartões da campanha. A v1.128 revisa telas auxiliares e inventário. A v1.129 conclui a confirmação de Novo Jogo e a navegação do menu, com plano pulável da Cabine. A v1.135 verifica a Cabine no executável e prepara o perfil de ensaio. A v1.136 avisa sobre a perda da tentativa ao voltar ao menu pela pausa. [Confirmação de saída](VALIDACAO_PAUSA_V1_136.md) · [Ensaio Windows](VALIDACAO_APRESENTACAO_V1_135.md) · [Campanha](VALIDACAO_CAMPANHA_UI_V1_127.md) · [Telas auxiliares](VALIDACAO_TELAS_V1_128.md) · [Abertura](VALIDACAO_LOTE_V1_129.md) |
| 15 · Polimento e entrega | A v1.130 conclui o controle de Ambiência e ajusta as transições. A v1.135 mede três cenas em duas resoluções e dois presets e registra o roteiro acadêmico. Conferir a escuta e os controles no equipamento da apresentação, as demais cenas e o carregamento. [Áudio](VALIDACAO_AUDIO_V1_130.md) · [Ensaio Windows](VALIDACAO_APRESENTACAO_V1_135.md) |

As nove imagens foram usadas como referência de composição. A Bomboniere ocupa a galeria leste do Saguão na v1.93. O recibo do Passado complementa a história de Marta. [Implantação e validação](VALIDACAO_7_BOMBONIERE.md)

| Ambiente | Aplicação proposta |
|---|---|
| Cabine | Usar madeira, luminárias quentes e enquadramento simétrico na chegada. Organizar a área técnica em torno do projetor, da bancada e do carrinho. |
| Bilheteria | Trabalhar atendimento, altura dos guichês e uma fila que conduz ao ponto de venda e deixa claro o acesso de funcionários. |
| Manutenção | Aproveitar a silhueta dos equipamentos analógicos, bobinas, conduítes e bancadas. Deixar o circuito rastreável pelo espaço. |
| Depósito | Usar latas de filme e estantes altas. Separar circulação, triagem e a área útil para manobrar as caixas. |
| Sala 2 | Adaptar o projetor com rolos aparentes e usar a posição de operação para ligar o equipamento à tela. |
| Saguão | Explorar pé-direito, composição aberta, assentos e cartazes junto aos trajetos do público. |
| Administração | Organizar a sala como local de trabalho, com mesa, arquivos e objetos junto aos pontos em que seriam usados. |
| A Última Sessão | Usar fileiras, luzes laterais, corredor central e tela como ponto focal da conclusão. |
| Bomboniere | Usar balcão, vitrine, máquina de pipoca, cardápio e estoque de apoio. Definir fluxo de atendimento e circulação. |
| Corredor de Serviço e Arquivo Fechado | Desenvolver referências próprias. Contrastar o corredor longo com pontos de orientação e o arquivo com divisões por catálogo, rotas entre estantes e uma estação de consulta. |

## Critérios comuns de entrega

- Trabalhar sobre a base existente, preservando alterações do usuário e recursos funcionais.
- Definir um comportamento pequeno, seus arquivos afetados e um teste com resultado observável.
- Validar caminho correto, erro/ação fora de ordem, pausa, reinício e persistência quando envolvidos. Teste estático não substitui Play Mode.
- Não declarar concluída uma integração ainda não executada. Se o ambiente não permitir testar, registrar limitação e roteiro; aguardar a validação necessária antes de avançar sobre essa dependência.
- Atualizar README, GDD, Técnica, Projeto e registros de Docs conforme a mudança. Histórias geral e por fase permanecem no GDD, separadas de propostas.
- Versionar em commit/tag incrementais; registrar separadamente push/release. Não reservar versões futuras como se já existissem.
- Não incluir melhoria visual ampla em correção de gameplay. Quando um símbolo, feedback ou interface for necessário à solução, limitar a alteração ao requisito da entrega.

## Etapa 1 — Auditoria e diagnóstico

**Situação:** inspeção estática/documentação concluídas; validação em Unity pendente.

Entregues: inventário com hashes, cobertura de código e recursos, análise individual das dez fases, achados priorizados, checklist acadêmico, testes T-01–12, decisões e este plano. Não foram alterados recursos do jogo. Compilações isoladas anteriores foram reaproveitadas após confirmação de conteúdo idêntico.

## Etapa 2 — Correção da gameplay

Objetivo: assegurar que as regras existentes possam ser compreendidas, concluídas e repetidas antes de ampliar mapas.

**Situação de 2A:** compilação e configuração conferidas. A inicialização do licenciamento bloqueou a execução na Unity. Os casos de Play Mode estão registrados em [VALIDACAO_2A.md](VALIDACAO_2A.md).

**Situação de 2B.1:** implementação em v1.40 após o pedido de continuidade. A troca é recusada quando um colisor de destino invade a cápsula do jogador. A inspeção cobriu as dez cenas. A geometria e a compilação passaram e a validação em jogo segue no [roteiro 2B.1](VALIDACAO_2B1.md).

**Situação de 2B.2:** implementação em v1.41. A colisão acompanha as folhas animadas, o clipe libera o fragmento e formas distinguem as caixas e vagas. A próxima etapa é 2C.1, após autorização. [Verificações e Play Mode](VALIDACAO_2B2.md).

**Situação de 2C.1:** implementação em v1.42 após autorização. A seleção de fases e Continuar compartilham a ordem de conclusões. Os testes de lógica e a compilação passaram. Os casos de save nativo e carregamento de cenas estão em [VALIDACAO_2C1](VALIDACAO_2C1.md). Checkpoints intermediários serão reavaliados após definir a duração dos mapas.

**Situação de 2C.2:** implementada em v1.43. O resultado permite seguir para a próxima fase desbloqueada e o epílogo da Última Sessão permite encerrar a campanha. A compilação e os testes de lógica/configuração passaram. Renderização do HUD, carregamento e save nativos dependem do [roteiro 2C.2](VALIDACAO_2C2.md).

**Situação de 2C.3 · Cabine:** em v1.44, o HUD explica a coleta por contato e indica o item que falta. A compilação, os testes de lógica e a conferência dos recursos passaram. O licenciamento manteve a rota em jogo pendente. Os [casos da Cabine](VALIDACAO_2C3_CABINE.md) aguardam execução.

**Situação de 2C.3 · Bilheteria:** em v1.45, a mira acompanha as duas pistas e a gaveta realmente aberta. Testes isolados de conclusão, repetição e avanço passaram. Consulte o [roteiro da Bilheteria](VALIDACAO_2C3_BILHETERIA.md) para confirmar a fase em jogo.

**Situação de 2C.3 · Manutenção:** em v1.46, o objetivo acompanha o item que falta e o registro só é liberado após a tampa subir. Os testes isolados de conclusão, repetição e avanço passaram. A execução em jogo está no [roteiro da Manutenção](VALIDACAO_2C3_MANUTENCAO.md).

**Situação de 2C.3 · Depósito:** em v1.47, a posição final precisa estar livre e o HUD indica como desobstruir a vaga. Os ensaios isolados de reposição, conclusão e avanço passaram. A física deve ser confirmada no [roteiro do Depósito](VALIDACAO_2C3_DEPOSITO.md).

**Situação de 2C.3 · Corredor de Serviço:** em v1.48, o objetivo indica a posição da marca e o comando de registro. A lógica de lanterna, sequência, conclusão, repetição e avanço passou nos ensaios isolados. O [roteiro do Corredor](VALIDACAO_2C3_CORREDOR.md) registra os testes pendentes no Editor.

**Situação de 2C.3 · Sala 2:** em v1.49, o registro só é revelado perto do fim do fotograma animado. Os ensaios isolados cobriram as nove combinações, conclusão e avanço. Consulte o [roteiro da Sala 2](VALIDACAO_2C3_SALA2.md) para os testes no Editor.

**Situação de 2C.3 · Saguão:** em v1.50, a comparação oferece foco visível, navegação e confirmação pelo teclado. Foram verificados os estados de resposta, a preservação das fontes ao voltar e o avanço isolado. Consulte o [roteiro do Saguão](VALIDACAO_2C3_SAGUAO.md) para executar os casos no Editor.

**Situação de 2C.3 · Administração:** em v1.51, o teclado navega no quadro e no resultado, e a leitura do protocolo depende do fim da animação. Os ensaios isolados e a inspeção da cena passaram. Confira o [roteiro da Administração](VALIDACAO_2C3_ADMINISTRACAO.md) para a validação pendente no Editor.

**Situação de 2C.3 · Arquivo Fechado:** em v1.52, o leitor aceita somente a disposição prevista, a ordem fica fixa durante a abertura e um evento libera o rolo B com a tampa fora da área de coleta. As seis disposições passaram nos ensaios isolados. Consulte o [roteiro do Arquivo Fechado](VALIDACAO_2C3_ARQUIVO.md) para a validação na Unity.

**Situação de 2C.3 · A Última Sessão.** Em v1.53, o epílogo destaca Encerrar campanha e as setas horizontais levam a Jogar novamente. Os ensaios isolados exercitaram montagem, pausas, gravação e retorno ao menu. O [roteiro de A Última Sessão](VALIDACAO_2C3_ULTIMA_SESSAO.md) reúne os casos de Play Mode. As dez fases foram revisadas em código e configuração.

**Situação de 2D · Integridade gráfica da base.** A v1.54 remove referências órfãs do volume padrão e referências legadas no Renderer PC. A inspeção estática confirmou a configuração das duas qualidades e os recursos atualizados da URP. O [roteiro da URP](VALIDACAO_2D.md) registra a conferência de importação, Console e Play Mode ainda pendente.

| Entrega pequena | Trabalho proposto | Dependências / aceitação |
|---|---|---|
| **2A · Movimento e objetos físicos** | Reproduzir na Unity caminhada, corrida, salto, agachar/levantar, carrinho/placa da Cabine e caixas/reposição do Depósito. Corrigir apenas o que falhar; avaliar recuperação do carrinho se houver encurralamento real. | A-001/008. T-02 e rota completa da Cabine T-03 aprovados; sem trocar o controlador por outro sistema nem redesenhar os mapas. Registrar posições/casos de falha. |
| 2B.1 · Segurança temporal | Testar geometria exclusiva e objetos móveis ao alternar; definir rejeição de troca ou reposicionamento seguro somente conforme casos observados, com feedback claro. | A-002. Dez cenas verificadas por grupos, começando Cabine/Depósito; jogador não preso/sem chão, estados preservados. |
| 2B.2 · Leitura e mecanismos | Validar coleta no compartimento, alcance de interação e liberação das colisões durante animação. Dar símbolos/formas às caixas/vagas antes de P&B. | A-010/011. Puzzle executável sem distinção de matiz; bloqueio físico acompanha abertura sem impedir saída. |
| 2C.1 · Progressão e salvamento | Testar conclusões, memórias, reset e primeira fase incompleta; esclarecer o significado de Continuar. Definir se haverá checkpoints antes de criá-los. | A-004/007. T-10 em dados de teste; save pessoal preservado; nenhum desbloqueio indevido ou repetição de recompensa. |
| 2C.2 · Avanço de fase | Adicionar avanço para próxima fase no resultado, mantendo repetir/menu; última fase tem encerramento próprio. Evitar cliques duplicados e carregar somente destino desbloqueado. | A-003 e 2C.1. Caminho Menu → fases 1–10 → final funciona, inclusive após fechar/reabrir. O refinamento cinematográfico virá na etapa 8. |
| 2C.3 · Validação da campanha | Percorrer uma fase por entrega, usando T-05/06. Corrigir objetivos, pistas, estados e bloqueios demonstrados. | Não reimplementar puzzles que já passaram. Cada fase conclui, repete e libera a seguinte antes de avançar à próxima revisão. |
| 2D · Integridade gráfica da base | Conferir no Inspector/Console quatro scripts do Volume padrão e sete referências antigas do Renderer; reparar só dependências com efeito comprovado. | A-005/006. Conservar engine/pacotes; validar as duas qualidades. Se isso impedir 2A, antecipar somente o reparo indispensável e registrar a dependência. |

**Saída da etapa:** campanha atual validada em execução, sem bloqueios conhecidos pendentes; critérios acadêmicos de física, dois desafios, vitória/derrota e reinícios preservados. A aceitação de uma fase não valida automaticamente as outras nove.

## Etapa 3 — Reconstrução e ampliação dos mapas

Objetivo: exploração com propósito, orientação espacial e relações temporais mais fortes. Antes de editar cada cena, definir sua pequena planta e atualizar no GDD o objetivo, a descoberta narrativa e a recompensa. Não construir dez mapas de uma vez.

| Entrega / fase | Espaços e função propostos | Identidade do desafio a preservar/aprofundar |
|---|---|---|
| 3A · Cabine | Chegada, projeção e acesso técnico; teto e ocultação da trajetória das portas | Ensino de época, investigação, carrinho e painel; manter derrota/reinício demonstráveis |
| 3B · Bilheteria | Fila, guichês e arquivo interno | Cruzar assento/mapa e localizar registro |
| 3C · Manutenção | Bancada, quadro e ligação de serviço | Recuperar ferramenta e reconstruir circuito entre épocas |
| 3D · Depósito | Triagem, estoque e rota de manobra | Alterar disposição no Passado para abrir passagem no Presente |
| 3E · Corredor de Serviço | Posto de vigia, curva e saída lateral | Lanterna, alcance e observação de pistas ambientais |
| 3F · Sala 2 | Consulta, console e inspeção da tela | Ajustar projeção e interpretar resultado visual |
| 3G · Saguão | Espera, mural e acesso administrativo | Testemunho temporal e contradição entre fontes |
| 3H · Administração | Recepção, sala e protocolo | Reconstruir cronologia com significado, além de ordenar números |
| 3I · Arquivo Fechado | Catálogo, estantes e mecanismo | Combinar posição/símbolo entre épocas para recuperar B |
| 3J · A Última Sessão | Entrada principal da sala e projeção final | Recombinar aprendizados e recompensar a investigação |

Cada revisão começa com a cena atual, utiliza prefabs e produz primeiro um percurso funcional. Uma área secundária precisa conter pista, interação, recompensa ou finalidade atmosférica especificada. Não aumentar metros/salas sem finalidade. Passagens devem acomodar cápsula, objetos físicos e câmera; testar as duas épocas, portas e retorno. O acabamento visual completo fica na etapa 4.

**Dependência narrativa:** a justificativa da nova relação emocional das épocas precisa ser decidida antes de alterar fatos e objetos narrativos dos mapas. Antecipar o documento de intenção da etapa 6 é permitido; não antecipa toda a produção de efeitos/cutscenes.

**Situação de 3A · Cabine.** A v1.55 distingue a chegada, a sala de projeção e a área técnica com cobertura, vigas, tapete e seis placas reutilizáveis. O ajuste visual da verga mantém sua colisão original. A circulação foi comparada em quatro estados. O [roteiro do mapa da Cabine](VALIDACAO_3A_CABINE.md) registra a conferência em Play Mode.

**Situação de 3B · Bilheteria.** A v1.56 organiza a fila, os dois guichês e o arquivo da fila B. As placas de época orientam as pistas, e as gavetas são identificadas por posição. A inspeção em planta confirmou a circulação e os acessos de interação. Consulte o [roteiro do mapa da Bilheteria](VALIDACAO_3B_BILHETERIA.md) para o Play Mode pendente.

**Situação de 3C · Manutenção.** A v1.57 demarca bancada e consulta, identifica os comandos e liga o quadro ao registro por um conduíte. A indicação Linha ativa acompanha a energização. A circulação e os sete pontos de interação foram conferidos em planta. Confira o [roteiro do mapa da Manutenção](VALIDACAO_3C_MANUTENCAO.md) para o Play Mode pendente.

**Situação de 3D · Depósito.** A v1.58 demarca a triagem e as duas fileiras de manobra. As placas elevadas reforçam quadrado e círculo e sinalizam a passagem que leva à etiqueta no Presente. A verificação estática comparou a navegação nas duas épocas para os quatro estados das vagas. Confira o [roteiro do mapa do Depósito](VALIDACAO_3D_DEPOSITO.md) para o Play Mode pendente.

**Situação de 3E · Corredor de Serviço.** A v1.59 demarca o posto e a curva. As placas distinguem a porta principal interditada, a saída lateral e o registro. A inspeção conferiu a circulação e as linhas de mira das três marcas com a grade fechada. Confira o [roteiro do mapa do Corredor de Serviço](VALIDACAO_3E_CORREDOR.md) para o Play Mode pendente.

**Situação de 3F · Sala 2.** A v1.60 identifica a ficha e os comandos, demarca o ponto de observação e orienta o caminho à direita após a revelação. A inspeção em planta verificou a circulação, as cinco interações e o enquadramento na área demarcada. Confira o [roteiro do mapa da Sala 2](VALIDACAO_3F_SALA2.md) para o Play Mode pendente.

**Situação de 3G · Saguão.** A v1.61 compõe a recepção com um balcão reutilizável, demarca a espera e sinaliza o mural e a mesa. A porta administrativa identifica o setor que Lia visita depois de comparar as fontes. A inspeção em planta confirmou os acessos em ambas as épocas. Confira o [roteiro do mapa do Saguão](VALIDACAO_3G_SAGUAO.md) para o Play Mode pendente.

**Situação de 3H · Administração.** A v1.62 organiza recepção, consulta, cronologia e armário. A folha do protocolo fica apoiada dentro da gaveta e a faixa de aproximação aparece com a revelação. A análise conferiu circulação nas duas épocas, as cinco estações e a visada após a abertura. Confira o [roteiro do mapa da Administração](VALIDACAO_3H_ADMINISTRACAO.md) para o Play Mode pendente.

**Situação de 3I · Arquivo Fechado.** A v1.63 distingue catálogo, estantes e mecanismo. As placas de posição se alinham entre épocas. A faixa do rolo B e sua placa são ativadas com o conteúdo do compartimento. A análise conferiu o percurso e as linhas de mira até o rolo. Confira o [roteiro do mapa do Arquivo Fechado](VALIDACAO_3I_ARQUIVO.md) para o Play Mode pendente.

**Situação de 3J · A Última Sessão.** A v1.64 marca a entrada para a sala principal. As poltronas das pontas dão mais espaço para contornar a mesa no Presente. As faixas conduzem às ações de cada época e o letreiro faz parte do enquadramento final. A inspeção verificou a circulação, a mira e a visão dos quatro cantos do fotograma. Confira o [roteiro do mapa de A Última Sessão](VALIDACAO_3J_ULTIMA_SESSAO.md).

**Situação da etapa 3.** As dez cenas tiveram seus mapas revisados. Os roteiros de 3A a 3J registram os testes em jogo pendentes.

## Etapa 4 — Reformulação visual

| Entrega | Escopo | Aceitação |
|---|---|---|
| 4A · Prova visual em uma fase | Paletas, materiais Toon com faixas, hard shadows e resposta à luz. Provar primeiro em Cabine, incluindo objetos representativos da lanterna. | Forward+ e Forward, efeitos on/off, Presente azul acolhedor e Passado P&B legível. Nenhum puzzle perde informação. Medir custo no hardware-alvo. Aprovação visual antes de replicar. |
| 4B · Kit Low-Poly Stylized | Arquitetura, móveis, máquinas e decoração com silhuetas próprias, pivôs/escala corretos, materiais compartilhados e prefabs/variants quando úteis. | Selecionáveis/editáveis, colisores simples coerentes e identidade uniforme. Fontes e licenças registradas. Sem substituição de toda a cena por gerador em runtime. |
| 4C · Propagação por fase | Aplicar kit/paleta/iluminação a uma fase de cada vez, priorizando orientação do jogador. | Percurso e renderização aprovados novamente nessa fase; evitar luzes/contornos que escondam pistas. |

**Situação de 4A · Cabine.** A v1.65 aplica o Toon à geometria da Cabine e registra o preto e branco nos dois renderers. A compilação HLSL e a inspeção confirmaram os vínculos em Forward e Forward+. A captura, o percurso e a medição em jogo seguem pendentes no [roteiro da prova visual](VALIDACAO_4A_CABINE.md).

**Situação de 4B · Kit Low-Poly Stylized.** A v1.66 entrega quatro prefabs com malhas próprias, materiais compartilhados e uma cena para inspeção. Escala, pivôs, colisores e fontes estão registrados no [roteiro do kit](VALIDACAO_4B_KIT.md).

**Situação de 4C · Cabine.** A v1.67 integra as quatro peças na Cabine e preserva a geometria de colisão. A verificação visual dos acessos, do percurso e da leitura das pistas segue no [roteiro da Cabine](VALIDACAO_4C_CABINE.md).

**Situação de 4C · Bilheteria.** A v1.68 integra o kit, os materiais Toon e o contraste temporal. A rechecagem confirmou o encaixe do pórtico e a simulação manteve o acesso às pistas e ao arquivo. A inspeção em jogo segue no [roteiro da Bilheteria](VALIDACAO_4C_BILHETERIA.md).

**Situação de 4C · Manutenção.** A v1.69 integra o pórtico da passagem de serviço, a rebobinadeira da bancada antiga, o cartaz de equipamentos e o contraste temporal. A simulação manteve as rotas e o acesso às interações. A inspeção em jogo segue no [roteiro da Manutenção](VALIDACAO_4C_MANUTENCAO.md).

**Situação de 4C · Depósito.** A v1.70 integra o pórtico da Passagem, a rebobinadeira na estante antiga, o cartaz da entrada e o contraste temporal. A geometria e a simulação preservaram o vão, os símbolos e a condição de travessia com as duas caixas encaixadas. A inspeção em jogo segue no [roteiro do Depósito](VALIDACAO_4C_DEPOSITO.md).

**Situação de 4C · Corredor de Serviço.** A v1.71 integra o pórtico da saída lateral, a rebobinadeira da bancada do vigia, o cartaz e o contraste temporal. O modelo de navegação manteve o acesso às marcas e o vão da grade. A inspeção em jogo segue no [roteiro do Corredor](VALIDACAO_4C_CORREDOR.md).

**Situação de 4C · Sala 2.** A v1.72 integra as poltronas, o pórtico, a rebobinadeira, o cartaz e o contraste temporal. A simulação confirmou o acesso ao console e ao registro e o enquadramento do fotograma. A inspeção em jogo segue no [roteiro da Sala 2](VALIDACAO_4C_SALA2.md).

**Situação de 4C · Saguão.** A v1.73 integra o pórtico, o cartaz, a rebobinadeira e duas poltronas na espera direita. A simulação confirmou os acessos ao mural, à testemunha e à mesa de comparação. A inspeção em jogo segue no [roteiro do Saguão](VALIDACAO_4C_SAGUAO.md).

**Situação de 4C · Administração.** A v1.74 integra o pórtico da cronologia, a rebobinadeira do escritório, o cartaz e a poltrona. A simulação confirmou a circulação e o acesso ao protocolo. [Roteiro da Administração](VALIDACAO_4C_ADMINISTRACAO.md)

**Situação de 4C · Arquivo Fechado.** A v1.75 integra o kit na entrada e no catálogo. A simulação passou nas duas épocas, com a tampa fechada e nos dois pontos de abertura. [Roteiro do Arquivo Fechado](VALIDACAO_4C_ARQUIVO.md)

**Situação de 4C · A Última Sessão.** A v1.76 conclui a integração do kit e do contraste temporal nas dez fases. A simulação manteve a circulação e o enquadramento da projeção na sala final. [Roteiro de A Última Sessão](VALIDACAO_4C_ULTIMA_SESSAO.md)

**Verificação para apresentação.** Na v1.76.1, o jogador confirmou o movimento do carrinho e a abertura da grade. O Editor registrou a sequência de fases até A Última Sessão e o retorno ao menu. O jogador confirmou o epílogo, **Memórias 10/10** após reabrir a Unity e o reinício da Cabine após derrota com **03:00** e **0/2**. No ensaio final, use a Cabine para conferir a entrada pelo menu e a retomada de uma campanha incompleta. Os vínculos da cena e o teste isolado dessa rota passaram. A inspeção também conferiu os canais de áudio e a posição da interface da Cabine em 720p e 1080p. A execução em jogo, a pausa, a escuta e a leitura na tela seguem pendentes. [Roteiro da campanha](VALIDACAO_CAMPANHA_V1_76.md)

P&B e leitura de luz são identidade essencial, não uma opção pesada que desaparece ao desligar pós-processamento. Contornos, bloom e névoa devem complementar as faixas; contornos são condicionais à estética e desempenho. Névoa volumétrica real não é requisito de implementação imediato: avaliar alternativas estilizadas leves.

## Revisão visual e de interface — retorno do jogador

Registrado em **23/11/2026** a partir do retorno do jogador. Ele apontou modelagem pouco trabalhada, ausência de animação perceptível da personagem, movimentos existentes pouco naturais, textos que às vezes aparecem borrados na abertura, menu simples e desorganizado, pouca variedade de cores no Presente, sinalização fora de lugar e salas visualmente repetidas. As entregas abaixo complementam as etapas existentes e aguardam implementação. A causa do texto borrado ainda precisa ser reproduzida.

| Ordem proposta | Entrega | O que mudar | Como conferir |
|---|---|---|---|
| 1 | **Nitidez dos textos** · 8C | Investigar se o borrado vem do escalonamento do Canvas, da fonte, da escala de renderização ou da diferença entre Editor e executável. Começar pelo Menu Principal e pelo HUD da Cabine. Conferir tamanho mínimo, contraste e alinhamento. Experimentar TextMeshPro com fonte SDF se o problema vier da renderização do texto. | Comparar a abertura e a volta ao menu em 720p, 1080p e 4K, nas qualidades Padrão e Econômica. Conferir letras pequenas, acentos, botões e objetivos sem ampliação, recorte ou sobreposição. |
| 2 | **Menu com identidade de jogo** · 8B | Compor um fundo do Cine Aurora com enquadramento, luz de projetor e movimento discreto. Dar hierarquia ao título e a Novo Jogo e Continuar. Levar a lista de fases para uma tela própria. Revisar a organização de Configurações, Créditos e Memórias, os estados de foco/pressão/bloqueio, o contraste e a navegação. | Testar entradas por mouse e teclado, retorno de submenus e confirmação de Novo Jogo. Mostrar o destino do save em Continuar e o estado de cada fase no seletor. |
| 3 | **Cabine como primeiro cenário de referência** · 3A/4 | Retrabalhar silhuetas e proporções de projetor, carrinho, poltronas e bancada. Dar espessura, molduras e juntas aos elementos arquitetônicos. Compor piso, teto, paredes e luzes em conjunto. Usar azul em pontos selecionados do Presente e variar os materiais com madeira, estofado, latão e luz quente. Manter o Passado em preto e branco com planos e sombras legíveis. | Comparar as duas épocas do mesmo ponto de vista. Mostrar a diferença entre superfícies, ler os símbolos e concluir a rota do carrinho e da placa. |
| 4 | **Salas, decoração e placas** · 3/4 | Dar a cada ambiente planta, silhueta, materiais e objeto marcante ligados à sua função. Colocar objetos onde seriam usados, guardados ou vistos. Reposicionar a sinalização na altura de leitura, perto de entradas e bifurcações, voltada ao caminho de chegada. Usar uma família visual para placas públicas e avisos técnicos. | Reconhecer em que sala se está pela arquitetura e pelo mobiliário. Chegar à saída ou ao próximo ponto de interesse sem depender de uma parede de texto. Conferir placas e pistas em ambas as épocas e a partir da rota real. |
| 5 | **Modelo e animações de Lia** · 5A a 5C | Definir silhueta, proporções, roupa e paleta em uma ficha visual. Fazer corpo completo low-poly, mãos com formas claras e rig. Integrar o modelo ao prefab do jogador. Criar clips de repouso, caminhada, corrida, agachamento, salto, aterrissagem, interação e coleta, com atenção ao enquadramento em primeira pessoa. | Conferir modelo, rig e poses no Editor. Em jogo, validar transições, pés alinhados ao deslocamento, mãos sem atravessar objetos e câmera livre de recortes no corpo. |
| 6 | **Animações existentes** · 5D | Revisar a porta, a grade, as gavetas, os rolos do projetor e o gesto de Marta em entregas pequenas. Usar curvas de aceleração e desaceleração, pivôs corretos e tempos coerentes com o peso de cada peça. Ajustar sincronização de colisores e pontos de interação. | Inspecionar os keyframes e curvas no Unity. Repetir o puzzle e verificar se a passagem ou coleta fica disponível no momento em que a animação libera o espaço. |
| 7 | **Efeitos sonoros fornecidos pelo usuário** · 7B/7C | O usuário vai selecionar e substituir os efeitos com arquivos baixados. Na integração, registrar origem e licença de cada arquivo incorporado, ajustar ganho, duração e atenuação, e conferir eventos de reprodução e volumes. | Ouvir cada substituição em jogo, conferir repetição, volume e sincronização com a ação. |

### Propostas de identidade por fase

| Fase | Referência de forma, decoração e orientação |
|---|---|
| Cabine | Projetor como ponto focal, rebobinadeira e latas de filme junto à bancada, identificação do acesso técnico no batente. |
| Bilheteria | Guichês envidraçados, fila com divisores e horário de sessões voltado para a entrada. |
| Manutenção | Bancada com ferramentas, tubulação e quadro elétrico identificados por função. |
| Depósito | Corredores entre estantes, caixas agrupadas por uso e numeração própria nas áreas de carga. |
| Corredor de Serviço | Trecho estreito, portas técnicas e luz de serviço marcando a curva e a saída. |
| Sala 2 | Tela mais íntima, fileiras compactas, console e focos de luz que conduzem à posição de observação. |
| Saguão | Espaço vertical mais aberto, balcão, espera e mural com cartazes que o público veria ao entrar. |
| Administração | Sala de trabalho com mesa, quadro de cronologia e armário de protocolos. |
| Arquivo Fechado | Estantes altas, etiquetas de catálogo e vitrines ou suportes para rolos, com caminho legível até o mecanismo. |
| A Última Sessão | Sala principal mais ampla, palco, cortina e poltronas conduzindo o olhar à grande tela e ao letreiro. |

As propostas de ambientação e paleta devem ser testadas primeiro na [Cabine](../Documentacao/GDD.md#direção-de-arte-e-som). Aplicar o que funcionar a uma fase por vez e repetir a rota do puzzle, incluindo portas, colisões e alcance das interações.

## Etapa 5 — Personagens e animações

1. **5A · v1.113:** corpo completo com rig Humanoid, antebraços de primeira pessoa e empunhadura integrados ao prefab. Confira a fonte, o clipe de deformação e a mira no [roteiro de Lia](VALIDACAO_9_LIA.md).
2. **5B · v1.114:** locomover e agachar em dois Blend Trees, com estados de salto e aterrissagem. O corpo e as mãos recebem velocidade medida e contato da cápsula. [Roteiro de locomoção](VALIDACAO_9_LOCOMOCAO_LIA.md).
3. **5C · v1.115:** alcance, pressão de botão, coleta, empurrão e uso da lanterna com clipes nativos. Passaram a pausa, o cancelamento por transição, a guarda e o reequipamento. [Roteiro de gestos](VALIDACAO_9_GESTOS_LIA.md).
4. **5D · v1.116:** Marta recebeu modelo com rig, ciclo de repouso e gesto do ingresso no depoimento do Saguão. [Roteiro de Marta](VALIDACAO_9_MARTA.md).
5. **5D · v1.117:** a porta técnica e a grade da Cabine usam curvas de subida contínua, colisores nas folhas e efeitos no início do movimento. [Porta e grade](VALIDACAO_9_PORTA_GRADE_CABINE.md).
6. **5D · v1.118:** a Bilheteria usa um clipe próprio para as três gavetas, colisores na folha e leitura após o fim do curso. [Gavetas da Bilheteria](VALIDACAO_9_GAVETAS_BILHETERIA.md).
7. **5D · v1.119:** a gaveta da Administração tem clipe próprio, quatro colisores e protocolo apoiado no fundo. A faixa aparece ao liberar a leitura. [Gaveta da Administração](VALIDACAO_9_GAVETA_ADMINISTRACAO.md).
8. **5D · v1.120:** os dois rolos do projetor temporal usam sete chaves por eixo, com marcas de referência e som na carcaça. As trocas aceitas durante o giro ficam pendentes no Animator. [Rolos do projetor](VALIDACAO_9_ROLOS_PROJETOR.md).
9. **5D · v1.121:** o obturador da Sala 2 sobe em duas guias. A tela acende depois de liberar a lente. Apenas a combinação correta libera o registro. [Obturador da Sala 2](VALIDACAO_9_OBTURADOR_SALA2.md).
10. **5D · v1.122:** a tampa do rolo B entra entre as guias, com o efeito espacial durante a subida. O rolo e a faixa são ativados no quadro 53, depois da parada. [Tampa do rolo B](VALIDACAO_9_TAMPA_ROLO_B.md).
11. **5D · v1.123:** a tampa da Manutenção sobe 1,43 m entre guias com colisores na chapa e no friso. O registro das 22h17 é liberado no quadro 59, depois da parada. [Tampa da Manutenção](VALIDACAO_9_TAMPA_MANUTENCAO.md).
12. **5D e preparação da apresentação · v1.124:** o fragmento da Cabine é liberado depois da parada da tampa. A projeção final acende depois da abertura do obturador, e o tempo de leitura começa com o primeiro fotograma visível. Os dois trechos integram a mesma build Windows. [Lote com evidências](VALIDACAO_LOTE_V1_124.md).

Aceitação: visual e animação correspondem à ação; locomover/empurrar continua funcionando; todos os recursos são inspecionáveis, sem lógica dependente de nomes frágeis de ossos não documentados.

## Etapa 6 — Atmosfera e narrativa

Na v1.139, as dez fases receberam vestígios nas duas épocas e ajustes de continuidade entre as fontes. O percurso vai do ingresso ao registro restaurado na exibição final. [Mapa dos vestígios](VALIDACAO_NARRATIVA_V1_139.md#vestígios-nas-duas-épocas)

1. **6A — documento e mapa de revelações:** preservar fatos aprovados da investigação e propor como o Presente aparentemente feliz se relaciona com o Passado opressivo. Identificar o que cada fase conta por espaço, texto, som e ação. Aprovar antes de mudar o enredo.
2. **6B — um trecho piloto:** suspense ambiental, pista oculta e consequência temporal com contexto; nada de sustos aleatórios. Atualizar textos da fase e a história no GDD.
3. **6C — integração por capítulo/fase:** distribuir revelações e respiros, evitando repetição dos cartões e incompatibilidade entre memórias e cena.

Aceitação: jogador consegue explicar objetivo, motivo, descoberta e próximo passo; roteiro não revela o final cedo; desconforto não compromete legibilidade. A proposta 6A pode preceder a produção dos mapas por dependência narrativa, com registro da alteração de ordem.

## Etapa 7 — Áudio e efeitos

1. **7A:** concluída na v1.130. O grupo Ambiente é controlado no menu e na pausa. Perfis antigos herdam Efeitos e salvam a preferência independente ao aplicar. [Áudio e validação](VALIDACAO_AUDIO_V1_130.md)
2. **7B:** a v1.130 corrige as emendas e estabiliza a transição temporal. A v1.131 integra ambiências originais por fase e época. Restam a escuta em jogo, o balanço com a trilha e o registro de origem e licença para substituições. [Atmosfera e validação](VALIDACAO_ATMOSFERA_V1_131.md)
3. **7C:** a v1.132 integra passos e aterrissagens por superfície. Revisar por escuta a atenuação e sincronização dos mecanismos, coletas, puzzles, descobertas e conclusão. [Passos e validação](VALIDACAO_PASSOS_V1_132.md)
4. **7D.** A v1.138 reúne relé da troca de época, poeira e fumaça configuráveis. O preset Econômica usa metade do limite de partículas, e o controle de pós-processamento permite desligá-las. [Validação e capturas](VALIDACAO_ATMOSFERA_V1_138.md)

Aceitação: controles independentes funcionam após reabrir, sons não saturam nem se sobrepõem de forma indevida, feedback se repete quando deve e dispara uma vez por evento único. Validar áudio por escuta, não apenas por referência no Inspector.

## Etapa 8 — Cutscenes, menus e transições

A v1.139 entrega Timelines editáveis para a abertura, as passagens e a câmera da exibição final. Abertura e exibição aceitam pular e mantêm o fluxo de pausa. [Sequências e validação](VALIDACAO_NARRATIVA_V1_139.md)

A v1.129 acrescenta a abertura após Novo Jogo e finaliza a confirmação e a navegação do menu. [Abertura e roteiro](VALIDACAO_LOTE_V1_129.md)

A v1.128 revisa Configurações, Memórias, Créditos, o inventário e os avisos de época. [Telas e transições](VALIDACAO_TELAS_V1_128.md)

A v1.127 revisa os textos dos HUDs, documentos, resultados e legendas finais nas nove fases depois da Cabine. [Interface da campanha](VALIDACAO_CAMPANHA_UI_V1_127.md)

A v1.126 integra os cartões de leitura e resultado da Cabine e revisa a pausa em todas as fases. [Capturas e verificações](VALIDACAO_PAINEIS_V1_126.md)

A v1.125 entrega a seleção de fases em tela própria e a primeira revisão de nitidez no menu e na Cabine. O Canvas do menu usa referência de 1920 × 1080. O desbloqueio, o destino de Continuar e a confirmação de Novo Jogo seguem o progresso da campanha. [Capturas e verificações](VALIDACAO_INTERFACE_V1_125.md)

1. **8A:** introdução após Novo Jogo, com câmera/iluminação e trilha planejadas; avaliar Timeline/Cinemachine compatíveis com a versão fixada antes de adicionar pacotes. Pular em qualquer momento precisa produzir o mesmo estado inicial que assistir até o fim. Testar pausa, retorno ao menu e repetir Novo Jogo.
2. **8B:** composição cinematográfica do menu, hierarquia de Novo Jogo/Continuar/Seleção de Fases/Configurações/Créditos/Sair; nenhuma opção sem ação real. Definir idioma dos rótulos de forma consistente. Conquistas aparece apenas com sistema pronto na etapa 9.
3. **8C:** pausa, HUD, interação, resultados e configurações responsivas; feedback de aplicar/salvar/carregar. Resoluções 720p/1080p/4K, padrão Full HD; preservar suporte atual.
4. **8D:** transições de fase/época e final, curtas e puláveis quando narrativas. Restaurar câmera, controle, áudio e estado mesmo em interrupções.

Aceitação: fluxo completo Menu → introdução/skip → gameplay → resultado → próxima fase; opção Continuar respeita save; nenhum estado preso em fade, carregamento ou pausa.

## Etapa 9 — Segredos e conquistas

1. **9A:** a primeira conquista usa um ID estável, ícone e condição definidos em um asset. As conquistas pertencem ao perfil e Novo Jogo reinicia o progresso da campanha.
2. **9B:** a ficha de cortesia e **Além do balcão** estão integradas no Saguão, com pista no recibo, aviso animado e áudio. [Segredo e validação](VALIDACAO_SEGREDO_V1_133.md)
3. **9C:** a v1.134 acrescenta primeira memória, cinco memórias, epílogo e acervo completo. Os avisos simultâneos entram em sequência. [Conquistas da campanha](VALIDACAO_CONQUISTAS_V1_134.md)
4. **9D:** a v1.141 amplia o catálogo para 14 conquistas e reúne 12 descobertas na Coleção. Segredos de época, luz, compartimento e exploração usam o estado observado em jogo. [Coleção e validação](VALIDACAO_SEGREDOS_V1_141.md)

Aceitação: condição observável, IDs únicos, contagem correta, persistência após fechar/reabrir e política de migração documentada. Não criar conquista para evento que o jogo não consegue detectar ou para área ainda inexistente.

## Etapa 10 — Polimento, otimização e testes finais

A v1.137 concluiu a medição das dez cenas em dois presets e a validação técnica das frentes priorizadas. Restam os ensaios com jogadores e o equipamento de apresentação. [Resultados e pendências](FECHAMENTO_V1_137.md)

1. **10A:** campanha completa em save limpo e existente; entradas fora de ordem, pausa, reinício, Novo Jogo, skip e configurações. Registrar regressões com evidência.
2. **10B:** medir Profiler/Frame Debugger e build no hardware-alvo; otimizar apenas custos encontrados. Comparar memória após repetir cenas e reduzir luzes/passes/GC com preservação da gameplay.
3. **10C:** conferir vinte itens da rubrica, origem dos recursos e explicações por integrante; atualizar documentos, créditos e instruções.
4. **10D:** a entrega de 02/12 reúne fonte, modelos Blender e pacotes Windows locais para a V2. [Registro da entrega](ENTREGA_V2.md) · A publicação remota permanece em aberto. Não usar a falta de build para inventar reprovação acadêmica: o guia permite apresentação pelo Editor.

## Dependências e decisões ainda abertas

- Nome comercial definitivo e eventual migração de identificadores/saves.
- Justificativa narrativa do contraste novo, preservando ou revisando explicitamente fatos existentes.
- Política de checkpoint intermediário. As conquistas atuais pertencem ao perfil.
- Hardware-alvo e orçamento de desempenho, definidos por medição antes de prometer FPS.
- Enquadramento do corpo completo na câmera atual; não há autorização para trocar o tipo de câmera nesta auditoria.
- A campanha mantém suas dez cenas e os desbloqueios entre fases.

Essas decisões não impedem concluir a auditoria nem começar **2A**, após autorização. A entrega acadêmica e a visão completa de produto têm escopos distintos; preservar uma versão demonstrável enquanto o refinamento evolui.
