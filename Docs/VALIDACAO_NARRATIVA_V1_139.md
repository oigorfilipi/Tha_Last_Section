# The Last Section · Narrativa e cutscenes v1.139

A investigação começa com o ingresso guardado por Helena e termina quando as vozes registradas nas duas metades voltam à mesma tela. Os vestígios de cada fase deixam marcas do trabalho no cinema e ajudam a ligar as descobertas que Lia já faz durante a campanha.

## Abertura, passagens e desfecho

| Sequência | O que muda |
|---|---|
| Novo Jogo | A imagem começa em preto. Dois cartões apresentam o ingresso e a anotação de Helena. O som de troca do rolo antecede a revelação da Cabine. A câmera se aproxima do projetor e devolve a leitura do ingresso ao jogador. |
| Próxima fase | O botão de avanço escurece a cena em 0,36 s. O cartão de chegada da próxima fase apresenta o motivo de Lia estar ali. |
| Exibição final | A câmera se move entre as fileiras enquanto a tela apresenta Orlando, Marta, Inês e Helena. A primeira legenda recebe o tempo integral após o obturador abrir e a imagem se revelar. |
| Epílogo | A exibição e o atalho de pular chegam à mesma memória e à mesma conclusão. O texto final retoma o ingresso e o que Helena e Inês preservaram. |

Na abertura e na exibição final, **Enter** ou o botão de pular avança a sequência. **Esc** mantém a pausa disponível. Ao retomar, a câmera, as legendas e o áudio continuam no ponto da interrupção. **Continuar** abre o início da primeira fase incompleta. Na Cabine, abre diretamente a leitura do ingresso.

## Vestígios nas duas épocas

| Fase | Passado | Presente |
|---|---|---|
| Cabine | Caderno da projeção e o cuidado de Helena com o programa. | Aviso do acervo de programas e ingressos. |
| Bilheteria | Inês anota o procedimento de guardar o canhoto. | Identificação do arquivo depois do fechamento do guichê. |
| Manutenção | O quadro registra a abertura da passagem. | Aviso sobre o registro das ocorrências elétricas. |
| Depósito | Etiqueta e encaminhamento de latas em trânsito. | Identificação da triagem e do estoque. |
| Corredor de Serviço | O posto recomenda a lanterna na curva. | Uma placa contextualiza as marcas de ronda. |
| Sala 2 | O fotograma de conferência acompanha o retorno da lata. | O console permanece disponível para consulta dos fotogramas. |
| Saguão | O programa e os comentários passam pelo atendimento. | A exposição reúne o cartaz e os registros do público. |
| Administração | Uma orientação de protocolo liga a via assinada à instrução. | Uma placa distingue os dois tipos de documento. |
| Arquivo Fechado | Uma instrução diz como registrar partes separadas. | O aviso de acervo identifica a conservação de fichas e latas. |
| A Última Sessão | A cabine confere a ordem dos rolos e a abertura do quadro. | O auditório dá destino às duas metades recuperadas. |

Os vinte registros são legíveis ao se aproximar dos suportes no cenário. A troca aceita pelo projetor alterna o texto e a aparência. Os prefabs visuais ficam em `Assets/TheLastSection/Narrativa/Vestigios`.

## Edição no Unity

Abra a Cabine e selecione **Plano de entrada da Cabine** para ver a Timeline **O ingresso de Helena** em **Window → Sequencing → Timeline**. As faixas separam o fundo, os dois textos, o som e a câmera. Os cartões ficam sob **Cartões narrativos** no painel da abertura. As curvas de opacidade e o movimento podem ser ajustados pela Timeline e pela janela Animation. [Documentação oficial do Timeline](https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-core/com-unity-timeline)

Na cena **UltimaSessao**, selecione **Câmera da exibição** para abrir **Os depoimentos do Aurora**. Ajuste a duração ou a posição das chaves do clipe de câmera. O asset **CasoUltimaSessao** guarda a ordem dos depoimentos, imagens, legendas e tempos de leitura. O mesmo callback de conclusão atende a exibição integral e o botão de pular.

O prefab **Passagem de capítulo** contém a Timeline de fade usada pelos resultados das primeiras nove fases. As transições temporais continuam ligadas ao projetor. Os ajustes de narrativa preservam a ordem das fases e a planta existente. [Cópia de recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-à-narrativa-v1139)


## Ensaio Windows

As compilações abriram as onze cenas com zero erros. O ensaio Windows verificou os dois cartões e o movimento de câmera da abertura, a pausa e a retomada, e a devolução da Cabine em **03:00** e **0/2 fragmentos**. Foram conferidos vinte estados de fase e qualidade. Em cada estado, os ensaios confirmaram o registro ativo nas duas épocas e buscaram texto excedente. As vinte capturas de referência, a 1920 × 1080, incluem o Presente em Padrão e o Passado em Econômica de cada fase.

A exibição em Padrão conferiu os quatro depoimentos na ordem e a câmera em movimento. Em Econômica, o atalho levou ao mesmo epílogo. Cada caminho registrou a décima memória a partir das nove já preparadas no perfil de ensaio. A pausa congelou a Timeline e o áudio nos trechos cinematográficos.

## Capturas

| Primeiro cartão | Plano da Cabine |
|---|---|
| ![Primeiro cartão sobre o ingresso de Helena](Narrativa139-Abertura-1-Padrao.png) | ![Câmera da abertura junto ao projetor](Narrativa139-Plano-Cabine-Padrao.png) |

| Saguão no Presente | Saguão no Passado |
|---|---|
| ![Registro de exposição no Saguão](Narrativa139-Vestigio-Saguao-Padrao-Presente.png) | ![Aviso em preto e branco antes da sessão](Narrativa139-Vestigio-Saguao-Economica-Passado.png) |

| Depoimento de Marta | Epílogo após pular |
|---|---|
| ![Marta na tela de A Última Sessão](Narrativa139-Final-Marta.png) | ![Epílogo da campanha](Narrativa139-Epilogo-Economica.png) |

## Percurso completo em Play Mode

A Unity 6000.6.6f1 percorreu a campanha duas vezes, em Padrão sem dicas e em Econômica com dicas. Cada passagem cruzou as nove transições e terminou com **10/10 memórias**. O ensaio usa os comandos e componentes reais, com posicionamento do jogador entre algumas estações. A abertura passou pelos fluxos de assistir, pular e abandonar pelo menu de pausa. Um processo separado confirmou dez fases liberadas e 10/10 memórias. No Windows, outros ensaios conferiram derrota, repetição, vitória, reabertura e preservação da memória anterior ao abandonar a Bilheteria. A compreensão do enredo e o ritmo percebido com jogadores integram o polimento presencial. [Pendências do projeto](STATUS.md#quanto-falta-na-reestruturação)


## Pacotes locais

- `Builds/TheLastSection-v1.139-Windows.zip` traz o jogo. Extraia e abra **The Last Section.exe**.
- `Builds/TheLastSection-v1.139-Ensaio-Windows.zip` traz **Abrir ensaio.cmd**, com os dez capítulos liberados em um perfil separado.
- `Builds/TheLastSection-v1.139-Fonte.zip` traz as cenas, os prefabs e as Timelines editáveis. O projeto usa Unity 6000.6.6f1.

A verificação comparou por SHA-256 o conteúdo de cada entrada dos dois ZIPs Windows com os arquivos distribuídos.

| Pacote | Arquivos | Bytes | SHA-256 |
|---|---:|---:|---|
| `TheLastSection-v1.139-Windows.zip` | 227 | 58458848 | `0df0a9b14f091cf20c1e6d3ad09a5aa75b25774e976411dc464f4a11c6b61873` |
| `TheLastSection-v1.139-Ensaio-Windows.zip` | 228 | 58489159 | `285c32c5cd839fab43bab145f2a499e9f72dd6bf40e6a6f2d9100e6a230454d1` |
