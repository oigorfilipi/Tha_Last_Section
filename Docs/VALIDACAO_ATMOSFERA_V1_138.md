# The Last Section · Iluminação, terror e efeitos v1.138

Cada fase ganhou um prefab editável de atmosfera. No Passado, as luzes de preenchimento vinculadas ao prefab também reduzem de intensidade. No Presente, uma luz localizada ajuda a ler a rota. No Passado, o conjunto usa tons neutros e áreas de penumbra entre as fontes de luz. O prefab só acrescenta componentes visuais. A geometria, as rotas, os colisores e a ordem da campanha foram preservados.

## Luz por ação

- **Projetor temporal.** O relé reage quando a troca é aceita e volta ao repouso em 0,78 s. O efeito usa um Animator e dois clipes editáveis.
- **Cabine, Bilheteria, Manutenção, Administração e Arquivo Fechado.** Uma luz de tarefa acompanha a disponibilidade do compartimento, do registro, da energia ou do rolo. A visibilidade do objeto original aciona a luz. A regra de interação continua no próprio puzzle.
- **Bomboniere.** A pipoqueira e o dispensador acendem durante os clipes de abertura, fechamento ou acionamento. Os eventos de som continuam nos mesmos clipes.
- **Sala 2 e A Última Sessão.** A iluminação próxima à tela continua vinculada à opacidade do fotograma. A luz acompanha a entrada da imagem, o retorno entre épocas na Sala 2 e a pausa. [Luz da projeção](VALIDACAO_ATMOSFERA_V1_131.md)

## Penumbra e efeitos

| Área | Tratamento |
|---|---|
| Manutenção e Depósito | Luz de percurso nas áreas de trabalho. No Passado, uma queda de tensão gradual deixa as silhuetas dos equipamentos em destaque. |
| Corredor de Serviço | Luz de emergência na curva. A lanterna é exigida para revelar e registrar as marcas. O feixe usa sombras no Padrão. A qualidade Econômica usa a verificação de cone e obstáculo para manter a mesma regra. |
| Arquivo Fechado | Luz de percurso junto às matrizes, fumaça suspensa no Passado e sinal de leitura próximo ao rolo B. |
| Demais capítulos | Poeira na área iluminada e contraste por época nos pontos de passagem, consulta e projeção. |

A queda de tensão leva 8,4 s por ciclo e mantém uma intensidade mínima. A tensão vem da visão parcial, da fumaça e dos mecanismos do próprio cinema. Os emissores compartilham três prefabs. A opção de pós-processamento permite desligar as partículas em jogo. O preset Econômica usa metade do limite de partículas de cada emissor.

Abra os prefabs em `Assets/TheLastSection/Atmosphere/Cenas`. Os objetos de cada época guardam cor, posição, abertura e alcance das luzes e os emissores. As curvas do relé e da emergência podem ser vistas na janela **Animation**. [Registro de recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-à-iluminação-v1138)


## Validação no Editor e no Windows

A Unity 6000.6.6f1 abriu as onze cenas da compilação com zero scripts ausentes. Duas passagens automatizadas em Play Mode completaram 10/10 memórias. A primeira usou Padrão sem dicas e a segunda, Econômica com dicas. Um terceiro processo reabriu o perfil com as dez fases liberadas e as dez memórias preservadas. O ensaio usa os componentes e comandos reais do jogo, com posicionamento do jogador entre algumas estações do percurso.

A compilação Windows isolada testou a troca efetiva de época, o relé, o acionamento das partículas e os cinco sinais de disponibilidade em cada preset. Também conferiu a coleta e o feixe da lanterna e as luzes da pipoqueira e do dispensador. Os ensaios separados repetiram derrota, reinício, vitória, avanço, reabertura, cancelamento na pausa e o retorno ao menu com progresso preservado.

| Amostra Windows | Padrão | Econômica |
|---|---:|---:|
| Combinações registradas | 20 | 20 |
| P95 entre as combinações | 4,64 a 15,87 ms | 2,29 a 19,09 ms |
| Maior P95 observado | Saguão no Presente | Sala 2 no Passado |
| Imagens do Passado sem pixels com diferença superior a 9 entre canais RGB | 10 de 10 | 10 de 10 |
| Sinais de equipamento conferidos | 5 de 5 | 5 de 5 |

As medições usam Direct3D 11 na Intel Iris Xe, a 1280 × 720. Cada combinação registra o intervalo entre 90 quadros em um enquadramento fixo. O P95 é o tempo abaixo do qual ficaram 95% dos intervalos amostrados. Na escala de luminância de 0 a 255, o P90 das capturas do Corredor sem lanterna ficou entre 31 e 36. O piso, as paredes e a grade aparecem no enquadramento escuro. A marca da rota só fica disponível no cone da lanterna com visão livre.

## Capturas da compilação

| Cena | Presente | Passado |
|---|---|---|
| Manutenção · Padrão | ![Bancada e circuito da Manutenção no Presente](Atmosfera138-Manutencao-Padrao-Present.png) | ![Bancada e circuito da Manutenção no Passado](Atmosfera138-Manutencao-Padrao-Past.png) |
| Corredor de Serviço · Padrão | ![Rota do Corredor no Presente](Atmosfera138-CorredorServico-Padrao-Present.png) | ![Grade e fumaça do Corredor no Passado](Atmosfera138-CorredorServico-Padrao-Past.png) |

| Arquivo Fechado · Econômica | Sala 2 · Padrão |
|---|---|
| ![Arquivo Fechado no Passado](Atmosfera138-ArquivoFechado-Economica-Past.png) | ![Sala 2 no Passado](Atmosfera138-Sala2-Padrao-Past.png) |

O equilíbrio de tensão percebida, dificuldade e conforto visual com jogadores fica no ensaio presencial do polimento. [Pendências do projeto](STATUS.md#quanto-falta-na-reestruturação)

## Pacotes locais

- `Builds/TheLastSection-v1.138-Windows.zip` contém o jogo com a identidade InFyx e a versão 1.0 nas propriedades do produto. Extraia o ZIP e abra **The Last Section.exe**.
- `Builds/TheLastSection-v1.138-Ensaio-Windows.zip` contém **Abrir ensaio.cmd**, que abre o menu com acesso aos dez capítulos em perfil separado.
- `Builds/TheLastSection-v1.138-Fonte.zip` contém as cenas editáveis, configurações, fontes Blender e documentação do projeto local.

Cada entrada dos dois ZIPs Windows foi comparada por SHA-256 com o arquivo distribuído e com a saída da compilação. O atalho do ensaio foi incluído no pacote e usa o perfil isolado.

| Pacote | Arquivos | Bytes | SHA-256 |
|---|---:|---:|---|
| `TheLastSection-v1.138-Windows.zip` | 226 | 58385878 | `49c4e5deaf3f859c2e0d24c749e8db082e66cf30ffbb16f726ed76258a2b9473` |
| `TheLastSection-v1.138-Ensaio-Windows.zip` | 227 | 58411083 | `30173b9b2e61671d1d57a21e2373042e27b7758b5c9b3c0c00189516e31977d0` |
