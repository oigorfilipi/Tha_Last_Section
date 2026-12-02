# Documento completo do projeto

## Objetivo e escopo

The Last Section é o jogo 3D da equipe para a V2 de Projeto de Jogos Digitais II da UNITRI. O escopo inicial de uma fase curta evoluiu para dez fases com exploração, pistas temporais, puzzles, memórias e desbloqueios. Na v1.145, os NPCs ficam parados até a conversa, o arquivo da Bilheteria guarda a pasta dentro da gaveta até a abertura e os cenários recebem novos encaixes de cartazes, móveis e equipamentos. A entrega acadêmica inclui o projeto Unity inspecionável, GDD, guia técnico, créditos e apresentação presencial. [Game Design Document](GDD.md) · [Guia técnico](Tecnica.md)

## Início da reestruturação

A base publicada v1.80 foi guardada em uma cópia independente com histórico Git, configurações, cenas e as três edições locais. A branch de trabalho foi criada a partir do mesmo commit. A primeira inspeção atualizou o inventário e mapeou dependências de controle, puzzles, animações, salvamento e interface. O inventário da v1.82 identificou os clips, onde são usados e a liberação antecipada do registro na Bilheteria em teste isolado. A próxima etapa é provar a integração entre Blender e Unity. [Animações](../Docs/ANIMACOES.md) · [Recuperação](../Docs/BACKUP_E_RECUPERACAO.md) · [Sequência de entregas](../Docs/ROADMAP.md#reestruturação-geral--sequência-de-entregas)

Na etapa de gameplay da reestruturação, foram corrigidas a liberação do registro da Bilheteria, a reposição e a mira do carrinho e a verificação de espaço ao levantar. A confirmação em jogo da última revisão segue no [roteiro de validação](../Docs/VALIDACAO_2A.md#agachamento-e-colisões-na-v187).

A etapa de inventário reaproveitou a lanterna do Corredor e introduziu uma barra presente nas dez fases. A recuperação da ferramenta a partir de registros antigos e o funcionamento da grade e da progressão foram conferidos em ensaio isolado. [Validação da v1.88](../Docs/VALIDACAO_INVENTARIO.md)

A etapa de arquitetura começou com a medição da circulação da primeira fase. A simulação e o comando do Unity Editor passaram nas duas épocas e confirmaram um deslocamento de 1,90 m do carrinho até a placa. Em Play Mode, o jogador confirmou a passagem pela grade após o empurrão. Essa referência orienta o primeiro blockout da Cabine. [Circulação da Cabine](../Docs/VALIDACAO_7_CABINE.md)

A v1.91 integra o hall, a sala de 24 poltronas e o setor técnico ampliado na fase jogável. A abertura da grade conduz ao painel, ao compartimento de Helena e à saída. [Cabine ampliada na campanha](../Docs/VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha)

A v1.92 amplia o Saguão, integra nove prefabs modelados no Blender e documenta uma área de 33 m² para a futura Bomboniere. A comparação entre relatório e depoimento foi concluída em Play Mode com transição à Administração. [Saguão e Bomboniere](../Docs/VALIDACAO_7_SAGUAO.md)

A v1.93 integra atendimento e estoque nos 33 m² previstos. Cinco equipamentos acionam clips editáveis na Unity. O ensaio confirmou o recibo opcional e o avanço à Administração. [Bomboniere jogável](../Docs/VALIDACAO_7_BOMBONIERE.md)

A v1.94 amplia a Bilheteria e integra cinco módulos Blender. O ensaio percorreu a fila e o acesso de serviço, leu as pistas nas duas épocas, conferiu a abertura da gaveta e avançou à Manutenção. [Bilheteria ampliada](../Docs/VALIDACAO_7_BILHETERIA.md)

A v1.95 amplia a Manutenção e integra cinco módulos Blender. Em Play Mode, o circuito liberou o registro no quadro 35 e a leitura abriu o Depósito. [Manutenção ampliada](../Docs/VALIDACAO_7_MANUTENCAO.md)

A v1.96 amplia o Depósito e integra cinco modelos Blender. O ensaio executou as duas ordens de encaixe com a física do Unity, confirmou a reposição e abriu o Corredor de Serviço. [Depósito ampliado](../Docs/VALIDACAO_7_DEPOSITO.md)

A v1.97 amplia o Corredor de Serviço, integra cinco modelos Blender e anima a luz de emergência. O teste nativo comparou o feixe nos dois perfis e concluiu a passagem à Sala 2. [Corredor ampliado](../Docs/VALIDACAO_7_CORREDOR.md)

A v1.98 amplia a Sala 2, integra cinco modelos Blender numa cena editável e anima os rolos do projetor. Em Play Mode, as nove combinações deram os resultados esperados e o registro levou ao Saguão. [Sala 2 ampliada](../Docs/VALIDACAO_7_SALA2.md)

A v1.136 pede confirmação para voltar ao menu pela pausa e explica o que fica salvo. [Confirmação de saída](../Docs/VALIDACAO_PAUSA_V1_136.md)

A v1.135 percorre a Cabine no executável Windows e reúne o roteiro da apresentação, com um perfil isolado para acessar os capítulos finais. [Ensaio Windows](../Docs/VALIDACAO_APRESENTACAO_V1_135.md)

A v1.141 distribui doze descobertas opcionais e amplia o catálogo para quatorze conquistas. As cinco novas relíquias têm fontes Blender. A Coleção é acessível no menu e conserva o progresso do perfil. [Segredos e validação](../Docs/VALIDACAO_SEGREDOS_V1_141.md)

A v1.134 amplia Conquistas com a primeira memória, cinco memórias, o epílogo e o acervo completo. [Conquistas e validação](../Docs/VALIDACAO_CONQUISTAS_V1_134.md)

A v1.133 acrescenta a primeira relíquia, o aviso de conquista e o painel de Conquistas. A pista fica no recibo da Bomboniere. [Segredo e validação](../Docs/VALIDACAO_SEGREDO_V1_133.md)

A v1.132 diferencia os passos e as aterrissagens de Lia conforme o piso de apoio e os revestimentos do cinema. [Passos e validação](../Docs/VALIDACAO_PASSOS_V1_132.md)

A v1.131 diferencia o ar e a reverberação sonora das fases e faz a luz da Sala 2 e da Última Sessão acompanhar a entrada do fotograma. [Atmosfera e validação](../Docs/VALIDACAO_ATMOSFERA_V1_131.md)

A v1.130 integra o volume de Ambiência às Configurações e revisa a transição sonora entre épocas. [Medições e testes](../Docs/VALIDACAO_AUDIO_V1_130.md)

A v1.129 reúne o plano de entrada da Cabine, uma confirmação que informa o efeito no perfil e uma build para a apresentação. [Roteiro curto e validação](../Docs/VALIDACAO_LOTE_V1_129.md)

A v1.128 reorganiza Configurações, Memórias e Créditos e estende a fonte SDF ao inventário e aos avisos de época. [Capturas e validação](../Docs/VALIDACAO_TELAS_V1_128.md)

A v1.127 estende a tipografia da Cabine às outras nove fases, incluindo os cartões de investigação e as legendas do desfecho. [Verificações e capturas](../Docs/VALIDACAO_CAMPANHA_UI_V1_127.md)

A v1.126 revisa os cartões de leitura e resultado da Cabine e o menu de pausa dos dez capítulos. [Validação da v1.126](../Docs/VALIDACAO_PAINEIS_V1_126.md)

A v1.125 organiza o menu por ação, com **Continuar** e **Novo Jogo** na tela inicial e uma tela dedicada às fases. O menu e o HUD da Cabine usam fonte SDF nos textos principais. [Capturas e validação](../Docs/VALIDACAO_INTERFACE_V1_125.md)

A v1.124 revisa a tampa de Helena na Cabine e a abertura da projeção em A Última Sessão. A entrega reúne as duas melhorias e uma build Windows local para a apresentação. [Validação e roteiro](../Docs/VALIDACAO_LOTE_V1_124.md)

A v1.123 revisa a tampa da Manutenção. A chapa sobe com o friso por duas guias, e o registro entra no nicho à direita do quadro. O teste confirma a leitura depois da parada e a passagem ao Depósito. [Tampa da Manutenção](../Docs/VALIDACAO_9_TAMPA_MANUTENCAO.md)

A v1.122 revisa o compartimento do rolo B. A tampa sobe em duas guias com colisores na chapa e no puxador. Depois da parada, a faixa leva Lia ao rolo apoiado no compartimento. [Tampa do rolo B](../Docs/VALIDACAO_9_TAMPA_ROLO_B.md)

A v1.121 guia o movimento do obturador da Sala 2 em dois trilhos e sincroniza a imagem com a abertura da objetiva. O registro das 22h17 é liberado depois do fim do movimento na combinação correta. [Obturador](../Docs/VALIDACAO_9_OBTURADOR_SALA2.md)

A v1.115 integra os gestos de interação, coleta, empurrão e lanterna à personagem jogável. A ação do mecanismo e o inventário mantêm a resposta imediata. [Gestos e ferramentas](../Docs/VALIDACAO_9_GESTOS_LIA.md)

A v1.119 revisa a gaveta da Administração. A pilha acompanha a bandeja, e os 46 cm de curso terminam com a liberação do protocolo e da faixa de leitura. [Gaveta da Administração](../Docs/VALIDACAO_9_GAVETA_ADMINISTRACAO.md)

A v1.116 remodela Marta. A fonte Blender, o FBX e dois clipes editáveis acompanham a conversa no Passado do Saguão. O ingresso fica visível acima do depoimento. [Modelo, gesto e validação](../Docs/VALIDACAO_9_MARTA.md)

A v1.114 integra a locomoção da personagem jogável. A cápsula informa a velocidade, o contato com o piso e a postura. O corpo e as mãos combinam clipes próprios para os sete movimentos. [Clipes e validação](../Docs/VALIDACAO_9_LOCOMOCAO_LIA.md)

A v1.113 inicia a produção artística da personagem jogável. Lia tem uma fonte Blender, corpo completo com 51 ossos e mãos próprias para primeira pessoa. A mesma instância de Jogador dá acesso a esses recursos nas dez fases. [Modelo e rig de Lia](../Docs/VALIDACAO_9_LIA.md)

A v1.112 reúne a análise da curva e a validação da progressão completa na versão jogável 1.111.0. Duas passagens em Play Mode concluíram as dez fases, com e sem ajuda. A persistência das memórias passou após reabrir o perfil de teste. [Progressão da campanha](../Docs/VALIDACAO_8_PROGRESSAO_CAMPANHA.md)

A v1.111 faz o formato da mesa do Presente orientar a seleção da máscara no Passado. As dez fases receberam pistas revisadas e ajuda opcional. [Pistas e dicas de A Última Sessão](../Docs/VALIDACAO_8_DICAS_ULTIMA_SESSAO.md)

A v1.110 separa as relações descritas na ficha de Helena da sequência das posições conferidas pelo leitor. [Pistas e dicas do Arquivo Fechado](../Docs/VALIDACAO_8_DICAS_ARQUIVO.md)

A v1.109 pede uma cronologia e uma conclusão sobre a retirada e a rede antes da abertura da gaveta. [Pistas e dicas da Administração](../Docs/VALIDACAO_8_DICAS_ADMINISTRACAO.md)

A v1.108 usa a programação do totem para identificar a imagem descrita por Marta na comparação do Saguão. [Pistas e dicas do Saguão](../Docs/VALIDACAO_8_DICAS_SAGUAO.md)

A v1.107 distribui as pistas da Sala 2 entre a ficha de Helena e as tabelas de lente e fotograma. [Pistas e dicas da Sala 2](../Docs/VALIDACAO_8_DICAS_SALA2.md)

A v1.106 usa a ficha de ronda do Passado para interpretar os símbolos revelados pela lanterna no Presente. [Pistas e dicas do Corredor](../Docs/VALIDACAO_8_DICAS_CORREDOR.md)

A v1.105 relaciona os símbolos das caixas aos códigos das vagas pelo mapa da triagem. Após os dois encaixes no Passado, a transferência fica livre no Presente. [Pistas e dicas do Depósito](../Docs/VALIDACAO_8_DICAS_DEPOSITO.md)

A v1.104 cruza o horário das 22h17, os códigos anotados no Passado e as placas de entrada e saída do quadro. A Manutenção recebeu três níveis de ajuda por objetivo. [Pistas e dicas da Manutenção](../Docs/VALIDACAO_8_DICAS_MANUTENCAO.md)

A v1.103 revisa as pistas da Bilheteria. O canhoto fornece o assento, o mapa informa a série e a etiqueta identifica a gaveta. A Manutenção é a próxima revisão. [Pistas e dicas da Bilheteria](../Docs/VALIDACAO_8_DICAS_BILHETERIA.md)

A v1.102 inicia a graduação dos puzzles pela Cabine. A fase cruza as marcas do programa com a placa do painel e permite solicitar três níveis de ajuda por objetivo. A Bilheteria é a próxima revisão. [Puzzles e dicas da Cabine](../Docs/VALIDACAO_8_DICAS_CABINE.md)

A v1.101 amplia A Última Sessão com 40 lugares, palco e nova tela. O ensaio em Play Mode percorreu a montagem, a sequência dos depoimentos, o epílogo e a verificação de Memórias 10/10. [A Última Sessão ampliada](../Docs/VALIDACAO_7_ULTIMA_SESSAO.md)

A v1.100 amplia o Arquivo Fechado com seis modelos Blender. O ensaio conferiu a ficha do Passado, o leitor do Presente, a coleta do rolo B e a entrega dessa memória a A Última Sessão. [Arquivo Fechado ampliado](../Docs/VALIDACAO_7_ARQUIVO.md)

A v1.99 amplia a Administração e integra seis modelos Blender. O ensaio percorreu o quadro pelo teclado virtual, conferiu a pausa, leu o protocolo e avançou ao Arquivo Fechado. [Administração ampliada](../Docs/VALIDACAO_7_ADMINISTRACAO.md)

## Auditoria v1.38 — 17/11/2026

A auditoria iniciada em 16/11 foi interrompida pela indisponibilidade do ambiente e retomada com acesso aos arquivos. Os registros iniciais foram conferidos: AUDITORIA ainda estava em rascunho; relatórios auxiliares preservavam a análise. Foram consolidados sem repetir as verificações concluídas, após confirmar que os 247 arquivos inventariados mantinham os mesmos hashes.

Resultados: inspeção dos 91 scripts próprios, 11 cenas, 20 prefabs, materiais, animações, áudio, imagens, conteúdo, configurações e dependências; revisão individual das dez fases; achados priorizados; critérios acadêmicos e roteiro de testes. As compilações isoladas anteriores passaram para Editor/Player. Não houve Play Mode, build, medição de desempenho ou escuta dos sons nesta auditoria. A ausência de erro estático não comprova campanha concluível.

Principais prioridades: testar e estabilizar carrinho/caixas e movimentação; verificar segurança da alternância; validar progressão/save e avanço de fase; conferir referências gráficas ausentes; revisar mapas antes de integrar nova arte. Há quatro scripts não resolvidos no Volume padrão e sete referências antigas de depuração no Renderer, sem efeito de execução reproduzido. A nova monocromia depende de eliminar uso exclusivo de cores nos puzzles.

Entregas de continuidade: [AGENTS](../AGENTS.md), [AUDITORIA](../Docs/AUDITORIA.md), [ROADMAP](../Docs/ROADMAP.md), [STATUS](../Docs/STATUS.md), [DECISOES](../Docs/DECISOES.md), inventário e evidências. O GDD mantém histórias geral e das dez fases; a Técnica mantém o mapa de implementação. Nenhum recurso do jogo foi alterado. A modificação preexistente de `Pele quente.mat` foi preservada e excluída da entrega documental.

A etapa seguinte proposta é **2A: validação de movimento, carrinho/placa e caixas/reposição**, com correções condicionadas à reprodução e à autorização do usuário. O roadmap detalha as dez etapas, subdivididas em entregas pequenas. O estado do commit/tag e da publicação remota está em STATUS; não pressupor publicação por existir histórico local.

## Validação inicial 2A — v1.39, 17/11/2026

A compilação isolada passou para Player e Editor. Foram conferidos comandos, configuração do jogador, ligação de carrinho e placa, identificação das caixas pelas vagas e comando de reposição. O Editor em linha de comando ficou aguardando o serviço de licenciamento, deixando os casos jogáveis pendentes. O [registro da etapa 2A](../Docs/VALIDACAO_2A.md) contém o observado e o procedimento para confirmar física, vitória, derrota e reinício na Unity. Nenhuma falha de gameplay foi reproduzida nesta sessão.

## Segurança temporal — v1.40, 17/11/2026

Em v1.40, a revisão de segurança temporal adicionou uma recusa de troca quando um obstáculo da outra época invadiria o espaço de Lia. A compilação e a análise geométrica passaram. O [roteiro na Unity](../Docs/VALIDACAO_2B1.md) preserva as coordenadas para validar as recusas e as trocas normais.

## Leitura e mecanismos — v1.41, 17/11/2026

Na Cabine, porta, grade e compartimento mantêm a colisão na folha móvel. A abertura revela o fragmento e o HUD informa quando ele está disponível. No Depósito, as formas nas caixas e vagas correspondem à pista de armazenamento. A compilação e a conferência dos recursos passaram. O Editor ficou bloqueado pelo licenciamento. [Roteiro para verificar as duas cenas](../Docs/VALIDACAO_2B2.md).

## Progressão e salvamento — v1.42, 17/11/2026

A etapa 2C.1 foi retomada após uma desconexão do ambiente. Foi corrigida a divergência entre os acessos da seleção de fases e o destino de Continuar em saves com registros fora de ordem. O menu agora informa **Do início da fase**. A compilação isolada dos 93 scripts passou para Editor e Player. Os testes de lógica verificaram as 1.024 combinações de conclusão, memórias cumulativas, confirmação de Novo Jogo e preferências. O salvamento nativo e o fluxo em jogo ficam no [roteiro 2C.1](../Docs/VALIDACAO_2C1.md).

## Avanço entre fases — v1.43, 17/11/2026

A etapa 2C.2 conectou os resultados da campanha. O botão de avanço exige a conclusão na ordem prevista, a repetição abre a cena em execução e a Última Sessão retorna ao menu pelo epílogo. Os testes isolados e a conferência das dez cenas passaram. O [roteiro 2C.2](../Docs/VALIDACAO_2C2.md) lista os testes do fluxo real. A validação individual começa pela Cabine na etapa 2C.3.

## Revisão da Cabine — v1.44, 17/11/2026

A primeira entrega de 2C.3 reproduziu e corrigiu a instrução de coleta que permanecia igual após pegar um dos itens. A lógica de vitória, derrota e avanço passou nos ensaios isolados. O [roteiro da Cabine](../Docs/VALIDACAO_2C3_CABINE.md) registra o que depende da execução em jogo. A Bilheteria é a próxima fase da revisão.

## Revisão da Bilheteria — v1.45, 17/11/2026

A segunda entrega de 2C.3 corrigiu os avisos das gavetas e verificou em testes isolados as duas ordens de leitura, a tentativa incorreta, a abertura, o registro e o avanço. O [roteiro da Bilheteria](../Docs/VALIDACAO_2C3_BILHETERIA.md) mantém os critérios de execução em jogo. A revisão continua pela Manutenção após autorização.

## Revisão da Manutenção — v1.46, 17/11/2026

A terceira entrega de 2C.3 alinhou a leitura do registro à abertura animada e corrigiu os objetivos durante a coleta. Foram aprovadas a compilação, a regressão de lógica e a conferência das referências da cena. O [roteiro da Manutenção](../Docs/VALIDACAO_2C3_MANUTENCAO.md) registra o que depende de Play Mode. O Depósito é a próxima fase da revisão.

## Revisão do Depósito — v1.47, 17/11/2026

A quarta entrega de 2C.3 verificou o espaço de encaixe e refinou os objetivos do Depósito. Passaram os testes isolados de posição obstruída, reposição, conclusão e avanço. O [roteiro do Depósito](../Docs/VALIDACAO_2C3_DEPOSITO.md) registra as verificações em jogo ainda pendentes. O Corredor de Serviço é a próxima fase da revisão.

## Revisão do Corredor de Serviço — v1.48, 17/11/2026

A quinta entrega de 2C.3 esclareceu como registrar as marcas reveladas pela lanterna. Os ensaios isolados verificaram a sequência, as restrições de iluminação e a progressão até a Sala 2. O [roteiro do Corredor](../Docs/VALIDACAO_2C3_CORREDOR.md) registra o que ainda depende de Play Mode.

## Revisão da Sala 2 — v1.49, 17/11/2026

A sexta entrega de 2C.3 vinculou a disponibilidade do registro ao fim da revelação do fotograma. Os testes isolados cobriram as nove combinações, os bloqueios de leitura e o avanço. O [roteiro da Sala 2](../Docs/VALIDACAO_2C3_SALA2.md) registra os casos pendentes em jogo. O Saguão é a próxima fase da revisão.

## Revisão do Saguão — v1.50, 17/11/2026

A sétima entrega de 2C.3 habilitou a navegação por teclado na comparação das fontes. A compilação, os ensaios isolados de foco e resposta e a inspeção da cena passaram. O [roteiro do Saguão](../Docs/VALIDACAO_2C3_SAGUAO.md) registra a execução pendente no Editor. A revisão da Administração está registrada a seguir.

## Revisão da Administração — v1.51, 17/11/2026

A oitava entrega de 2C.3 corrigiu a navegação no quadro e sincronizou a disponibilidade do protocolo com o fim da animação da gaveta. A compilação, os ensaios isolados de foco, cronologia e avanço, e a inspeção da cena passaram. O [roteiro da Administração](../Docs/VALIDACAO_2C3_ADMINISTRACAO.md) registra os casos pendentes no Editor.

## Revisão do Arquivo Fechado — v1.52, 17/11/2026

A nona entrega de 2C.3 sincronizou a coleta do rolo B com a subida da tampa, corrigiu a indicação de cancelamento e deu foco às ações de conclusão. As seis disposições, a coleta e o destino A Última Sessão foram exercitados com APIs substitutas. O [roteiro do Arquivo Fechado](../Docs/VALIDACAO_2C3_ARQUIVO.md) registra as verificações em jogo ainda pendentes.

## Revisão de A Última Sessão — v1.53, 17/11/2026

A décima entrega de 2C.3 corrigiu o foco inicial do epílogo e a navegação entre o encerramento e a repetição. Os ensaios isolados cobriram a montagem, a pausa nos quatro depoimentos, a gravação da memória final e a volta ao menu. O [roteiro de A Última Sessão](../Docs/VALIDACAO_2C3_ULTIMA_SESSAO.md) registra a conferência em jogo pendente.

## Revisão das referências da URP — v1.54, 18/11/2026

A etapa 2D removeu subassets de volume sem referência e dados obsoletos de depuração do Renderer PC. A compilação isolada e a inspeção de recursos passaram. O [roteiro da URP](../Docs/VALIDACAO_2D.md) registra o teste nas duas qualidades e a validação gráfica pendente no Editor.

## Revisão do mapa da Cabine — v1.55, 18/11/2026

A etapa 3A marcou três trechos do percurso, fechou a cobertura e ocultou a subida da porta atrás da verga. A inspeção geométrica comparou quatro estados com a versão anterior. O [roteiro do mapa da Cabine](../Docs/VALIDACAO_3A_CABINE.md) mantém pendente a verificação de visibilidade, física e conclusão no Editor.

## Revisão do mapa da Bilheteria — v1.56, 18/11/2026

A etapa 3B organizou o acesso aos guichês e distinguiu as áreas de atendimento e arquivo. A inspeção geométrica confirmou a circulação e os pontos de mira. Os testes isolados confirmaram as duas ordens de pistas, o registro e a transição para Manutenção. A execução na Unity está no [roteiro do mapa da Bilheteria](../Docs/VALIDACAO_3B_BILHETERIA.md).

## Revisão do mapa da Manutenção — v1.57, 18/11/2026

A etapa 3C organizou a bancada e a área de consulta e marcou a ligação entre o quadro e o compartimento. A inspeção geométrica conferiu a circulação e o alcance das interações. Os ensaios isolados confirmaram o uso do módulo, a ligação correta, a leitura e a transição ao Depósito. A confirmação na Unity está no [roteiro do mapa da Manutenção](../Docs/VALIDACAO_3C_MANUTENCAO.md).

## Revisão do mapa do Depósito — v1.58, 18/11/2026

A fase ganhou orientação para o mapa e o comando de reposição, duas fileiras de manobra com placas acima das vagas e uma passagem sinalizada até a etiqueta de Inês. A inspeção preservou a circulação nas duas épocas para zero, uma ou duas vagas ocupadas. O [roteiro da entrega](../Docs/VALIDACAO_3D_DEPOSITO.md) mantém a verificação em jogo das duas ordens, da reposição e da recompensa. A revisão seguinte está descrita abaixo.

## Revisão do mapa do Corredor de Serviço — v1.59, 18/11/2026

O posto de vigia, a curva e a saída lateral agora têm sinalização própria. O trecho principal interditado reforça a informação do registro de Inês. A inspeção preservou o acesso às três marcas e ao registro conforme o estado da grade. O Editor em lote encerrou antes da importação. O [roteiro da entrega](../Docs/VALIDACAO_3E_CORREDOR.md) reúne os testes em jogo.

## Revisão do mapa da Sala 2 — v1.60, 18/11/2026

A bancada de Helena ganhou sinalização e os comandos do console receberam rótulos. A passadeira tem um ponto onde o fotograma cabe inteiro no enquadramento calculado em 16:9. O percurso também aponta para o registro quando a imagem aparece. O [roteiro da entrega](../Docs/VALIDACAO_3F_SALA2.md) reúne os testes em jogo da projeção, do registro e da transição.

## Revisão do mapa do Saguão — v1.61, 18/11/2026

A chegada recebeu um balcão e o percurso orienta as fontes em cada época. A mesa de comparação ficou no eixo da porta administrativa, que identifica o próximo setor da investigação. A inspeção confirmou o mesmo acesso à mesa e às fontes após instalar o balcão. O [roteiro da entrega](../Docs/VALIDACAO_3G_SAGUAO.md) registra os testes de navegação, comparação e avanço pendentes em jogo.

## Revisão do mapa da Administração — v1.62, 18/11/2026

A etapa demarcou recepção e consulta, identificou o quadro e o armário e conectou a revelação da cópia a uma faixa no piso. A frente da gaveta encobria parte da folha nos ângulos avaliados. A pilha elevou a folha e a apoiou mais para dentro. Os testes de planta e mira passaram. O [roteiro da entrega](../Docs/VALIDACAO_3H_ADMINISTRACAO.md) registra a validação da leitura e do avanço que aguarda a Unity.

## Revisão do mapa do Arquivo Fechado — v1.63, 18/11/2026

A etapa distinguiu o catálogo, as estantes e os dois lados do mecanismo. As posições numeradas mantêm a correspondência entre os armários do Passado e do Presente. A sinalização da coleta aparece com o rolo B. Os testes de planta, mira e navegação isolaram os estados da tampa. O [roteiro da entrega](../Docs/VALIDACAO_3I_ARQUIVO.md) registra a validação em jogo pendente.

## Revisão do mapa de A Última Sessão — v1.64, 18/11/2026

O pórtico e os comandos sinalizados dão continuidade ao percurso dos rolos. O letreiro identifica o Cine Aurora no enquadramento final. A análise geométrica identificou a folga insuficiente ao lado das colunas no Presente. O ajuste das poltronas das pontas liberou os dois corredores. A verificação também confirmou o acesso às cinco estações e a imagem inteira na câmera original. O [roteiro da entrega](../Docs/VALIDACAO_3J_ULTIMA_SESSAO.md) registra os testes de exibição e conclusão pendentes em jogo. A entrega encerra a revisão dos dez mapas.

## Prova visual na Cabine — v1.65, 18/11/2026

A primeira fase recebeu a paleta azulada do Presente, o Passado em cinza e iluminação Toon em três faixas. A máscara de cor é aplicada após os efeitos opcionais e funciona pela câmera da Cabine. A revisão confirmou os vínculos e compilou variantes dos dois renderers no compilador Direct3D. O [roteiro da entrega](../Docs/VALIDACAO_4A_CABINE.md) reúne a verificação em jogo e a medição pendentes antes da aprovação visual.

## Kit Low-Poly do Cine Aurora — v1.66, 18/11/2026

A entrega preparou a arquitetura, o mobiliário, a máquina e a decoração representativos do Cine Aurora como quatro prefabs reutilizáveis. A cena de inspeção reúne as peças. Também foi corrigida uma dependência de cópia da imagem na URP após a migração do passe da Cabine. O [roteiro do kit](../Docs/VALIDACAO_4B_KIT.md) registra a inspeção e os testes pendentes no Editor.

## Kit Low-Poly na Cabine — v1.67, 19/11/2026

A Cabine recebeu as quatro famílias de peças do kit nas áreas de chegada, exibição e registros. A inspeção confirmou as dimensões de circulação da configuração anterior e o posicionamento das peças. A validação em jogo foi organizada no [roteiro da Cabine](../Docs/VALIDACAO_4C_CABINE.md) antes da próxima integração, na Bilheteria.

## Kit Low-Poly na Bilheteria — v1.68, 19/11/2026

A espera, os guichês e o arquivo receberam peças do Cine Aurora. A Bilheteria também recebeu o Toon e o contraste de épocas testados estruturalmente na Cabine. A rechecagem do pórtico e a simulação dos percursos passaram. A confirmação visual e o percurso em jogo seguem no [roteiro da Bilheteria](../Docs/VALIDACAO_4C_BILHETERIA.md).

## Kit Low-Poly na Manutenção — v1.69, 19/11/2026

A Manutenção recebeu três peças do Cine Aurora, materiais Toon e contraste temporal. A inspeção manteve os acessos, as placas e a mira das interações. A leitura em jogo e a abertura do compartimento seguem no [roteiro da Manutenção](../Docs/VALIDACAO_4C_MANUTENCAO.md).

## Kit Low-Poly no Depósito — v1.70, 19/11/2026

O Depósito recebeu o pórtico, a rebobinadeira, um cartaz e o contraste temporal das fases anteriores. A inspeção confirmou a navegação nas duas épocas, o deslocamento das caixas e o acesso à etiqueta após os dois encaixes em simulação. A leitura em jogo e a física real estão no [roteiro do Depósito](../Docs/VALIDACAO_4C_DEPOSITO.md).

## Kit Low-Poly no Corredor de Serviço — v1.71, 19/11/2026

O Corredor recebeu três peças do Cine Aurora, materiais Toon e iluminação por época. A simulação confirmou a circulação, o vão da grade e a mira das marcas. A revelação em movimento e a leitura sob a lanterna seguem no [roteiro do Corredor](../Docs/VALIDACAO_4C_CORREDOR.md).

## Kit Low-Poly na Sala 2 — v1.72, 19/11/2026

A Sala 2 recebeu as quatro famílias do kit, materiais Toon e o contraste temporal. A inspeção confirmou a circulação nas fileiras, a mira dos comandos e o enquadramento da tela em três pontos. As nove combinações de lente e fotograma foram cobertas nos ensaios isolados. A leitura, a revelação e a transição em jogo seguem no [roteiro da Sala 2](../Docs/VALIDACAO_4C_SALA2.md).

## Kit Low-Poly no Saguão — v1.73, 19/11/2026

O Saguão recebeu as quatro famílias do kit, materiais Toon e contraste temporal. A checagem da circulação orientou o ajuste das poltronas junto ao banco direito. A simulação confirmou os acessos às duas fontes e à comparação. A leitura e o avanço em jogo seguem no [roteiro do Saguão](../Docs/VALIDACAO_4C_SAGUAO.md).

## Kit Low-Poly na Administração — v1.74, 19/11/2026

A Administração recebeu as quatro famílias do kit, materiais Toon e contraste temporal. A simulação comparou a circulação no Passado, no Presente e no Presente após revelar a cópia. Cinco pontos de mira permaneceram livres na faixa da gaveta. [Roteiro da Administração](../Docs/VALIDACAO_4C_ADMINISTRACAO.md)

## Kit Low-Poly no Arquivo Fechado — v1.75, 19/11/2026

O Arquivo Fechado recebeu quatro peças do kit, materiais Toon e contraste temporal. A análise comparou as rotas antes e depois da integração nas duas épocas e durante a liberação do compartimento. A validação em jogo segue no roteiro. [Roteiro do Arquivo Fechado](../Docs/VALIDACAO_4C_ARQUIVO.md)

## Kit Low-Poly em A Última Sessão — v1.76, 19/11/2026

A integração visual 4C alcançou as dez fases. A entrega de A Última Sessão revisou entrada, poltronas e bancada do rolo A. A simulação confirmou as rotas e o enquadramento original dos quatro depoimentos. O teste manual da v1.76.1 confirmou o epílogo e o retorno ao menu. [Roteiro de A Última Sessão](../Docs/VALIDACAO_4C_ULTIMA_SESSAO.md)

## Ajuste do carrinho da Cabine — v1.76.1, 23/11/2026

O primeiro teste manual da campanha relatou um carrinho imóvel na Cabine. A entrega ajustou o atrito do BoxCollider e conferiu seus vínculos, a compilação e a regressão. No reteste em Play Mode, o jogador confirmou que o carrinho se moveu e a grade abriu. O Editor registrou a sequência das fases seguintes até o retorno ao menu. O jogador confirmou o epílogo. [Roteiro do carrinho](../Docs/VALIDACAO_2A.md#retorno-da-cabine-em-v1761)

## Cronograma acadêmico de referência

A tabela abaixo reproduz os marcos do guia, não as datas reais de execução dos commits. O histórico subsequente registra a evolução efetiva. A cópia do guia informa apresentação em **03/12**, divergindo de 05/12 citado inicialmente; confirmar com a disciplina se houve mudança. Build é recomendada, não obrigatória.

| Data | Versão | Entrega |
|---|---|---|
| 12/11/2026 | `v0.1` | Greybox jogável, primeira pessoa, projetor, teste de física, chegada na cabine e documentos iniciais |
| 19/11/2026 | `v0.2` | Menu e fase, pontuação, cronômetro, estados finais, prefabs, animação e áudio integrados |
| 26/11/2026 | `v0.3` | Dois desafios completos, playtest com outra pessoa, correções priorizadas e teste dos reinícios |
| 03/12/2026 | `v1.0` | Conferência final, apresentação presencial, projeto-fonte e documentação. Build recomendada |

## Histórico e situação

### 12/11/2026 · v0.1

- Criada a cena do cinema no projeto Unity existente com a direção low poly, quatro prefabs e materiais por função.
- Implementados movimento, mira, troca de época, colisões, empurrão no carrinho, zona de chegada e HUD de protótipo.
- Criados README, GDD, documentação técnica e checklist.
- A verificação de execução depende do Play Mode no Editor com a licença disponível. O ambiente isolado de validação não se conectou ao cliente de licenciamento da Unity.

### 12/11/2026 · v0.2

- Integradas as cenas de menu e fase, as duas instâncias do fragmento e o fluxo de coleta, vitória, derrota e reinício.
- O Rigidbody do carrinho passou a participar da progressão, acionando a grade animada. Foram incluídos trilha e efeito sonoro do projetor.
- O ciclo completo de Play Mode deve ser conferido pelo roteiro do README no Editor com a licença disponível.

### 12/11/2026 · v0.2.1

- Após o relato de textos ausentes, os 13 componentes Text das duas cenas foram vinculados a uma fonte local. O arquivo da fonte e sua licença passaram a integrar o projeto.

### 12/11/2026 · v0.3

- Fechado o percurso dos dois desafios. O jogador obtém a chave no passado e volta ao presente para abrir a porta técnica e resolver o desafio do carrinho.
- Incluídos dois Animation Clips com keyframes de posição editáveis na Unity. O tempo inicial passou para três minutos.
- Igor confirmou que a beta funcionou em Play Mode. O registro detalhado de cada caso permanece no roteiro de playtest.

## Roteiro de playtest da beta

Peça a uma pessoa que abra o menu e jogue usando as instruções na tela. Anote etapa, ação, resultado esperado e resultado observado. Priorize bloqueios de progressão e falhas de reinício.

| Verificação | Resultado esperado |
|---|---|
| Tentar abrir a porta técnica no presente antes de obter a chave | O caminho continua bloqueado e a mira informa que falta a chave |
| Trocar para o passado e buscar a chave e o fragmento | A cabine fica acessível, a chave é registrada e o HUD mostra 1/2 |
| Voltar ao presente e abrir a porta com E | A porta usa o clip de abertura e permite chegar ao carrinho |
| Empurrar o carrinho até a placa | A placa fica verde e a grade sobe |
| Recolher o segundo fragmento e chegar à saída | O HUD mostra 2/2 e aparece o resultado de vitória |
| Deixar o tempo acabar | Aparece o resultado de derrota |
| Usar Tentar novamente após cada resultado | A tentativa volta ao presente com chave pendente, 0/2, 03:00 e os objetos e obstáculos nas posições iniciais |

## Versão oficial v1.0 · 12/11/2026

- Mantidos os dois desafios aprovados na beta. A configuração do aplicativo passou a usar o nome The Last Section, versão 1.0.0 e janela inicial de 1280 × 720.
- Conferidos o código C#, a ordem das cenas, as referências dos clips e os materiais do projeto. O Editor registrou a importação dos clips da beta e a execução da fase em Play Mode.
- A tentativa de gerar o executável em uma sessão isolada da Unity parou na inicialização do licenciamento. O roteiro abaixo permite a entrega pelo Editor e as instruções de build estão no README.

## Roteiro da apresentação presencial

| Momento | O que demonstrar | Critérios |
|---|---|---|
| Menu | Abra `MenuPrincipal`, pressione Play e confirme **Novo Jogo** em um perfil de teste. Mostre que o botão do Canvas carrega a Cabine. | AC-09, AC-10 |
| Entrada | Mostre os controles, a colisão com chão e parede, a música e a leitura do HUD. | AC-01, AC-05, AC-13, AC-16 |
| Chave temporal | Mostre a porta bloqueada, alterne as épocas duas vezes para repetir o som e recolha a chave e o primeiro fragmento no Passado. Use a chave no Presente e confira `1/2` no HUD. | AC-02–04, AC-11, AC-14, AC-17, AC-18 |
| Carrinho e painel | Mostre o Rigidbody, empurre o carrinho até a placa e confira grade e cronômetro. Atravesse e use **Estrela → Círculo → Lua**. Recolha o segundo fragmento e alcance a saída. | AC-06, AC-07, AC-11, AC-18, AC-19 |
| Resultados | Mostre a vitória e reinicie. Em outra tentativa, deixe o tempo acabar. Reinicie pelo resultado e confira `03:00`, `0/2`, posição inicial e passagens bloqueadas. | AC-12, AC-20 |
| Inspector | Mostre as duas instâncias de **Fragmento de filme**, os grupos de época e a trilha **Folha → Position** em `AbrirPortaTecnica` e `AbrirGradeCabine`. | AC-08, AC-15 |

A demonstração acima cobre a [matriz de 20 critérios](../Docs/AUDITORIA.md#8-checklist-acadêmico-e-escopo-obrigatório). Na v1.76.1, o jogador confirmou o carrinho e a grade, o epílogo, **Memórias 10/10** após reabrir a Unity e **03:00** e **0/2** ao repetir a Cabine após derrota. O [registro da campanha](../Docs/VALIDACAO_CAMPANHA_V1_76.md) reúne as evidências e as verificações pendentes.

Para mostrar os keyframes, selecione na Hierarchy **Porta técnica** ou **Grade do corredor técnico** e abra **Window → Animation → Animation**. Os dois clipes animam a posição do objeto filho **Folha**. A porta tem chaves nos quadros **0, 4, 12, 27, 43 e 54**. A grade tem chaves nos quadros **0, 6, 15, 31, 48 e 66**. [Porta e grade da Cabine](../Docs/VALIDACAO_9_PORTA_GRADE_CABINE.md)

### Pontos para a explicação técnica

- `PlayerInteraction.Update` localiza o objeto interativo na mira. `CinemaProjector.SwitchEra` troca os grupos da fase e reproduz o efeito sonoro.
- `KeyPickup.OnTriggerEnter` registra a chave na tentativa. `TechnicalDoor.Interact` verifica a posse da chave e aciona a animação de abertura.
- `PushRigidbody.OnControllerColliderHit` aplica força no carrinho. `CartPressurePlate.OnTriggerEnter` identifica esse Rigidbody e libera a grade.
- `FilmFragment.OnTriggerEnter` registra a coleta uma vez. `CinemaRun` controla pontuação, tempo e resultado. `SceneFlow.PlayCinema` recarrega a fase ao iniciar outra tentativa.

## Expansão v1.1 · 12/11/2026

A entrega 1A adiciona a abertura narrativa e a investigação do programa na fase existente. O [GDD](GDD.md#história-do-jogo) contém a história de Lia, o percurso narrativo das dez fases e o texto do ingresso e da primeira pista.

| Verificação da entrega 1A | Resultado esperado |
|---|---|
| Iniciar pelo menu | Aparece o ingresso de Helena. O jogador recebe a missão de recuperar o trecho da última sessão. |
| Continuar e visitar a cabine no passado | A mira oferece a ação de examinar o programa. A leitura mostra Estrela, Círculo e Lua na ordem da sessão. |
| Fechar e voltar ao presente | O HUD indica J. A tecla reabre a mesma pista. |
| Abrir e fechar uma leitura | O cronômetro para durante a leitura e continua depois que o jogador volta à fase. |
| Testar a conclusão e o reinício | A saída exige o programa e os dois fragmentos. Uma nova tentativa restaura o ingresso, a pista pendente e o tempo inicial. |

## Expansão v1.2 · 12/11/2026

A entrega 1B transforma a pista do passado em um puzzle no presente. O painel e os botões são editáveis no Inspector. O compartimento de Helena revela o fragmento final com o clip `AbrirCompartimento`.

| Verificação da entrega 1B | Resultado esperado |
|---|---|
| Explorar e consultar o programa antes da placa | A pista registra Estrela, Círculo e Lua. O tempo permanece em `03:00`. |
| Empurrar o carrinho até a placa | A grade abre e o relógio começa a contar. A consulta com J pausa a contagem. |
| Acionar Estrela e Lua | O HUD informa a ordem incorreta e a sequência volta a `0/3`. |
| Acionar Estrela, Círculo e Lua | O compartimento abre e o fragmento aparece. A saída conclui a tentativa após a coleta. |
| Tentar novamente após vitória ou derrota | A nova tentativa restaura o painel, a tampa, os fragmentos e o cronômetro. |

## Correção v1.2.1 · 12/11/2026

O teste da v1.2 apontou dificuldade para alcançar o fragmento final. A instância foi aproximada da boca do compartimento e o trigger foi estendido para a frente da caixa. O personagem agora usa Shift esquerdo para correr, Espaço para pular e C para agachar.

Após resolver o painel, caminhe até a frente da caixa e confirme que o HUD chega a `2/2`. Confira corrida, salto e agachamento na sala. O fragmento deve permanecer protegido enquanto o compartimento estiver fechado.

## Expansão v1.3 · 12/11/2026

A entrega 1C fecha o percurso da cabine com uma memória que revela a próxima pista da investigação. A ficha à esquerda da tela é opcional e entra no arquivo se for lida em uma tentativa concluída. O GDD registra os dois textos. A produção das outras fases começa depois da validação do Core Loop.

| Verificação da entrega 1C | Resultado esperado |
|---|---|
| Abrir Memórias em um perfil sem progresso | O menu informa como recuperar a primeira memória. |
| Vencer após recolher o fragmento da caixa | O resultado mostra a memória e indica a bilheteria. |
| Voltar ao menu e fechar e reabrir o jogo | A memória permanece disponível no arquivo. |
| Ler a ficha e vencer | A ficha aparece abaixo da memória. Uma derrota nessa tentativa preserva o arquivo anterior. |
| Repetir uma vitória | A memória e a ficha aparecem uma vez, preservando o progresso anterior. |

## Expansão v1.4 · 12/11/2026

Após a validação da cabine, a Fase 2 entrou como cena própria. A memória salva da Fase 1 libera o botão **Bilheteria**. A nova investigação cruza o canhoto do presente com o mapa de assentos do passado. A gaveta correta abre. Na v1.118, o clipe tem seis keyframes e a pasta acompanha a bandeja. A leitura após o fim do movimento fecha a fase e disponibiliza o registro no arquivo de memórias. [Gavetas da Bilheteria](../Docs/VALIDACAO_9_GAVETAS_BILHETERIA.md)

| Verificação da Bilheteria | Resultado esperado |
|---|---|
| Abrir o menu em perfil sem memória da cabine | Bilheteria bloqueada e indicação de como liberá-la. |
| Abrir com a memória da cabine já salva | Bilheteria habilitada, com abertura narrativa e objetivo inicial. |
| Ler o canhoto e o mapa | O HUD chega a `2/2`. A tecla J permite consultar os dois documentos. |
| Tentar uma gaveta lateral | O HUD orienta a comparar o assento com o mapa e a investigação continua. |
| Abrir a gaveta central | A animação revela o registro de retirada. |
| Ler o registro e voltar ao menu | A descoberta aparece em Memórias e permanece após reiniciar o jogo. |

O GDD registra o texto integral da abertura, das pistas e do registro. O próximo ambiente é a manutenção.

## Expansão v1.5 · 12/11/2026

A confirmação da Bilheteria permitiu avançar para a Manutenção. O registro salvo da fase anterior habilita o botão no menu. A nova fase introduz transporte visível de uma peça entre épocas, instalação, dois seletores e um teste de continuidade. O GDD registra a abertura, o diagrama e o relatório de 22h17.

| Verificação da Manutenção | Resultado esperado |
|---|---|
| Abrir o menu com o registro da Bilheteria | Manutenção disponível. |
| Ler o diagrama e pegar o módulo no passado | J consulta a pista, e o módulo aparece em mãos. |
| Voltar ao presente e instalar a peça | O módulo passa ao quadro e os seletores ficam disponíveis. |
| Testar uma combinação incorreta | O HUD pede para conferir o diagrama. O compartimento continua fechado. |
| Testar Cabine e Corredor | A luz verde acende e a tampa revela o registro. |
| Ler o registro e voltar ao menu | O relatório aparece em uma nova página de Memórias e permanece após reiniciar. |

O próximo ambiente é o depósito.

## Expansão v1.6 · 12/11/2026

O Depósito é liberado pelo registro da Manutenção. A fase aproveita a física de empurrar e a alternância de épocas. As duas caixas ocupam a passagem no presente. No passado, cada caixa pode ser deslocada até sua vaga, onde fica fixa e atualiza a posição da caixa correspondente no presente. A recompensa é a etiqueta de transferência de Inês. O GDD contém a abertura, o mapa e a etiqueta.

| Verificação do Depósito | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de salvar o registro da Manutenção | Depósito bloqueado no primeiro caso e disponível no segundo. |
| Ler o mapa no passado e pressionar J depois de fechar a leitura | A consulta exibe as duas vagas. |
| Empurrar a caixa azul à esquerda da própria fileira | A vaga fica verde, o HUD mostra `1/2` e a passagem continua bloqueada no presente. |
| Empurrar a âmbar à direita da própria fileira | O HUD mostra `2/2`. A passagem está livre ao voltar ao presente. |
| Usar o comando de reposição antes de concluir | As duas caixas retornam às posições iniciais em ambas as épocas. |
| Ler a etiqueta, voltar ao menu e abrir Memórias | A quarta página fica disponível e continua lá ao reabrir o jogo. |

O corredor de serviço é a próxima fase prevista após a validação do Depósito.

## Expansão v1.7 · 12/11/2026

A aprovação do Depósito permitiu avançar para o Corredor de Serviço. A fase introduz uma lanterna que Lia recolhe no passado e usa para revelar a rota de Inês no presente. O registro final direciona a investigação para a segunda sala de exibição. A abertura e o texto do registro estão no GDD.

| Verificação do Corredor de Serviço | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de salvar a etiqueta do Depósito | A etiqueta habilita o Corredor de Serviço. |
| Pegar a lanterna no posto no passado e voltar ao presente | O modelo acompanha Lia e a luz pode ser alternada com F. |
| Apontar para uma marca no escuro ou através de uma parede | A marca permanece oculta e o progresso fica igual. |
| Iluminar e registrar as três marcas na ordem | O HUD atualiza o contador e a grade sobe com o clip de abertura. |
| Atravessar a grade e ler o registro final | A leitura conclui a fase e acrescenta uma página em Memórias. |
| Rejogar a fase após ler o registro | A lanterna volta à bancada e a grade começa fechada. A página salva permanece disponível. |

A segunda sala de exibição fica prevista para a próxima entrega, após a validação do Corredor de Serviço.

## Expansão v1.8 · 12/11/2026

O registro da saída lateral libera a Sala 2. A etapa introduz um puzzle de projeção com duas regulagens. Lia consulta a ficha no passado, testa a combinação no presente e recupera a imagem de Helena entregando a lata a Inês. O obturador usa um clip de keyframes e a imagem final acompanha o registro no arquivo de memórias.

| Verificação da Sala 2 | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de salvar o registro da saída lateral | A Sala 2 fica disponível após salvar o registro do corredor. |
| Tentar projetar antes de ler a ficha e depois consultá-la no passado | O console pede a ficha. Depois da leitura, a pista fica disponível com J. |
| Projetar um fotograma incorreto | A tela mostra o corredor vazio. |
| Projetar o fotograma 17 com a lente incorreta | A imagem aparece desfocada. |
| Projetar o fotograma 17 com a lente de 50 mm | O obturador abre, a imagem fica nítida e o registro aparece à direita da tela. |
| Ler o registro, voltar ao menu e abrir Memórias | Uma nova página mostra o fotograma e o texto. As páginas anteriores continuam disponíveis. |
| Rejogar a fase | Os seletores voltam aos valores iniciais e a página já salva permanece no arquivo. |

O Saguão fica previsto para a próxima entrega, após a validação da Sala 2.

## Expansão v1.9 · 12/11/2026

O registro da Sala 2 libera o Saguão. Lia identifica Marta no passado com ajuda do fotograma, lê o relatório exposto no presente e compara as duas fontes. O depoimento acrescenta ao arquivo a versão de quem viu as entrevistas desaparecerem da tela.

| Verificação do Saguão | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de salvar a memória da Sala 2 | O Saguão fica disponível após o registro da Sala 2. |
| Pressionar J em cada época | O fotograma da Sala 2 pode ser consultado. |
| Examinar a mesa sem as duas fontes | A interação indica que ainda faltam o relatório ou o depoimento. |
| Ler o relatório no presente e falar com Marta no passado | O HUD marca 2/2 fontes consultadas. |
| Selecionar uma conclusão incorreta | A comparação permanece aberta e permite nova escolha. |
| Concluir que outro filme entrou no lugar dos depoimentos | O registro final é salvo. A página aparece depois da memória ilustrada da Sala 2. |
| Rejogar a fase | A leitura das fontes recomeça em 0/2 e o depoimento salvo permanece no arquivo. |

A próxima etapa prevista é a Administração, após a validação do Saguão.

## Expansão v1.10 · 12/11/2026

O depoimento de Marta libera a Administração. A fase combina três documentos em duas épocas. O quadro valida a cronologia e aciona a abertura da gaveta do protocolo. O registro aponta para o Arquivo Fechado.

| Verificação da Administração | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de salvar o depoimento | A Administração fica disponível após a investigação do Saguão. |
| Ler os dois documentos no presente e a ordem no passado | A contagem chega a 3/3. Cada documento conta uma vez e fica consultável com J. |
| Usar o quadro antes de reunir os documentos | O quadro indica que faltam leituras. |
| Selecionar um documento fora da ordem | A ordenação reinicia em 0/3 e pode ser refeita. |
| Ordenar a partir de 21h40 | A gaveta abre e revela a cópia do protocolo. |
| Ler o protocolo e voltar ao menu | O registro aparece em Memórias. Rejogar reinicia o quadro e mantém o registro salvo. |

O Arquivo Fechado fica previsto para a próxima entrega, após a validação da Administração.

## Expansão v1.11 · 12/11/2026

O protocolo da Administração libera o Arquivo Fechado. A fase combina uma ficha de Helena, trocas de posição no passado e um leitor no presente. O compartimento guarda a parte restante do filme e a instrução que orienta a Última Sessão.

| Verificação do Arquivo Fechado | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de salvar o protocolo | O Arquivo Fechado fica disponível após a Administração. |
| Selecionar o mesmo porta-rolos duas vezes | A luz verde apaga e a ordem continua igual. |
| Trocar dois porta-rolos no passado e voltar ao presente | Os símbolos aparecem nas mesmas posições nas duas épocas. |
| Testar o leitor com a ficha lida e a ordem incorreta | A tampa permanece fechada e o HUD orienta a consultar a ficha. |
| Testar Triângulo, Círculo e Barra no presente | A tampa sobe e o rolo B fica acessível. |
| Recolher o rolo B e abrir Memórias | A anotação aparece em nova página. Rejogar restaura o armário e mantém o registro salvo. |

A Última Sessão fica prevista para a próxima entrega, após a validação do Arquivo Fechado.

## Expansão v1.12 · 13/11/2026

A recuperação do rolo B libera A Última Sessão. A fase reúne o alinhamento no passado, a montagem dos dois rolos no presente e uma projeção com quatro depoimentos. A exibição recuperada conclui o arco narrativo planejado para as dez fases.

| Verificação da Última Sessão | Resultado esperado |
|---|---|
| Abrir o menu antes e depois de recuperar o rolo B | A décima fase fica disponível após o Arquivo Fechado. |
| Pegar o rolo A e alinhar a projeção no passado | O rolo desaparece da bancada e a luz de conferência aparece na tela. |
| Tentar montar B primeiro ou iniciar com uma etapa pendente | O HUD indica o que falta. |
| Montar A e B no presente e iniciar | O obturador abre, a câmera aponta para a tela e os quatro depoimentos passam na ordem. |
| Aguardar a última legenda | O encerramento aparece e a memória ilustrada é salva. |
| Voltar ao menu e rejogar | Memórias mantém o encerramento e a fase reinicia com os encaixes vazios. |

Após o teste da décima fase, a campanha pode ser revisada de ponta a ponta antes da etapa de refinamento dos sistemas.

## Revisão da campanha v1.12.1 · 13/11/2026

A revisão simulou as condições de conclusão das dez fases e a recarga dos registros a cada etapa. Em paralelo, foram verificados os vínculos das onze cenas no Editor, incluindo o menu, as ações de retorno e reinício e as fontes do HUD. O arquivo **Memórias** agora restringe o foco aos seus controles enquanto está aberto.

| Verificação | Resultado |
|---|---|
| Começar com o progresso vazio | A Cabine fica disponível. As outras fases permanecem bloqueadas e Memórias mostra 0/0. |
| Concluir cada fase e recarregar o progresso | O registro salvo libera a próxima fase. A derrota e a repetição da Cabine preservam as descobertas anteriores. |
| Voltar ao menu e escolher a mesma fase | Os vínculos carregam novamente a cena correspondente. O progresso salvo continua disponível. |
| Passar pela Sala 2 e concluir A Última Sessão | Memórias alterna páginas textuais e ilustradas e chega a 10/10. |
| Navegar até a primeira ou a última página | O botão indisponível devolve o foco para Voltar. Ao fechar, o foco retorna ao menu. |

Os scripts compilaram com as referências da Unity e as 355 verificações de lógica passaram em simulação. O Play Mode automatizado ficou pendente por falha na inicialização da licença. No Editor, o roteiro de teste consiste em abrir Memórias com progresso salvo, navegar com as setas, acionar os controles com Enter e voltar ao menu.

## Refinamento v1.13 · 13/11/2026

As dez fases passaram a exibir um título central ao trocar de época. O aviso usa o projetor existente e combina a animação de escala com a curva de opacidade do prefab. A paleta da interface identifica cada época junto com o texto.

| Verificação | Resultado esperado |
|---|---|
| Entrar na fase e fechar a abertura | A tela fica livre até a primeira troca de rolo. |
| Trocar para o passado e voltar ao presente | O centro exibe PASSADO em âmbar e depois PRESENTE em azul. O aviso desaparece após cerca de 1,45 segundo. |
| Alternar duas vezes rapidamente | A segunda troca reinicia o aviso com o título e a cor da época atual. |
| Abrir uma pista ou um resultado durante o aviso | O aviso desaparece. A interface da fase continua acessível. |
| Reiniciar ou voltar ao menu | A cena volta a exibir o aviso somente depois de uma nova troca. |

A próxima etapa prevista é a iluminação dos cenários por época, após a validação do aviso.

## Refinamento v1.14 · 13/11/2026

A iluminação passou a fazer parte da troca de época nas dez fases. Cada época combina um foco voltado para a área de investigação e sua própria paleta. No Presente do Corredor de Serviço, a área das marcas continua dependente da lanterna.

| Verificação | Resultado esperado |
|---|---|
| Trocar de época na Cabine ou no Arquivo Fechado | O preenchimento muda de âmbar para azul e o foco da época acompanha os objetos do puzzle. |
| Examinar o quadro da Manutenção ou a mesa do Saguão | O foco aponta para o controle ou a pista correspondente. |
| Testar o Corredor de Serviço no presente | O registro lateral recebe o foco frio e as marcas dependem da lanterna. |
| Restaurar a projeção na Última Sessão | O feixe de alinhamento e a tela continuam respondendo à montagem dos rolos. |
| Abrir a Hierarchy e selecionar a iluminação de uma época | O alcance, a cor e as sombras são editáveis pelo Inspector. |

## Refinamento v1.15 — 13/11/2026

As dez fases agora usam vinheta e bloom em perfis de Volume editáveis e névoa linear controlada pela troca de época. A entrega estende a atmosfera à câmera da exibição final. A intensidade da vinheta é maior no Presente e a névoa começa além da distância normal de interação.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Abrir a Cabine e trocar o rolo duas vezes | A névoa e a vinheta esfriam e ficam mais perceptíveis no Presente. No Passado, o efeito nas bordas é mais leve. |
| Usar a lanterna no Corredor de Serviço | A lanterna ainda revela as marcas na distância de leitura. |
| Restaurar a projeção na Sala 2 e concluir A Última Sessão | O fotograma, a imagem final e os textos de conclusão permanecem legíveis. |
| Voltar ao menu e abrir outra fase | A cena carrega com os efeitos da sua época inicial. |

## Refinamento v1.16 — 13/11/2026

A troca de época passa a movimentar os rolos no prefab compartilhado **Projetor**. As marcas nos rolos permitem acompanhar a aceleração e a parada mesmo com o modelo low poly. A animação usa clipes nativos editáveis pelo prefab compartilhado nas dez fases. Na v1.120, o Animator agrupa trocas feitas durante o giro em uma volta adicional. [Rolos e validação](../Docs/VALIDACAO_9_ROLOS_PROJETOR.md)

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Abrir a Cabine e observar o projetor | Os rolos ficam parados antes da primeira troca. |
| Mirar no projetor, pressionar **E** e esperar | A época muda no ato. Os rolos giram em sentidos opostos e completam a volta em 0,95 s. |
| Pressionar **E** duas vezes antes de os rolos pararem | Cada troca funciona, e a segunda reinicia o movimento. |
| Repetir em outra fase | O mesmo prefab responde à troca e a ação continua disponível. |

## Refinamento v1.17 — 13/11/2026

A tela da Sala 2 revela a imagem correta com uma animação de opacidade sincronizada à abertura do obturador. A descoberta continua sendo registrada pela leitura à direita da tela.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Projetar com fotograma ou lente incorretos | A imagem de diagnóstico aparece imediatamente. |
| Projetar com lente de 50 mm e fotograma 17 | A imagem da entrega aparece gradualmente e permanece visível. O registro pode ser lido à direita. |
| Voltar ao Passado durante ou após o efeito e retornar ao Presente | O fotograma recuperado permanece disponível, e a animação termina se ainda estiver em andamento. |

## Refinamento v1.18 — 13/11/2026

A imagem do primeiro depoimento aparece gradualmente na tela de A Última Sessão. A animação de entrada usa cinco keyframes de opacidade e acompanha a abertura do obturador.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Alinhar a projeção, montar os dois rolos e acionar o botão central | A câmera enquadra a tela. A imagem de Orlando aparece em 1,2 s. |
| Assistir até o último depoimento | A tela permanece visível durante os cortes e cada legenda acompanha sua imagem. |
| Voltar ao menu depois da conclusão e abrir Memórias | A página final exibe o registro e a imagem de Helena. |

## Refinamento v1.19 — 13/11/2026

As dez fases ganharam um menu de pausa compartilhado. A pausa preserva a tentativa durante a retomada e usa o fluxo de cenas existente para voltar ao menu principal.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Abrir a pausa durante o cronômetro da Cabine | O tempo, os movimentos e o som param. **Esc** ou **Continuar** retoma a partida. |
| Abrir a pausa durante uma leitura e pressionar **Enter** com **Continuar** selecionado | A pausa fecha e o documento continua aberto. |
| Abrir a pausa durante a projeção de A Última Sessão | A imagem e a legenda permanecem no mesmo depoimento até continuar. |
| Usar as setas e **Enter** para voltar ao menu principal | O menu responde ao mouse e ao teclado, e **Memórias** conserva as descobertas salvas. |

## Refinamento v1.20 — 13/11/2026

O menu de pausa recebeu configurações de vídeo compartilhadas pelas dez fases. Os ajustes aplicados são carregados na abertura do jogo. O padrão é Full HD em tela cheia sem bordas.

| Verificação | Resultado esperado |
|---|---|
| Abrir Configurações com as setas e Enter, mudar a resolução e voltar sem aplicar | A rodada continua pausada. Ao reabrir Configurações, a preferência anterior é exibida. |
| Aplicar 1280 × 720 em janela no executável Windows | A mudança é aplicada se a janela couber na área útil. A preferência continua ao reiniciar. |
| Alternar para tela cheia sem bordas e escolher 1920 × 1080 ou 3840 × 2160 | A resolução selecionada é enviada à Unity. A imagem ocupa a tela do monitor. |
| Tentar aplicar uma janela maior que a área útil do monitor | A página orienta a escolher tela cheia ou reduzir a resolução. A preferência anterior fica salva. |

## Refinamento v1.21 — 13/11/2026

As configurações de vídeo agora permitem reduzir a qualidade gráfica e alternar o pós-processamento de forma independente. As escolhas valem para as dez fases e são recuperadas ao reabrir o jogo.

| Verificação | Resultado esperado |
|---|---|
| Aplicar qualidade Econômica na Cabine | A cena usa a escala de renderização de 80%. A resolução de saída segue a seleção de vídeo. |
| Desligar pós-processamento em Padrão e alternar as épocas | Bloom e vinheta saem das duas épocas. A névoa e a transição de época continuam funcionando. |
| Jogar o Corredor de Serviço em Econômica e testar a lanterna | A lanterna ainda permite revelar as marcas e progredir. |
| Pausar durante a exibição final e alternar pós-processamento | A câmera que enquadra a tela acompanha a escolha. A projeção retoma ao fechar a pausa. |
| Voltar sem aplicar e depois reiniciar após aplicar outra escolha | Edições descartadas somem e escolhas aplicadas permanecem. |

## Refinamento v1.22 — 13/11/2026

A trilha e a troca de rolo foram ligadas a grupos separados no Audio Mixer. O menu de pausa aplica e salva três níveis de volume. O padrão de 100% preserva a mixagem inicial.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Aplicar Música em 0% e Efeitos em 100%, continuar e trocar o rolo | A trilha fica inaudível e a troca de rolo permanece audível. |
| Aplicar Música em 100% e Efeitos em 0%, continuar e trocar o rolo | A trilha é audível e o efeito de troca fica inaudível. |
| Aplicar Volume geral em 0% e continuar | A trilha e a troca ficam inaudíveis. |
| Alterar um slider e voltar sem aplicar | Ao reabrir a página, o slider mostra o último nível aplicado. |
| Aplicar novos níveis e reabrir o jogo | Os mesmos níveis voltam nos sliders e na reprodução. |

## Refinamento v1.23 — 13/11/2026

A página de configurações está disponível antes de entrar em uma fase. O menu principal e a pausa usam o mesmo prefab e leem as mesmas preferências de vídeo e áudio.

| Verificação | Resultado esperado |
|---|---|
| Abrir **Configurações** pelo menu principal e pressionar **Esc** | Volta à seleção de fases com foco no botão **Configurações**. |
| Aplicar um nível de volume ou uma qualidade gráfica antes de abrir a Cabine | A escolha é usada na fase e aparece nas configurações da pausa. |
| Aplicar uma escolha pela pausa, voltar ao menu principal e abrir **Configurações** | A página carrega a escolha aplicada durante a partida. |
| Alterar uma opção e usar **Voltar** antes de aplicar | A próxima abertura mostra a preferência salva. |
| Abrir **Memórias** depois de sair de **Configurações** | O arquivo permanece disponível e pode ser fechado normalmente. |

## Refinamento v1.24 — 13/11/2026

O menu principal passou a indicar a próxima fase pendente e a abri-la pelo botão **Continuar**. A etapa usa o progresso salvo pelas conclusões da campanha.

| Verificação | Resultado esperado |
|---|---|
| Abrir o menu com um jogo novo | **Continuar** indica **Cabine** e pode ser acionado com **Enter**. |
| Concluir a Cabine e voltar ao menu | **Continuar** leva à **Bilheteria**. |
| Sair de uma fase pela pausa antes de concluir e usar **Continuar** | A mesma fase começa uma nova tentativa. |
| Voltar ao menu depois de concluir A Última Sessão | O rótulo mostra **Campanha concluída**, o botão fica desativado e as fases desbloqueadas podem ser repetidas. |

## Refinamento v1.25 — 13/11/2026

O menu principal recebeu **Novo Jogo**. A confirmação avisa que a campanha será reiniciada e deixa **Cancelar** em foco para evitar o reinício acidental.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Abrir **Novo Jogo** com memórias salvas e confirmar o botão inicialmente destacado com **Enter** | O botão **Cancelar** fecha a caixa. O progresso e as memórias continuam disponíveis. |
| Reabrir a confirmação e pressionar **Esc** | A seleção de fases volta e **Novo Jogo** recebe o foco. |
| Em um perfil de teste, escolher **Reiniciar campanha** | A Cabine abre. Ao voltar ao menu, **Continuar** indica Cabine, as fases seguintes estão bloqueadas e **Memórias** está vazio. |
| Ajustar vídeo ou áudio antes de reiniciar a campanha | As mesmas preferências aparecem em **Configurações** depois do reinício. |

## Refinamento v1.26 — 13/11/2026

O menu principal passou a oferecer uma tela de créditos com os quatro integrantes e suas funções. O botão **Sair** encerra a aplicação.

| Verificação | Resultado esperado |
|---|---|
| Abrir **Créditos** por clique ou teclado | Aparecem os nomes e as funções registrados no GDD. |
| Pressionar **Esc** ou acionar **Voltar** | A seleção de fases reaparece com o foco em **Créditos**. |
| Acionar **Sair** no Editor ou no build Windows | O Play Mode termina no Editor. O executável fecha no Windows. |

## Refinamento v1.27 — 13/11/2026

A entrada da Cabine recebeu uma transição de 1,05 s e um texto que identifica o Cine Aurora, a relação de Lia com Helena e o projetor como primeiro ponto de investigação. O GDD reúne o texto que aparece no jogo.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Entrar na Cabine pelo menu | A tela escura revela o cartão da abertura e a sala ao fundo. |
| Pressionar **Enter** durante ou depois da transição | O cartão fecha, o cursor volta ao jogo e a exploração começa. O cronômetro aguarda a placa de pressão. |
| Ler o programa no Passado e consultá-lo com **J** | A pista abre diretamente com seu próprio texto. |
| Pausar durante a abertura e continuar | A leitura e a animação retomam após a pausa. |

## Refinamento v1.28 — 13/11/2026

Cada fase usa duas ambiências originais nas instâncias de **Projetor**, com transição de 0,85 s. O controle **Ambiência** em Configurações ajusta os dois loops da fase em jogo.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Abrir a Cabine no Presente e pressionar **E** diante do projetor | O ar do Presente cede lugar ao motor e à película do Passado. |
| Trocar de época duas vezes em sequência | O volume inverte suavemente a partir do ponto da troca. |
| Pausar durante a mudança de som e continuar | A pausa interrompe a reprodução e a mistura retoma do mesmo ponto. |
| Ajustar **Música** para 0% e manter **Efeitos** | A ambiência e a troca de rolo continuam audíveis. |
| Ajustar **Efeitos** para 0%, aplicar e retomar | A ambiência e a troca de rolo ficam inaudíveis. A trilha segue o volume de **Música**. |

## Refinamento v1.29 — 15/11/2026

A porta técnica e a grade da Cabine ganharam efeitos 3D ligados aos clipes de abertura. Como o Corredor de Serviço usa o mesmo clipe de grade, a saída lateral também recebeu os componentes que reproduzem o efeito.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Tentar abrir a porta técnica antes de coletar a chave | A porta continua fechada e o efeito de abertura fica em silêncio. |
| Coletar a chave no Passado, voltar ao Presente e usar **E** na porta | A fechadura estala e o metal raspa enquanto a porta sobe. |
| Empurrar o carrinho sobre a placa de pressão | A grade abre com batidas metálicas e o cronômetro começa. |
| Completar as marcas do Corredor de Serviço | A grade da saída lateral abre com o mesmo efeito. |
| Aplicar **Efeitos sonoros** em 0% antes de acionar um mecanismo | O mecanismo abre normalmente e o efeito fica inaudível. |

## Refinamento v1.30 — 15/11/2026

O prefab **Jogador**, usado nas dez fases, ganhou um sistema de passos com ritmo e volume definidos pelo deslocamento de Lia.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Avançar com **W** e segurar **Shift esquerdo** em seguida | A corrida aumenta o ritmo e o volume dos passos. |
| Mover-se com **C** pressionado | Os passos ficam mais espaçados e suaves. |
| Soltar **W**, correr contra uma parede ou pular com **Espaço** | Os passos param quando Lia deixa de avançar ou fica no ar. |
| Abrir a pausa com **Esc** e retomar | Nenhum passo novo durante a pausa. O som volta com o movimento. |
| Aplicar **Efeitos sonoros** em 0% | Os passos ficam inaudíveis. |

## Refinamento v1.31 — 15/11/2026

O áudio de movimento do prefab **Jogador** passou a reproduzir a impulsão e o impacto da aterrissagem. A mesma fonte do grupo **Efeitos** recebe os passos e os dois novos clipes.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Entrar na Cabine e esperar o jogador ficar parado no piso | A acomodação do jogador na cena fica em silêncio. |
| Pular no lugar com **Espaço** | A impulsão soa no começo do salto e uma batida única marca o retorno ao chão. |
| Pular durante a corrida ou pressionar **Espaço** de novo no ar | A impulsão só toca no salto aceito. O ritmo dos passos volta ao avançar no piso. |
| Sair da borda de uma plataforma alta o bastante | O impacto toca ao chegar ao chão e cresce conforme a velocidade da queda. |
| Pausar durante um salto e retomar | O impacto ocorre ao reencontrar o chão depois da pausa. |

## Refinamento v1.32 — 15/11/2026

A Cabine passou a usar dois efeitos originais de coleta. Os fragmentos compartilham um efeito. A reprodução acompanha a atualização do estado da tentativa.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| No Passado, coletar a chave e o primeiro fragmento | A chave produz um tilintar e o fragmento toca um clique com um tom curto quando soma um ponto. |
| Resolver o painel no Presente e recolher o fragmento final | O segundo fragmento repete a confirmação sonora e soma o segundo ponto. |
| Ficar na posição de um fragmento já recolhido | O efeito toca uma vez por coleta. |
| Aplicar **Efeitos sonoros** em 0% antes de recolher um item | A coleta atualiza a tentativa e o efeito fica inaudível. |

## Refinamento v1.33 — 15/11/2026

O prefab **Painel de projeção** ganhou avisos distintos de erro e solução. Os efeitos acompanham o reinício da sequência e a abertura do compartimento.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Pressionar **E** em um botão com o painel ainda desabilitado | A entrada não produz aviso sonoro. |
| Ler o programa, acionar a placa e começar com **Lua** | Um aviso grave toca e a sequência fica em **0/3**. |
| Inserir **Estrela → Círculo → Lua** | O som ascendente toca na última entrada e o compartimento abre. |
| Apertar **E** novamente com o painel resolvido | O aviso de solução não se repete. |
| Aplicar **Efeitos sonoros** em 0% e repetir em uma nova tentativa | Os resultados do painel continuam funcionando em silêncio. |

## Refinamento v1.34 — 15/11/2026

A Cabine ganhou efeitos originais de vitória e derrota. O som acompanha o resultado da tentativa e reusa o grupo **Efeitos**.

| Verificação em Play Mode | Resultado esperado |
|---|---|
| Recuperar os dois fragmentos, resolver o painel e alcançar a saída verde | O tema de vitória toca uma vez ao abrir **Trecho recuperado**. |
| Energizar o painel e deixar o cronômetro chegar a zero | O tema de derrota toca uma vez junto de **O tempo acabou**. |
| Observar a tela de resultado e escolher **Tentar novamente** | O tema não se repete na tela. A nova partida começa com o cronômetro cheio e sem aviso de resultado. |
| Ajustar **Efeitos sonoros** para 0% antes do desfecho | O resultado aparece em silêncio. |

## Revisão v1.35 — 15/11/2026

A revisão cobriu o fluxo do menu à Bilheteria. Os scripts de jogo passaram pelos cenários simulados com chamadas de cena e armazenamento substituídos por versões em memória. A inspeção dos arquivos das cenas conferiu os botões, as referências do HUD e as instâncias dos prefabs. O Editor registrou a compilação e a importação dos áudios de resultado da v1.34. A rodada integral em Play Mode segue pendente para conferir navegação, colisões, áudio e persistência entre sessões.

| Fluxo verificado | Resultado na simulação |
|---|---|
| **Continuar** sem progresso | Destino **Cabine** e Bilheteria bloqueada. |
| Abertura, troca de época e início do cronômetro | **Continuar** libera o controle. A troca ativa a época correta e o cronômetro começa com o carrinho sobre a placa. |
| Pista, chave, pontuação e painel | A pista permanece consultável, os fragmentos pontuam uma vez e a sequência correta abre o compartimento. |
| Derrota e nova tentativa | A tela e o som aparecem uma vez em **00:00**. A derrota mantém a Bilheteria bloqueada. O reinício volta a **0/2** e **03:00**. |
| Vitória e retorno ao menu | A saída exige os dois fragmentos e a projeção restaurada. O resultado registra a memória, libera a Bilheteria e muda o destino de **Continuar**. |
| Novo Jogo cancelado ou confirmado | Cancelar mantém o progresso. Confirmar limpa a campanha e preserva a preferência de áudio. |

### Roteiro em Play Mode

1. Abra `MenuPrincipal.unity` e entre na Cabine. Se a instalação já tiver progresso, selecione **Cabine** no menu. Para verificar que a Bilheteria começa bloqueada, use um perfil sem progresso.
2. Ative a placa e espere a derrota. Use **Tentar novamente** e confira a abertura, o retorno ao Presente, **0/2** e **03:00**.
3. Jogue até a vitória, selecione **Voltar ao menu** e abra **Bilheteria**. Se a Bilheteria ainda não foi concluída, confira que **Continuar** aponta para ela. Reabra o jogo para confirmar que o desbloqueio foi salvo.

## Revisão v1.36 — 15/11/2026

A revisão cobriu as fases 2 a 5 até o desbloqueio da Sala 2. A inspeção dos arquivos das cenas confirmou os vínculos do menu, do HUD, dos controles de reinício e dos objetos dos puzzles. A simulação executou os scripts do projeto com colisões, callbacks e armazenamento substituídos por versões controladas em memória.

| Fase | Caso verificado na simulação | Próximo desbloqueio |
|---|---|---|
| Bilheteria | O canhoto e o mapa liberam o teste das gavetas. A gaveta central revela o registro. A leitura conclui a fase. | Manutenção |
| Manutenção | O módulo e o diagrama permitem testar o circuito. A combinação Cabine e Corredor libera o registro. A leitura conclui a fase. | Depósito |
| Depósito | Cada vaga recusa a caixa incorreta. A reposição restaura as versões das caixas nas duas épocas. A etiqueta no Presente salva a conclusão. | Corredor de Serviço |
| Corredor de Serviço | A lanterna é recolhida no Passado. No Presente, as três marcas exigem luz, linha de visão e ordem. Só a leitura do registro salva a conclusão. | Sala 2 |

O reinício recria a tentativa de cada fase e preserva as descobertas salvas. O menu **Memórias** apresentou cinco páginas em ordem, da Cabine ao Corredor, no cenário simulado.

### Roteiro em Play Mode

Siga, no README, os passos de Bilheteria, Manutenção, Depósito e Corredor de Serviço. Em cada fase, tente uma interação incorreta antes de resolver o puzzle. Volte ao menu após ler o registro e confira o destino de **Continuar**. Repita uma das fases pelo botão de reinício e, depois de completar o Corredor, abra **Memórias** e **Sala 2**. No Editor, ainda é preciso conferir o empurrão das caixas, a mira da lanterna, o HUD e a persistência após fechar e reabrir o jogo.

## Revisão v1.37 — 15/11/2026

A revisão cobriu as fases 6 a 10. Os arquivos das cenas confirmaram os vínculos do menu, do HUD, dos botões de escolha e dos prefabs. Os scripts foram exercitados com chamadas de cena, tempo, renderização e armazenamento simulados.

| Fase | Caso verificado na simulação |
|---|---|
| Sala 2 | A ficha habilita o teste. O console distingue fotograma incorreto de falta de foco. A lente de 50 mm e o fotograma 17 revelam a imagem. Ler o registro libera o Saguão. |
| Saguão | A comparação exige o programa, o relato de Marta e o relatório. Identificar a substituição salva o depoimento e libera a Administração. |
| Administração | Documentos repetidos contam uma vez. Errar a ordem zera a cronologia. Uma conclusão compatível com as três fontes inicia a abertura da gaveta. Ler o protocolo libera o Arquivo Fechado. |
| Arquivo Fechado | Selecionar duas vezes o mesmo porta-rolos cancela a seleção. A ficha define a sequência dos símbolos, e a placa informa em que ordem se leem as posições. Recolher o rolo B libera A Última Sessão. |
| A Última Sessão | A projeção exige a máscara correspondente ao formato e os dois rolos montados. Uma recusa preserva a montagem. A pausa suspende a troca de depoimentos, e a conclusão é salva após o quarto trecho. |

A simulação verificou que cada reinício restaura o estado da tentativa. Depois do final, **Continuar** fica desativado com o texto **Campanha concluída**, a Última Sessão pode ser jogada novamente e **Memórias** apresenta dez páginas. A Sala 2 e o encerramento usam páginas ilustradas.

### Roteiro em Play Mode

Siga, no README, o percurso da Sala 2 a A Última Sessão. Tente uma combinação incorreta em cada puzzle que aceita escolhas e confira **Continuar** após cada registro. Na projeção final, pause no meio de um depoimento e confirme imagem, câmera, legenda e som ao retomar. Volte ao menu, abra **Memórias** até **10/10** e confira o estado após fechar e reabrir o jogo.

## Correção v1.37.1 — 15/11/2026

Durante o teste em Play Mode, o carrinho da Cabine deixou de responder ao empurrão. A implementação dependia da direção retornada pelo contato do `CharacterController` e aplicava uma força fixa a cada chamada, tornando o empurrão sensível à frequência dos quadros. O controlador agora fornece a direção horizontal da entrada. O componente aplica um impulso proporcional ao tempo do quadro e contabiliza cada corpo uma vez por movimento.

Para validar na Cabine, abra a porta técnica com a chave no Presente. Fique entre o carrinho e a parede direita, vire para a placa dourada e caminhe contra ele. Ao alcançar a placa, a grade deve abrir e o cronômetro deve começar. No Depósito, cruze os símbolos das caixas com os códigos do mapa e das placas, faça os encaixes no Passado e confira o reposicionamento no Presente.

## Checklist da V2

Cada item corresponde a uma verificação da rubrica ou a uma obrigação de apresentação. Marque após demonstrar o comportamento no jogo ou no Inspector. A auditoria v1.38 não marcou requisitos de execução como aprovados: consulte a matriz AC-01–20 e os testes T-01–12 em [AUDITORIA](../Docs/AUDITORIA.md). As histórias e roteiros anteriores permanecem como histórico; para o percurso atual use README e a matriz de auditoria.

### Mecânicas e C#

- [ ] Movimentar o jogador com os controles informados.
- [ ] Trocar o rolo e liberar o caminho para a cabine.
- [ ] Mostrar uma interação em C# que altera o estado do jogo.
- [ ] Coletar um fragmento, atualizar a pontuação em C# e confirmar que a coleta não pontua duas vezes.

### Física, colisões e prefabs

- [ ] Confirmar que o chão e um obstáculo sólido bloqueiam a passagem.
- [ ] Atravessar um trigger que altera o estado do jogo.
- [ ] Demonstrar o carrinho reagindo fisicamente ao empurrão.
- [ ] Inspecionar pelo menos duas instâncias de um prefab usado no jogo.

### Cenas, interface e resultados

- [ ] Fazer a transição entre menu e fase.
- [ ] Iniciar a partida pelo botão do menu em Canvas.
- [ ] Conferir pontuação e cronômetro atualizando no HUD.
- [ ] Demonstrar os resultados de vitória e derrota.

### Animação, áudio e leitura visual

- [ ] Ouvir a música de fundo durante a fase.
- [ ] Ouvir o efeito sonoro ao trocar o rolo e repetir a ação.
- [ ] Acionar as animações da porta e da grade, inspecionar o Animator e mostrar os seis keyframes de cada clipe na janela Animation.
- [ ] Distinguir personagem, obstáculos e objetos interativos durante o percurso.

### Game design e jogabilidade

- [ ] Demonstrar como a troca de época muda a decisão do jogador e localizar a adaptação no GDD.
- [ ] Resolver os dois desafios distintos.
- [ ] Completar uma tentativa sem bloqueios ou erros que interrompam a partida.
- [ ] Reiniciar após vitória e derrota e conferir posição, pontuação e demais estados sem duplicação.

### Materiais e apresentação

- [ ] Abrir o projeto-fonte com `Assets`, `Packages`, `ProjectSettings` e `.meta`.
- [ ] Conferir o GDD atualizado, instruções e créditos com as condições de uso dos recursos externos.
- [ ] Preparar a demonstração presencial com o jogo em execução.
- [ ] Cada integrante localizar e explicar a condição e o efeito das funcionalidades em que trabalhou.

## Ferramentas e referências

- [Versões, dependências e manutenção](Tecnica.md)
- [Escopo criativo e decisões](GDD.md)
- [Critérios de avaliação — UNITRI](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html#avaliacao)
