# Continuidade do projeto — Passado e Presente / The Last Section

## Escopo e autorização
- Trabalhar neste projeto Unity existente. Não recriar o projeto nem descartar sistemas funcionais.
- A execução iniciada em 16/11/2026 autoriza somente auditoria, documentação e planejamento. Não implementar correções de gameplay, mapas, arte ou sistemas nesta etapa.
- Realizar entregas pequenas, verificáveis e funcionais. Ao concluir cada etapa, apresentar resultados e aguardar autorização para a próxima.
- Antes de trabalhar, ler `Docs/STATUS.md`, `Docs/ROADMAP.md`, `Docs/DECISOES.md` e os achados pertinentes de `Docs/AUDITORIA.md`. Atualizar esses registros ao concluir o trabalho.
- Não afirmar execução, testes, commits, push ou releases sem evidência. Diferenciar inspeção estática, simulação e teste real no Unity Editor/build.
- Auditoria consolidada em 17/11/2026: consultar `Docs/INVENTARIO_AUDITORIA.csv` e `Docs/EVIDENCIAS_AUDITORIA.json` para a cobertura anterior. Não repetir análises concluídas quando a base não mudou; conferir hashes/estado Git e priorizar pendências. A conclusão documental não autoriza iniciar a entrega 2A.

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
