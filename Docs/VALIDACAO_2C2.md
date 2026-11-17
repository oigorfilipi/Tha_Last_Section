# Avanço entre fases — validação 2C.2

## Comportamento na v1.43

O resultado concluído das fases 1 a 9 exibe **Próxima fase**, **Jogar novamente** e **Voltar ao menu**. O destino de avanço é a fase imediatamente seguinte à que está em execução. Ela precisa estar desbloqueada pelas conclusões existentes. Na derrota da Cabine, **Próxima fase** fica oculto. A Última Sessão apresenta o epílogo com **Jogar novamente** e **Encerrar campanha**. Encerrar volta ao menu depois que o registro final foi salvo pela própria fase.

O botão **Próxima fase** é uma instância do prefab em cada tela de resultado. A lógica usa as cenas configuradas no Inspector em SceneFlow. O mesmo componente atende aos botões de resultado e aceita uma solicitação de carregamento por vez.

## Verificações realizadas

| Verificação | Resultado |
|---|---|
| Compilação isolada | Os 93 scripts do projeto passaram nas configurações Editor e Player. |
| Navegação com APIs substitutas | 1.024 combinações de save × dez fases. A campanha inteira, as dez repetições, o retorno final, cliques duplicados e destino inválido foram exercitados. Também foram verificadas as regressões do menu e do reset. |
| Resultado da Cabine com vitória anterior no save | O código do HUD manteve o avanço oculto durante a fase e na derrota. A vitória da tentativa atual mostrou o botão no teste de lógica. |
| Persistência simulada | Um segundo processo leu o JSON de teste e retomou a campanha. Os testes de navegação não gravaram progresso adicional. |
| Configuração serializada | Foram lidos 5.782 objetos nas 11 cenas e no prefab. Foram conferidos os IDs e referências do prefab, os destinos no build, os botões de repetir e menu e a posição das ações no cartão de resultado. |

A tentativa em modo batch usou uma cópia isolada do projeto. O log registrou timeout de 60 s no canal do serviço de licenciamento e falha de inicialização após cerca de 75 s. O Editor não chegou ao Play Mode. Os testes acima verificam o código e os arquivos, enquanto o carregamento real, a renderização do HUD e o PlayerPrefs nativo continuam pendentes.

## Roteiro na Unity

Abra **MenuPrincipal** na Unity 6000.6.6f1 e entre em Play Mode. Para começar do zero e testar a persistência, use uma cópia com outro **Product Name**. Confirmar **Novo Jogo** reinicia a campanha do perfil em uso.

| Teste | Procedimento | Resultado esperado |
|---|---|---|
| Primeira vitória | Comece na Cabine, conclua o puzzle e clique em **Próxima fase**. | Bilheteria abre direto. A memória da Cabine fica disponível. |
| Repetição e derrota | Volte à Cabine pelo menu, acione o cronômetro e deixe o tempo acabar. Clique em **Jogar novamente**. | Derrota mostra apenas repetição e retorno ao menu, inclusive com vitória anterior salva. A Cabine reabre do início. |
| Duplo clique | Na Bilheteria, conclua a fase e clique rapidamente duas vezes em **Próxima fase**. | Uma entrada na Manutenção. Nenhuma fase é saltada. |
| Retomada | Após concluir uma fase, volte ao menu, feche e reabra o jogo. Clique em **Continuar**. | O menu mostra a primeira fase pendente. A fase abre do início e as memórias existentes permanecem. |
| Sequência e epílogo | Use **Próxima fase** nos resultados até chegar à Última Sessão. Conclua a projeção e clique em **Encerrar campanha**. | O epílogo é legível, o menu registra a campanha como concluída, **Continuar** fica desativado e a seleção de fases permanece disponível. |
| Apresentação | Confira o resultado nas resoluções 1280 × 720 e 1920 × 1080. | As ações são legíveis e clicáveis e o texto do resultado fica visível. |

A validação individual dos puzzles está planejada para a tarefa **2C.3**, começando pela Cabine.
