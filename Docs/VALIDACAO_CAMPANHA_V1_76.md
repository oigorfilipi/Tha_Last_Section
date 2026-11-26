# Validação da campanha para apresentação

**Unity 6000.6.6f1 · v1.76.1 · commit `9a1a227`.** Em 23/11/2026, o jogador confirmou que, após o ajuste, o carrinho da Cabine se moveu e acionou a abertura da grade. [Roteiro do carrinho](VALIDACAO_2A.md#retorno-da-cabine-em-v1761)

A campanha revisada foi testada novamente na versão 1.111.0. Consulte o [registro da etapa 8](VALIDACAO_8_PROGRESSAO_CAMPANHA.md).

## Sessão em Play Mode

No projeto principal, o Editor registrou a importação do material do carrinho e entrou em Play Mode. Na mesma sessão, `Logs/Editor.log` registrou **Bilheteria → Manutenção → Depósito → Corredor de Serviço → Sala 2 → Saguão → Administração → Arquivo Fechado → A Última Sessão → Menu Principal**. No trecho, a busca por exceções de referência, erros de compilação, erros de shader e falhas de carregamento de cena ficou sem ocorrências.

O jogador confirmou que viu o epílogo e voltou ao menu pelo encerramento. Após reabrir a Unity no projeto principal, abriu **Memórias** e conferiu **10/10**. Também deixou o tempo da Cabine chegar a zero e verificou que **Tentar novamente** devolveu o HUD a **03:00** e **0/2**.

## Verificações realizadas

| Verificação | Resultado |
|---|---|
| Cenas e montagem | Conferidos 6.317 objetos do menu e das dez fases. A ordem do perfil de build corresponde à campanha e os IDs referenciados localmente estão presentes. |
| Navegação | Conferidos os vínculos de **Novo Jogo**, **Continuar**, seleção, **Próxima fase**, repetição e retorno. A simulação cobriu a campanha completa e 1.024 combinações de progresso. |
| Mecânicas | 95 scripts compilaram para Player e Editor. Passaram 367 verificações específicas das dez fases e 53.367 asserções da campanha com APIs substitutas. |
| Persistência | No teste manual no Unity Editor, o jogador reabriu o projeto e encontrou **Memórias 10/10**. Dois processos no teste isolado também gravaram e recuperaram um arquivo JSON. |
| Derrota e reinício | O jogador confirmou que a Cabine reiniciou em **03:00** e **0/2** após o tempo zerar. |
| Animação | Inspeção das referências da Cabine confirmou **Porta técnica → PortaTecnica → AbrirPortaTecnica** e **Grade do corredor técnico → Grade → AbrirGrade**. Cada clipe tem três keyframes de posição em **Folha**. |
| Gráficos | Conferidos os vínculos do projetor com a câmera nas dez fases e o efeito monocromático nos dois renderers. A leitura visual continua pendente. |

Em uma tentativa anterior, o licenciamento falhou no Editor em lote, e a revisão automática bloqueou a continuação pelo risco de envio de identificadores a um serviço externo. O registro acima vem do teste manual no projeto principal.

## Abrir a cópia de teste

No **Unity Hub**, escolha **Adicionar → Adicionar projeto do disco** e selecione a pasta abaixo. Essa cópia usa o Product Name **The Last Section QA v1.76** para separar as preferências e o progresso. Ela foi extraída da tag v1.76, recebeu o ajuste do carrinho da v1.76.1 e usa os renderers versionados.

```text
C:/Users/Igore/AppData/Local/Temp/TLS-audit-20261116/Apresentacao-v1.76/TheLastSection-QA
```

Abra `Assets/TheLastSection/Scenes/MenuPrincipal.unity` e clique em **Play**. Na cópia de teste, confira se **Continuar** indica a Cabine, entre em **Novo Jogo** e confirme. A confirmação reinicia a campanha do perfil aberto.

## Ensaio curto de Novo Jogo e Continuar

1. Na cópia de teste, abra **Novo Jogo**, escolha **Cancelar** e confira o retorno ao menu. Abra de novo e confirme com **Reiniciar campanha**. A Cabine deve abrir com o placar em **0/2**.
2. Conclua a Cabine e escolha **Voltar ao menu** na tela de vitória. Confira uma memória da Cabine (página **1/1** em **Memórias**) e o destino **Bilheteria** com o aviso **Do início da fase**. Pare e reinicie o Play Mode com a cena **MenuPrincipal** aberta.
3. Escolha **Continuar**. A Bilheteria deve abrir do início. A cópia de teste registra em `Logs/Campaign-*.log` a entrada na Cabine com zero conclusões e a volta ao menu e entrada na Bilheteria com uma conclusão.

A inspeção conferiu os eventos gravados nos quatro botões e a saída da Cabine para o menu. Em dois processos, 19 verificações usaram esses eventos com substitutos da Unity e um arquivo JSON isolado. O ensaio simulado confirmou que cancelar conserva o progresso, confirmar abre a Cabine uma vez e mantém as preferências, e reabrir após a vitória preserva uma memória e abre a Bilheteria. Os arquivos do menu, da Cabine e da Bilheteria conferem entre o projeto principal e a cópia de teste. A execução desse percurso no Editor segue pendente.

## Registro do Play Mode

A cópia de teste inclui um registrador do Editor que grava `Logs/Campaign-*.log` no próprio projeto de teste. Pressionar **Play** inicia o registro da cena inicial, das transições, do total de fases concluídas e dos erros. Ao parar o Play Mode, o arquivo registra o estado final e a contagem de erros. O registrador não altera os saves.

O registrador compilou com as referências da Unity e passou no teste com APIs substitutas. O registro real será gerado na primeira execução da cópia na Unity. Anote junto ao registro os problemas de aparência, áudio ou colisão que observar.

## Passagem contínua

Em uma nova sessão, comece pelo **Menu Principal** e use **Próxima fase** para avançar. O registro abaixo resume a sessão observada. Use o caminho da fase para conferir os detalhes em um ensaio.

| Fase | Caminho e verificação principal | Play Mode |
|---|---|---|
| 1 · Cabine | Leia o ingresso. Corra, pule e agache. No Passado, leia o programa e recolha a chave e o fragmento. Volte ao Presente, abra a porta técnica e empurre o carrinho para a placa. A grade sobe e o tempo começa. Use **Estrela → Círculo → Lua**, recolha o fragmento final e atravesse a saída. [Detalhes](VALIDACAO_2C3_CABINE.md) | Carrinho e grade confirmados pelo jogador |
| 2 · Bilheteria | Leia o canhoto no Presente e o mapa no Passado. Volte e abra a gaveta central para ler o registro. [Detalhes](VALIDACAO_2C3_BILHETERIA.md) | Cena carregada no log |
| 3 · Manutenção | No Passado, pegue o módulo e leia o diagrama. Instale o módulo no Presente, selecione **Cabine → Corredor** e teste. Aguarde o registro. [Detalhes](VALIDACAO_2C3_MANUTENCAO.md) | Cena carregada no log |
| 4 · Depósito | Leia o mapa no Passado, encaixe as duas caixas pelo símbolo e volte ao Presente para atravessar e ler a etiqueta. [Detalhes](VALIDACAO_2C3_DEPOSITO.md) | Cena carregada no log |
| 5 · Corredor de Serviço | Pegue a lanterna no Passado. No Presente, revele e confirme as marcas na ordem **esquerda → direita → esquerda**. Espere a grade subir e leia o registro. [Detalhes](VALIDACAO_2C3_CORREDOR.md) | Cena carregada no log |
| 6 · Sala 2 | Leia a ficha de Helena no Passado. No Presente, projete o **fotograma 17** com a lente de **50 mm** e recolha o registro revelado. [Detalhes](VALIDACAO_2C3_SALA2.md) | Cena carregada no log |
| 7 · Saguão | Compare o relatório do Presente com o relato de Marta no Passado. Selecione **Outro filme entrou no lugar dos depoimentos** na mesa. [Detalhes](VALIDACAO_2C3_SAGUAO.md) | Cena carregada no log |
| 8 · Administração | Reúna as três fontes. No quadro, use **Ordem de recolhimento → Controle da rede → Relatório de encerramento**. Aguarde a gaveta abrir antes de ler a cópia. [Detalhes](VALIDACAO_2C3_ADMINISTRACAO.md) | Cena carregada no log |
| 9 · Arquivo Fechado | Leia a ficha no Passado e monte **Triângulo → Círculo → Barra**. Use o leitor no Presente, espere a tampa e recolha o rolo B. [Detalhes](VALIDACAO_2C3_ARQUIVO.md) | Cena carregada no log |
| 10 · A Última Sessão | Pegue o rolo A e alinhe o projetor no Passado. No Presente, instale A à esquerda e B à direita. Exiba os quatro depoimentos e use **Encerrar campanha**. No menu, verifique **Campanha concluída** e **Memórias 10/10**. [Detalhes](VALIDACAO_4C_ULTIMA_SESSAO.md) | Epílogo, encerramento e **Memórias 10/10** após reabrir confirmados pelo jogador |

## Ensaio de áudio e legibilidade na Cabine

A inspeção confirmou os três controles da **Mixagem** e a conexão de oito fontes. **Sala Vazia** entra em **Música**. A troca de rolo, os sons do jogador, as ambiências das duas épocas, as coletas, o painel e os resultados entram em **Efeitos sonoros**. O menu e a pausa alteram o mesmo mixer. Os 18 arquivos WAV contêm amostras PCM válidas, com sinal e sem amostras no limite digital. A trilha dura 12 s e as duas ambiências duram 8 s cada. A medição se refere aos arquivos de origem. A percepção da emenda e do balanço segue para a escuta.

Um cálculo de 52 posições e dimensões confirmou que os retângulos principais do menu, do HUD da Cabine e do painel de configurações ficam dentro da tela a 1280 × 720 e 1920 × 1080. Os presets **Padrão** e **Econômica** incluem o filtro do Passado no projeto principal e na cópia de teste. A conferência de enquadramento, contraste e texto renderizado segue para a aba Game.

| Verificação em Play Mode | O que conferir |
|---|---|
| Música e efeitos | Ao entrar na Cabine, ouça a trilha. Em **Esc → Configurações**, mantenha **Volume geral** e **Efeitos sonoros**, reduza **Música** a zero e use **Aplicar**. O projetor e os passos devem continuar audíveis. Depois restaure a música, reduza **Efeitos sonoros** a zero e aplique. A trilha deve continuar. Escute o efeito após restaurar os volumes e trocar de época em ambas as direções. |
| Legibilidade | Na aba **Game**, compare 1280 × 720 e 1920 × 1080. Confira o objetivo, o contador e a instrução do projetor. Em **Configurações**, alterne **Padrão** e **Econômica** com o pós-processamento desligado. Em ambas, a imagem do cenário deve continuar colorida no Presente e em preto e branco no Passado. |

## Retomada e pontos de risco

O roteiro abaixo reúne os casos que ainda precisam de conferência em jogo. [Roteiro presencial e rubrica](../Documentacao/Projeto.md#roteiro-da-apresentação-presencial)

- [ ] **Retomada.** Comece pelo [ensaio curto](#ensaio-curto-de-novo-jogo-e-continuar). Para uma segunda checagem, depois do Corredor de Serviço, volte ao menu pelo resultado. Pare e reinicie o Play Mode em **MenuPrincipal**. **Continuar** deve abrir a Sala 2 do início, com cinco memórias preservadas. Prossiga com a mesma campanha.
- [ ] **Pausa e controles.** Teste **Esc** durante a exibição final. Ao retomar, o depoimento e a legenda voltam do mesmo ponto. Confira **WASD**, mouse, **E**, **J** e **F** nos locais em que se aplicam.
- [x] **Derrota e reinício.** O jogador confirmou o reset do relógio para **03:00** e da pontuação para **0/2** na Cabine.
- [ ] **Estado físico no reinício.** Confira a posição e o bloqueio da porta, da grade e do carrinho ao repetir a Cabine após derrota e após vitória. Volte ao menu e confira se as dez memórias continuam disponíveis após a repetição.
- [ ] **Reinício da campanha.** Na cópia de teste, cancele **Novo Jogo** uma vez com o final salvo. O estado concluído deve permanecer. Depois, confirme o reinício e confira a primeira fase, memórias limpas e preferências mantidas.
- [ ] **Legibilidade.** Comece pelo [ensaio da Cabine](#ensaio-de-áudio-e-legibilidade-na-cabine). No Corredor e na fase final, confira os modos **Padrão** e **Econômica**, com e sem efeitos opcionais. O Passado deve continuar em preto e branco e os símbolos devem permanecer legíveis.
- [ ] **Apresentação.** Faça o ensaio pelo Menu Principal em um perfil de teste. Confira **Novo Jogo**, áudio e passos de demonstração no [roteiro presencial](../Documentacao/Projeto.md#roteiro-da-apresentação-presencial). Se houver build Windows para a entrega, abra o executável e repita a entrada na Cabine.

Em caso de bloqueio, registre fase, época, ação, resultado e o primeiro erro relacionado do Console, se houver.

A [validação de avanço](VALIDACAO_2C2.md) detalha o teste de clique duplicado e a [validação de progresso](VALIDACAO_2C1.md) detalha o comportamento de saves existentes.
