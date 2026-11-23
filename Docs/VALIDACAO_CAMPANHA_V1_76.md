# Validação da campanha para apresentação

**Base v1.76 · commit `e3c6bf2` · Unity 6000.6.6f1.** A inspeção e os testes isolados passaram em 19/11/2026. Em 23/11/2026, o jogador abriu a Cabine no projeto principal e relatou um bloqueio ao empurrar o carrinho. A v1.76.1 aplica um material de baixo atrito. O reteste da placa e o restante da campanha estão pendentes. [Roteiro do carrinho](VALIDACAO_2A.md#retorno-da-cabine-em-v1761)

## Verificações realizadas

| Verificação | Resultado |
|---|---|
| Cenas e montagem | Conferidos 6.317 objetos do menu e das dez fases. A ordem do perfil de build corresponde à campanha e os IDs referenciados localmente estão presentes. |
| Navegação | Conferidos os vínculos de **Novo Jogo**, **Continuar**, seleção, **Próxima fase**, repetição e retorno. A simulação cobriu a campanha completa e 1.024 combinações de progresso. |
| Mecânicas | 95 scripts compilaram para Player e Editor. Passaram 367 verificações específicas das dez fases e 53.367 asserções da campanha com APIs substitutas. |
| Persistência | Dois processos registraram e recuperaram o progresso de um arquivo JSON isolado. A gravação nativa da Unity ainda precisa ser confirmada. |
| Gráficos | Conferidos os vínculos do projetor com a câmera nas dez fases e o efeito monocromático nos dois renderers. A leitura visual continua pendente. |

A execução automatizada do Editor em lote foi bloqueada na tentativa anterior após erro de licenciamento. A revisão automática apontou o risco de envio de identificadores a um serviço externo. Em jogo ainda faltam a importação, os controles, as colisões físicas, a renderização e o PlayerPrefs nativo.

## Abrir a cópia de teste

No **Unity Hub**, escolha **Adicionar → Adicionar projeto do disco** e selecione a pasta abaixo. Essa cópia usa o Product Name **The Last Section QA v1.76** para separar as preferências e o progresso. Ela foi extraída da tag v1.76, recebeu o ajuste do carrinho da v1.76.1 e usa os renderers versionados.

```text
C:/Users/Igore/AppData/Local/Temp/TLS-audit-20261116/Apresentacao-v1.76/TheLastSection-QA
```

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity` e clique em **Play**. Na cópia de teste, confira se **Continuar** indica a Cabine, entre em **Novo Jogo** e confirme. A confirmação reinicia a campanha do perfil aberto.

## Registro do Play Mode

A cópia de teste inclui um registrador do Editor que grava `Logs/Campaign-*.log` no próprio projeto de teste. Pressionar **Play** inicia o registro da cena inicial, das transições, do total de fases concluídas e dos erros. Ao parar o Play Mode, o arquivo registra o estado final e a contagem de erros. O registrador não altera os saves.

O registrador compilou com as referências da Unity e passou no teste com APIs substitutas. O registro real será gerado na primeira execução da cópia na Unity. Anote junto ao registro os problemas de aparência, áudio ou colisão que observar.

## Passagem contínua

Use **Próxima fase** em cada resultado até **A Última Sessão**. Confira o HUD e a leitura das pistas durante as trocas de época. Marque cada fase depois de obter a recompensa e chegar ao destino.

| Fase | Caminho e verificação principal | Play Mode |
|---|---|---|
| 1 · Cabine | Leia o ingresso. Corra, pule e agache. No Passado, leia o programa e recolha a chave e o fragmento. Volte ao Presente, abra a porta técnica e empurre o carrinho para a placa. A grade sobe e o tempo começa. Use **Estrela → Círculo → Lua**, recolha o fragmento final e atravesse a saída. [Detalhes](VALIDACAO_2C3_CABINE.md) | ☐ |
| 2 · Bilheteria | Leia o canhoto no Presente e o mapa no Passado. Volte e abra a gaveta central para ler o registro. [Detalhes](VALIDACAO_2C3_BILHETERIA.md) | ☐ |
| 3 · Manutenção | No Passado, pegue o módulo e leia o diagrama. Instale o módulo no Presente, selecione **Cabine → Corredor** e teste. Aguarde o registro. [Detalhes](VALIDACAO_2C3_MANUTENCAO.md) | ☐ |
| 4 · Depósito | Leia o mapa no Passado, encaixe as duas caixas pelo símbolo e volte ao Presente para atravessar e ler a etiqueta. [Detalhes](VALIDACAO_2C3_DEPOSITO.md) | ☐ |
| 5 · Corredor de Serviço | Pegue a lanterna no Passado. No Presente, revele e confirme as marcas na ordem **esquerda → direita → esquerda**. Espere a grade subir e leia o registro. [Detalhes](VALIDACAO_2C3_CORREDOR.md) | ☐ |
| 6 · Sala 2 | Leia a ficha de Helena no Passado. No Presente, projete o **fotograma 17** com a lente de **50 mm** e recolha o registro revelado. [Detalhes](VALIDACAO_2C3_SALA2.md) | ☐ |
| 7 · Saguão | Compare o relatório do Presente com o relato de Marta no Passado. Selecione **Outro filme entrou no lugar dos depoimentos** na mesa. [Detalhes](VALIDACAO_2C3_SAGUAO.md) | ☐ |
| 8 · Administração | Reúna as três fontes. No quadro, use **Ordem de recolhimento → Controle da rede → Relatório de encerramento**. Aguarde a gaveta abrir antes de ler a cópia. [Detalhes](VALIDACAO_2C3_ADMINISTRACAO.md) | ☐ |
| 9 · Arquivo Fechado | Leia a ficha no Passado e monte **Triângulo → Círculo → Barra**. Use o leitor no Presente, espere a tampa e recolha o rolo B. [Detalhes](VALIDACAO_2C3_ARQUIVO.md) | ☐ |
| 10 · A Última Sessão | Pegue o rolo A e alinhe o projetor no Passado. No Presente, instale A à esquerda e B à direita. Exiba os quatro depoimentos e use **Encerrar campanha**. No menu, verifique **Campanha concluída** e **Memórias 10/10**. [Detalhes](VALIDACAO_4C_ULTIMA_SESSAO.md) | ☐ |

## Retomada e pontos de risco

Estes casos ficam pendentes até a verificação na Unity.

- [ ] **Retomada.** Depois do Corredor de Serviço, volte ao menu pelo resultado. Pare e reinicie o Play Mode em **MenuPrincipal**. **Continuar** deve abrir a Sala 2 do início, com cinco memórias preservadas. Prossiga com a mesma campanha.
- [ ] **Pausa e controles.** Teste **Esc** durante a exibição final. Ao retomar, o depoimento e a legenda voltam do mesmo ponto. Confira **WASD**, mouse, **E**, **J** e **F** nos locais em que se aplicam.
- [ ] **Repetição.** Depois do final, abra novamente a Cabine pelo seletor. Deixe o cronômetro expirar e confira que a derrota permite repetir ou retornar. Jogue novamente, confirme o estado inicial e confira se as memórias anteriores continuam no menu.
- [ ] **Reinício da campanha.** Na cópia de teste, cancele **Novo Jogo** uma vez com o final salvo. O estado concluído deve permanecer. Depois, confirme o reinício e confira a primeira fase, memórias limpas e preferências mantidas.
- [ ] **Legibilidade.** Compare 1920 × 1080 e 1280 × 720. Na Cabine, no Corredor e na fase final, confira os modos **Padrão** e **Econômico**, com e sem efeitos opcionais. O Passado deve continuar em preto e branco e os símbolos devem permanecer legíveis.
- [ ] **Console.** Em caso de bloqueio, registre fase, época, ação, resultado e o primeiro erro relacionado, se houver. Guarde o texto ou uma captura do Console com o contexto da ação.

A [validação de avanço](VALIDACAO_2C2.md) detalha o teste de clique duplicado e a [validação de progresso](VALIDACAO_2C1.md) detalha o comportamento de saves existentes.
