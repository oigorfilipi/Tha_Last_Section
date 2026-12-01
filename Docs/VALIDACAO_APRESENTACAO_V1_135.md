# The Last Section · Ensaio Windows v1.135

O roteiro usa a Cabine para demonstrar as mecânicas, a física e uma fase completa. A auditoria registra a rubrica usada neste ensaio e a apresentação presencial em **03/12**. [Matriz acadêmica](AUDITORIA.md#8-checklist-acadêmico-e-escopo-obrigatório)

## Qual executável abrir

| Pacote local | Como abrir | Por onde começar |
|---|---|---|
| `Builds/TheLastSection-v1.135-Windows.zip` | Extraia o ZIP e abra **The Last Section.exe** | **Novo Jogo** para demonstrar a Cabine com uma tentativa nova. |
| `Builds/TheLastSection-v1.135-Ensaio-Windows.zip` | Extraia o ZIP e abra **Abrir ensaio.cmd** | **Selecionar fase** para acessar os dez capítulos. O atalho prepara somente o perfil separado de ensaio. |

O perfil do segundo pacote tem as memórias de campanha preparadas para liberar a seleção. Use **Selecionar fase → Cabine** para repetir a fase e preservar o acesso aos capítulos finais. Se você usar **Novo Jogo** no ensaio, reabra pelo atalho para recuperar os acessos. O ZIP de distribuição usa o progresso normal.

## Percurso da apresentação

1. No pacote do jogo, abra **Novo Jogo**. Mostre a confirmação, o plano de entrada e o ingresso. Enter pula o plano. Esc pausa e **Continuar** retoma.
2. Use **E** no projetor para acessar o Passado. Leia o programa, pegue a chave e atravesse a coleta do primeiro fragmento. Use **H** se precisar de ajuda ou **J** para rever a pista.
3. Volte ao Presente, destranque a porta, contorne o carrinho e empurre-o com o personagem. Mostre a abertura da grade e o momento em que começa a contagem de **03:00**.
4. Cruze a placa com o programa, opere o painel, recolha o segundo fragmento e saia com **2/2**. Use o botão do resultado para chegar à Bilheteria. Volte ao menu para mostrar **Memórias** ou **Conquistas**.
5. Para exibir a derrota, faça uma tentativa separada, leve o carrinho à placa e deixe o cronômetro expirar. **Tentar novamente** deve reabrir a Cabine em **03:00** e **0/2**. Se o tempo da apresentação for curto, deixe essa tentativa para perguntas.
6. Para mostrar outros sistemas, use o pacote de ensaio e abra **Corredor de Serviço** para pegar e equipar a lanterna ou **A Última Sessão** para demonstrar a montagem dos rolos e a projeção. [Pistas da Cabine](VALIDACAO_8_DICAS_CABINE.md) · [Pistas do capítulo final](VALIDACAO_8_DICAS_ULTIMA_SESSAO.md)

## Evidências para a rubrica

| Critério | O que mostrar ou conferir |
|---|---|
| AC-01 e AC-05 · Controle e colisão | Demonstre o deslocamento, a mira e uma parede bloqueando o caminho. O teste do empurrão exercita a cápsula e o carrinho. Faça a conferência final com o teclado e o mouse da apresentação. |
| AC-02, AC-03, AC-17 e AC-18 · Mecânica e desafios | Mostre o caminho até a chave por uma época, a passagem liberada pelo carrinho na outra e a relação entre as pistas e o painel. |
| AC-04 e AC-11 · Pontuação e HUD | Confira a passagem de 0/2 a 2/2 e a contagem a partir da placa. A primeira coleta deve pontuar uma única vez. |
| AC-06 e AC-07 · Triggers e Rigidbody | Mostre a placa respondendo ao peso do carrinho, os fragmentos e o volume de saída. |
| AC-08 e AC-15 · Prefabs e animação | Em `CinemaPrototipo`, selecione as instâncias do Fragmento de filme. Abra a janela **Animation** e mostre os keyframes de **AbrirPortaTecnica**. [Prefab de fragmento](../Assets/TheLastSection/Prefabs/Fragmento%20de%20filme.prefab) · [Clipe da porta](../Assets/TheLastSection/Animations/AbrirPortaTecnica.anim) |
| AC-09 e AC-10 · Cenas e botão | Mostre o botão **Novo Jogo**, a confirmação e a passagem do menu à Cabine. |
| AC-12, AC-19 e AC-20 · Resultado e reinício | Mostre uma vitória e o avanço, depois a derrota e a reposição. Registre também a nova tentativa escolhida a partir da vitória. |
| AC-13 e AC-14 · Trilha e efeitos | Com o som da sala ligado, ouça a trilha e acione o projetor duas vezes. Confira também porta, grade e os níveis de Ambiência. [Áudio](VALIDACAO_AUDIO_V1_130.md) |
| AC-16 · Leitura do percurso | Aproxime-se da placa e do programa e leia os dois a partir da rota. Confira o contraste no monitor da apresentação. |

Deixe o Editor aberto na Cabine e nas curvas de animação. O projeto-fonte, os arquivos `.meta`, o GDD e os créditos documentam a implementação. [GDD](../Documentacao/GDD.md) · [Documentação do projeto](../Documentacao/Projeto.md)


## O que passou no Windows

- **Cabine.** Novo Jogo abriu a confirmação. Cancelar retornou ao menu. A confirmação iniciou o plano e **Pular** abriu o ingresso. A pausa e a retomada foram exercitadas pelos comandos internos durante a leitura.
- **Puzzles e física.** A porta bloqueou sem chave. O teste alternou as épocas, leu o programa, coletou a chave e os fragmentos por gatilho, empurrou o carrinho com `CharacterController` e `Rigidbody` e iniciou o relógio pela placa. Uma ordem errada zerou o painel. A ordem deduzida do programa e da placa abriu o compartimento.
- **Resultado e retomada.** A derrota mostrou o cartão e **Tentar novamente** restaurou a tentativa em **03:00**, **0/2** e com o carrinho no ponto inicial. A vitória com **2/2** liberou a Bilheteria. Um segundo processo recuperou a ficha, a primeira memória e **Primeira memória**, e abriu a Bilheteria com **Continuar**.
- **Ensaio.** Um processo separado preparou as dez memórias e reabriu o menu com o perfil de apresentação. O executável distribuído também abriu o menu com os argumentos do atalho. A compilação de distribuição e a compilação de ensaio têm 11 cenas e zero erros.

O teste automatizado posicionou o personagem entre as estações, mirou com o raycast do jogo e acionou as interações e os botões programaticamente. O empurrão usou contatos reais de física. A expiração usou tempo acelerado. A conferência com teclado, mouse, som da sala e reinício após vitória continua no roteiro presencial. Os avisos do Player citam os passes URP de profundidade de campo gaussiana, bokeh e Panini.

## Desempenho em três cenas

Executável Windows x64 em Direct3D 11, Intel Core i7-1165G7, Intel Iris Xe, 16.167 MB de RAM detectada. Medições em janela, com pós-processamento habilitado nas configurações, sincronização vertical desligada e sem limite de quadros. Cada caso teve pelo menos 80 quadros de aquecimento e 150 amostras de tempo de quadro. Os enquadramentos são a Cabine no Presente, o Corredor no Presente com a lanterna ligada e o primeiro fotograma de A Última Sessão com a projeção visível. O fotograma é mantido durante a coleta para repetir o enquadramento.

P50 é a mediana. P95 é o valor dentro do qual ficaram 95% dos tempos de quadro por caso. CPU representa a mediana da thread principal informada pela Unity. A memória é o total alocado rastreado pela Unity, em MiB. Foram coletadas 150 amostras de CPU por caso e de 93 a 150 amostras válidas de GPU.

| Cena | Resolução | Qualidade | P50 (ms) | P95 (ms) | CPU (ms) | GPU (ms) | Memória (MiB) |
|---|---|---|---:|---:|---:|---:|---:|
| Cabine | 1280 × 720 | Padrão | 5,06 | 6,16 | 3,04 | 4,75 | 288,8 |
| Cabine | 1280 × 720 | Econômica | 2,77 | 3,75 | 2,33 | 1,23 | 286,6 |
| Corredor | 1280 × 720 | Padrão | 4,40 | 5,75 | 3,52 | 3,71 | 292,2 |
| Corredor | 1280 × 720 | Econômica | 2,10 | 2,99 | 1,98 | 0,92 | 287,9 |
| A Última Sessão | 1280 × 720 | Padrão | 4,62 | 5,48 | 2,35 | 4,34 | 301,0 |
| A Última Sessão | 1280 × 720 | Econômica | 1,85 | 2,42 | 1,65 | 1,06 | 297,4 |
| Cabine | 1920 × 1080 | Padrão | 11,71 | 13,46 | 4,75 | 11,18 | 300,4 |
| Cabine | 1920 × 1080 | Econômica | 2,99 | 3,83 | 2,51 | 2,39 | 299,6 |
| Corredor | 1920 × 1080 | Padrão | 9,33 | 10,69 | 3,63 | 8,96 | 305,1 |
| Corredor | 1920 × 1080 | Econômica | 2,82 | 3,88 | 2,40 | 1,98 | 301,0 |
| A Última Sessão | 1920 × 1080 | Padrão | 10,58 | 11,81 | 3,33 | 10,22 | 304,3 |
| A Última Sessão | 1920 × 1080 | Econômica | 2,73 | 3,70 | 1,99 | 2,35 | 301,1 |

Todos os quadros da amostra ficaram em até 16,667 ms. Na Cabine em 1080p, o P95 baixou de **13,46 ms** em Padrão para **3,83 ms** em Econômica. Para a apresentação, **Padrão em 720p** teve P95 de até 6,16 ms nesta máquina. Reconfira no computador da sala. A coleta mede enquadramentos fixos em três cenas e exclui a transição de carregamento.

No executável do ensaio, as opções `-tls-v2-cabine`, `-tls-v2-reabertura` e `-tls-v2-perfil` reproduzem a sequência de testes. A primeira reinicia a campanha do perfil de ensaio. Rode as duas primeiras nessa ordem para verificar a persistência entre processos. Use `-logFile` para guardar os marcadores `APRESENTACAO135_`. O atalho de apresentação usa `-tls-v2-demonstrar` para preparar os acessos.

## Integridade dos pacotes

Os arquivos de distribuição foram conferidos contra a compilação e o conteúdo dos dois ZIPs por SHA-256. O pacote do jogo usa o nome de produto **The Last Section**. O de ensaio usa **TLS Apresentacao 135 Teste Isolado**. Os comandos de teste e preparação do perfil pertencem ao executável de ensaio.

| Pacote | Arquivos | Bytes | SHA-256 |
|---|---:|---:|---|
| Jogo | 225 | 58.307.644 | `dcc9fbbe7e82195d30e0bb82f48b28de2ec3888e0a0883519555c7152d7aaf2d` |
| Ensaio | 226 | 58.318.540 | `e3da14a12560ca54ed7685db07401379030ebec0f55c6c86341b240c5f868ef1` |

A compilação partiu do estado local, incluindo os dois renderizadores e o material `Pele quente.mat` que já tinham edições do usuário. Essas três edições estão na cópia de recuperação e seguem como mudanças locais no Git. [Cópia anterior à v1.135](BACKUP_E_RECUPERACAO.md#cópia-anterior-ao-ensaio-windows-v1135)

[Status e percentuais](STATUS.md#quanto-falta-na-reestruturação)
