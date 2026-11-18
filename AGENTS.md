# Continuidade do projeto — Passado e Presente / The Last Section

## Escopo e autorização
- Trabalhar neste projeto Unity existente. Não recriar o projeto nem descartar sistemas funcionais.
- A auditoria foi concluída em v1.38. Em 17/11/2026, o usuário autorizou as tarefas 2A, 2B.1, 2B.2, 2C.1, 2C.2 e 2C.3 na Cabine, na Bilheteria, na Manutenção, no Depósito, no Corredor de Serviço, na Sala 2, no Saguão, na Administração, no Arquivo Fechado e em A Última Sessão. Consultar os roteiros `Docs/VALIDACAO_2A.md`, `Docs/VALIDACAO_2B1.md`, `Docs/VALIDACAO_2B2.md`, `Docs/VALIDACAO_2C1.md` e `Docs/VALIDACAO_2C2.md` para a execução pendente na Unity. Confira `Docs/VALIDACAO_2C3_CABINE.md` para a correção dos objetivos e os casos pendentes em jogo. Confira `Docs/VALIDACAO_2C3_BILHETERIA.md` para os avisos das gavetas e os casos em jogo da Bilheteria. Confira `Docs/VALIDACAO_2C3_MANUTENCAO.md` para a liberação do registro da Manutenção. Confira `Docs/VALIDACAO_2C3_DEPOSITO.md` para a proteção dos encaixes e o roteiro de reposição no Depósito. Confira `Docs/VALIDACAO_2C3_CORREDOR.md` para as marcas e a saída lateral do Corredor de Serviço. Confira `Docs/VALIDACAO_2C3_SALA2.md` para o fotograma e o roteiro da Sala 2. Confira `Docs/VALIDACAO_2C3_SAGUAO.md` para a comparação das fontes no Saguão. Confira `Docs/VALIDACAO_2C3_ADMINISTRACAO.md` para o quadro, a gaveta e a progressão na Administração. Confira `Docs/VALIDACAO_2C3_ARQUIVO.md` para a troca dos porta-rolos, o compartimento e a coleta do rolo B. Confira `Docs/VALIDACAO_2C3_ULTIMA_SESSAO.md` para a exibição e o epílogo. A revisão de lógica e configuração das dez fases foi entregue. O Play Mode permanece pendente. Em 18/11/2026, o usuário autorizou 2D. Confira `Docs/VALIDACAO_2D.md` para a limpeza de referências na URP e os testes das duas qualidades no Editor. O usuário autorizou 3A em 18/11/2026. Consulte `Docs/VALIDACAO_3A_CABINE.md` para o teto, a sinalização e o percurso da Cabine. O usuário autorizou 3B em 18/11/2026. Consulte `Docs/VALIDACAO_3B_BILHETERIA.md` para a fila, os guichês e o arquivo da Bilheteria. O usuário autorizou 3C em 18/11/2026. Consulte `Docs/VALIDACAO_3C_MANUTENCAO.md` para as áreas de trabalho, os comandos e a ligação de serviço da Manutenção. O usuário autorizou 3D em 18/11/2026. Consulte `Docs/VALIDACAO_3D_DEPOSITO.md` para a triagem, as fileiras de manobra e a passagem do Depósito. O usuário autorizou 3E em 18/11/2026. Consulte `Docs/VALIDACAO_3E_CORREDOR.md` para o posto de vigia, a curva e a saída lateral. O usuário autorizou 3F em 18/11/2026. Consulte `Docs/VALIDACAO_3F_SALA2.md` para a consulta, o console e a observação do fotograma. A validação em jogo de 2D e de 3A a 3F segue pendente. A próxima frente prevista é 3G, Saguão, após nova autorização.
- Realizar entregas pequenas, verificáveis e funcionais. Ao concluir cada etapa, apresentar resultados e aguardar autorização para a próxima.
- Antes de trabalhar, ler `Docs/STATUS.md`, `Docs/ROADMAP.md`, `Docs/DECISOES.md` e os achados pertinentes de `Docs/AUDITORIA.md`. Atualizar esses registros ao concluir o trabalho.
- Não afirmar execução, testes, commits, push ou releases sem evidência. Diferenciar inspeção estática, simulação e teste real no Unity Editor/build.
- Consultar `Docs/INVENTARIO_AUDITORIA.csv` e `Docs/EVIDENCIAS_AUDITORIA.json` para a cobertura anterior. Conferir hashes e estado Git antes de decidir se uma verificação precisa ser repetida.

## Preservação e organização
- Verificar `git status` antes de editar e preservar alterações do usuário. No início desta auditoria existe uma modificação preexistente em `Assets/TheLastSection/Materials/Pele quente.mat`; não incluí-la em commits desta etapa.
- Preferir Scenes, Prefabs, Materials, Animation Clips com keyframes, Animator Controllers, ScriptableObjects e componentes nativos editáveis pelo Inspector. Código concentra lógica e comportamentos, com responsabilidades separadas.
- Não reconstruir cenas, modelos ou interfaces em tempo de execução quando puderem existir como recursos editáveis. Verificar dependências antes de remover ou renomear recursos.
- Documentar história geral e histórias das fases no GDD. Manter README e os três documentos de `Documentacao/` coerentes com o estado real do projeto.

## Direção aprovada para o planejamento
- Identidade 3D Low-Poly Stylized com silhuetas e cenários trabalhados; iluminação Cel/Toon Shading.
- Presente azulado, acolhedor, tranquilo, com indícios discretos de inquietação.
- Passado em preto e branco, opressivo e cinematográfico; exceções cromáticas somente com justificativa narrativa explícita.
- Terror psicológico, mistério, exploração e puzzles temporais. Manter pelo menos dez fases com identidades e progressão próprias.
- Ordem de trabalho: auditoria; gameplay; mapas; visual; personagens/animações; atmosfera/narrativa; áudio/efeitos; cutscenes/menus; segredos/conquistas; polimento/testes. Explicar dependências que exijam ajustes.
- O uso do nome “Passado e Presente” no pedido não autoriza renomear automaticamente namespace, cenas, IDs de saves ou repositório The Last Section.

## Versionamento e comunicação
- Repositório: https://github.com/oigorfilipi/Tha_Last_Section.git.
- Commits incrementais no padrão `[Categoria] Descrição - vX.Y`, com terceiro número para correções específicas; tags e releases correspondentes, títulos e resumos em português.
- Documentar separadamente operações locais e publicação remota. Não misturar alterações preexistentes do usuário.
- Comunicar em português: o que foi feito, arquivos alterados, como verificar, limitações, versão e próxima etapa.
- Créditos conhecidos: Igor Filipi Teixeira de Oliveira (@oigorfilipi), Heloisa (@heloisl), Isaac (@Gorgommel), Amanda. Responsabilidades informadas: Igor — design, arte 3D, animação, level e áudio; Heloisa — áudio, QA e programação; Isaac — QA e programação; Amanda — produção. Não inventar outros dados.
