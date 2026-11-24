# Etapa 5 · Inventário e ferramentas

Entrega v1.88, em 23/11/2026. O inventário acompanha a campanha nas dez fases. A barra e o equipamento da lanterna são editáveis no Inspector.

| Comando | Ação |
|---|---|
| 1 a 5 | Selecionar um slot. Um slot vazio deixa Lia de mãos vazias. |
| 0 | Guardar a ferramenta atual. |
| F | Ligar ou desligar o feixe quando a lanterna está equipada. |
| E | Coletar a lanterna na bancada do posto de vigia no Passado. |

O primeiro slot é reservado à lanterna. Os quatro restantes comportam ferramentas opcionais cadastradas no prefab `Jogador`. A coleta equipa o item. Se os slots de uso geral estiverem cheios, uma coleta opcional falha e a lanterna ainda cabe no primeiro slot. O roteiro de produção usa a lanterna como primeiro item.

O conteúdo e a seleção são gravados ao coletar, equipar ou guardar. Um inventário carregado com a lanterna selecionada inicia a cena com o feixe ligado. Guardar apaga o feixe e esconde o modelo. Repetir a fase conserva o inventário e reinicia o puzzle. Se o registro do Corredor veio de uma versão anterior, Lia recebe a lanterna guardada. Confirmar **Novo Jogo** limpa o inventário junto com a campanha.

## Testes executados

- Os 100 scripts do jogo compilaram para Editor e Player com as referências da versão Unity do projeto.
- Em ensaios isolados, passaram 30 casos do inventário, 29 do Corredor, 36 da Cabine, 11 de reposição do carrinho, 12 da gaveta e 53.367 asserções da campanha. Os casos novos cobriram lotação da barra, espaço para a ferramenta obrigatória, seleção, comandos durante pausa e leitura, atualização do HUD, dados antigos, dados inválidos e reinício da campanha.
- A inspeção conferiu as sete ações do Input System, os cinco slots no prefab e as referências nas dez cenas. O feixe, o modelo em mãos e a coleta de bancada foram comparados com a versão anterior.

## Roteiro no Play Mode

1. Abra `Assets/TheLastSection/Scenes/CorredorServico.unity` e inicie o Play Mode. Feche a abertura. Verifique a barra abaixo da mira. Num perfil que ainda não concluiu o Corredor nem coletou a lanterna, mude para o Passado, encontre o **Posto de vigia** e colete na bancada com **E**. No perfil antigo que concluiu o Corredor, equipe a lanterna migrada com **1**.
2. Volte ao Presente. Use **0** e confira que a lanterna e o feixe somem. Tente **F** com as mãos vazias. Use **1** para equipar e **F** para desligar. Confira que as marcas só são registradas quando iluminadas, com o feixe ligado e **E** na ordem do objetivo.
3. Pause com **Esc** e pressione os atalhos. Ao retomar, os atalhos da pausa devem ter sido ignorados. Confira a legibilidade da barra em 720p e 1080p.
4. Registre as três marcas, atravesse a grade e leia o registro. Avance para a **Sala 2** e confira a lanterna no primeiro slot. Ao reabrir o projeto ou repetir o Corredor, confira se a seleção persiste, a bancada evita duplicação e as marcas recomeçam em **0/3**.

O Play Mode, a aparência da barra e o feixe no modo Econômico ainda aguardam conferência. Para validar **Novo Jogo** manualmente, use um perfil de teste, pois a confirmação apaga a campanha ativa.
