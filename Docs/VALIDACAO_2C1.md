# Progressão e salvamento — etapa 2C.1

Entrega v1.42, retomada em 17/11/2026 após desconexão do ambiente. As alterações em código, versão e texto do menu foram recuperadas e conferidas. A compilação isolada para Editor e Player passou com 93 scripts próprios e 349 referências da instalação Unity.

## Correção e comportamento do jogo

Na versão anterior, cada botão de fase verificava somente o registro da fase imediatamente anterior. Um conjunto de teste com apenas `TheLastSection.Corredor.Record = 1` liberava Sala 2 mesmo com a Cabine pendente. Continuar, por sua vez, abria a Cabine. O teste com esse estado reproduziu a divergência no código anterior.

`CampaignProgress.FirstIncompletePhase` agora consulta as dez conclusões na ordem narrativa. `IsPhaseUnlocked` permite selecionar as fases anteriores e a primeira fase pendente. Os botões e os métodos de abertura em `SceneFlow` usam essa mesma regra. Os registros já existentes continuam armazenados, inclusive quando há uma lacuna anterior na sequência.

Continuar mostra o nome do destino e **“Do início da fase”**. As conclusões e as memórias são gravadas ao vencer a Cabine ou recuperar o registro de cada fase. A ficha opcional da Cabine é cumulativa: uma vitória posterior sem a ficha conserva a descoberta anterior. Ao completar as dez fases, Continuar fica desativado e a seleção de fases permite repetir a campanha.

Nesta entrega, o salvamento por conclusão continua sendo o contrato vigente. Abandonar uma tentativa deixa a fase disponível para recomeçar, com posição, época, itens e puzzle no estado inicial. Checkpoints intermediários serão reavaliados após definir a duração dos mapas ampliados, conforme P-003 em DECISOES.

Novo Jogo solicita confirmação. Cancelar conserva a campanha. Confirmar remove as dez chaves da campanha e inicia a Cabine. As preferências de resolução, modo de exibição, qualidade, pós-processamento e volumes permanecem guardadas.

## Verificações concluídas

Os testes de lógica executaram os arquivos C# de progresso, SceneFlow, NewGameMenu e MemoryArchive com substitutos de PlayerPrefs, UI e carregamento de cena. Os dados de teste foram mantidos em memória e em um JSON temporário, sem ler ou alterar o armazenamento pessoal da Unity.

| Caso | Resultado observado |
|---|---|
| Progresso fora de ordem na implementação anterior | A seleção de Sala 2 foi liberada com a Cabine ainda pendente. O teste falhou na condição de acesso esperada. |
| 1.024 combinações das dez conclusões após a correção | Botões, métodos de abertura e destino de Continuar respeitaram a primeira pendência. Campanha completa desativou Continuar. |
| Repetir as dez recompensas | Os registros permaneceram iguais e não houve nova solicitação de gravação para uma recompensa já salva. |
| Ficha opcional da Cabine | Vitória com ficha acrescentou o registro. Vitória posterior sem ficha preservou o registro. |
| Reabrir Memórias | As dez páginas foram reconstruídas sem duplicação e a navegação respeitou a última página. |
| Cancelar Novo Jogo | Progresso preservado. Confirmar fora da caixa aberta não alterou a campanha. |
| Confirmar Novo Jogo repetidamente | As dez chaves da campanha foram removidas, oito valores externos à campanha foram preservados e ocorreu uma única solicitação de carregar a Cabine. |
| Fechar e abrir processos de teste | Cinco conclusões, a ficha opcional e preferências foram lidas de um JSON isolado por outro processo. Continuar apontou para Sala 2 e Memórias apresentou cinco páginas. |
| Compilação isolada | Editor e Player aprovados. |
| Estrutura da cena do menu | YAML lido com 390 objetos e IDs sem duplicação. A caixa do rótulo acomoda duas linhas entre os botões existentes. As 11 cenas de destino constam no perfil de build. |

O teste com JSON verifica a lógica contra um armazenamento substituto. A persistência nativa de PlayerPrefs, o carregamento real das cenas, o foco do menu e a apresentação do rótulo dependem da validação na Unity. Os recursos de save usam as mesmas dez chaves da base anterior.

Na retomada, foi iniciada uma cópia isolada da Unity 6000.6.6f1 para verificar o PlayerPrefs nativo e o menu em Play Mode. O log registrou `Timed-out after 60.00s, waiting for Licensing to initialize` e falha de inicialização após cerca de 75 s. A sessão foi encerrada aos 90 s sem atingir o teste. A renderização do menu e os casos abaixo permanecem pendentes.

## Roteiro de validação na Unity

Use a versão 6000.6.6f1 e uma cópia de teste com Product Name próprio para manter separado o progresso pessoal. Abra MenuPrincipal e entre em Play Mode.

| Caso | Procedimento | Resultado esperado |
|---|---|---|
| Campanha vazia | Abra Novo Jogo, confirme e volte ao menu. | Continuar indica Cabine e Do início da fase. As outras fases estão bloqueadas. Memórias está vazio. |
| Primeira conclusão | Conclua a Cabine e volte ao menu. Saia do jogo e reabra. | Memória da Cabine disponível, Bilheteria liberada e destino de Continuar definido como Bilheteria. |
| Abandono | Entre na Bilheteria, leia apenas parte das pistas e volte ao menu. Use Continuar. | Bilheteria recomeça com pistas pendentes. A conclusão da Cabine permanece salva. |
| Repetição | Repita uma fase concluída. Na Cabine, obtenha a ficha opcional e vença. Depois vença outra vez sem lê-la. | Continuar mantém o destino pendente. Memórias não duplica páginas e conserva a ficha já arquivada. |
| Cancelamento | Altere uma preferência e aplique. Abra Novo Jogo e cancele com o botão ou Esc. | Progresso e preferência continuam presentes. O foco volta a Novo Jogo. |
| Reinício da campanha | Confirme Novo Jogo. Volte ao menu, feche o jogo e reabra. | Cabine pendente, outras fases bloqueadas e Memórias vazio. Vídeo e áudio conservam as preferências aplicadas. |
| Campanha completa | Conclua as dez fases na cópia de teste e volte ao menu. Reabra o jogo. | Continuar desativado com Campanha concluída. Dez páginas em Memórias e fases disponíveis para repetição. |
| Leitura da interface | Confira o rótulo de Continuar em 1280×720, 1920×1080 e 3840×2160. | Nome da fase e aviso de início cabem entre os botões, com foco e cliques funcionando. |

## Arquivos da entrega

- `Assets/TheLastSection/Scripts/Cinema/CampaignProgress.cs`
- `Assets/TheLastSection/Scripts/UI/SceneFlow.cs`
- `Assets/TheLastSection/Scenes/MenuPrincipal.unity`
- `ProjectSettings/ProjectSettings.asset`
- `AGENTS.md`, `README.md`, os registros de `Docs/` e os três documentos de `Documentacao/`.

A próxima tarefa do Roadmap é **2C.2 — Avanço de fase**, após autorização do usuário.
