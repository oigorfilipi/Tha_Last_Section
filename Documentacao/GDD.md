# The Last Section

![Logo de The Last Section criada por Igor Filipi](../Assets/Logos/Logo%20do%20Jogo.png)

**Game Design Document**
Projeto de Jogos Digitais II · UNITRI · Entrega V2
Versão do projeto v1.147 · 03/12/2026
Equipe InFyx

## Identidade da edição oficial

| Campo | Definição |
|---|---|
| Título | The Last Section |
| Equipe | InFyx |
| Disciplina | Jogos Digitais II, UNITRI |
| Edição | Entrega Windows x64, v1.147 |
| Engine | Unity 6000.6.6f1, Universal Render Pipeline 17.6.0 e C# |
| Gênero | Exploração em primeira pessoa, investigação e quebra-cabeças de terror psicológico |
| Idioma e entrada | Português brasileiro, teclado e mouse |
| Estrutura | Dez capítulos lineares em cenas próprias, introdução e encerramento puláveis |
| Jogador pretendido | Pessoas que gostam de leitura ambiental, dedução, suspense e desafios físicos leves |
| Duração | Depende de exploração, leitura, uso de dicas e repetição. O limite medido da Cabine é de 180 segundos após a placa. |

## Conceito e público

The Last Section é um jogo 3D de exploração e quebra-cabeças em primeira pessoa para Windows. Lia entra no Cine Aurora com um ingresso deixado por Helena, sua mãe. Um projetor permite visitar o cinema em duas épocas. Para descobrir o que foi retirado da última sessão, Lia precisa comparar objetos, ler documentos, mover peças e abrir rotas entre ambientes que mudam com o tempo.

O jogo se destina a quem gosta de investigação ambiental, terror psicológico e puzzles baseados em observação. A tensão vem da iluminação, dos ruídos do prédio, das mudanças de circulação e do conteúdo das pistas. O desafio é interpretar o espaço e os registros. O projeto usa teclado e mouse.

| Elemento | Definição |
|---|---|
| Fantasia de jogador | Reconstruir a última sessão ao percorrer os bastidores de um cinema que existe em dois tempos. |
| Objetivo da campanha | Recuperar dez memórias, reunir os rolos e projetar o material original em A Última Sessão. |
| Verbos | Explorar, mirar, interagir, alternar a época, empurrar, comparar, recolher e projetar. |
| Estrutura | Menu e dez capítulos sequenciais. O menu permite retomar o próximo capítulo ou repetir um disponível. |
| Condição de vitória da Cabine | Dois fragmentos, projeção restaurada e chegada à saída. |
| Condição de derrota da Cabine | O relógio chega a zero após a ativação da placa. |
| Desafios posteriores | Cada capítulo tem sua condição de conclusão. Erros de ordem, código ou hipótese permitem nova tentativa no mecanismo. |
| Pontuação visível | Fragmentos 0/2 na Cabine, marcadores de objetivo nos capítulos e Memórias 0/10 na campanha. |
| Conteúdo opcional | Oito NPCs conversáveis, 21 ações opcionais, 12 itens de Coleção e 14 conquistas. |

## Princípios de design

**As duas épocas mudam decisões.** A chave existe no Passado, mas abre a porta técnica no Presente. As caixas do Depósito podem preparar um caminho que só passa a existir quando a época muda. O projetor verifica a cápsula de Lia no destino e mantém a época atual se uma parede ou objeto ocupar o espaço. Essa regra incentiva a observar o ponto de travessia.

**Toda conclusão tem evidência.** Pistas de programa, mapa, horários, símbolos e fontes convergem no mecanismo de resposta. A confirmação aparece no mundo por luz, som, animação ou abertura física. O HUD mostra a tarefa atual e contabiliza o resultado real. Na Administração, ordenar fontes e formular a conclusão são decisões distintas.

**A exploração tem camadas.** A rota principal oferece o necessário para continuar. Um quadro no corredor, uma conversa ou um documento opcional explica como o cinema operava. A coleção aproveita esses desvios. O anel da Sala 2 exige que o feixe da lanterna alcance a peça. O compartimento do Depósito usa um código deixado no Presente.

**O terror vem da situação.** O edifício vazio, a penumbra, a interrupção da projeção e a repetição de um local alterado criam tensão. O jogador recebe espaço para observar após a primeira fase cronometrada. A revelação final vem da montagem dos registros.

## Core loop e fluxos

### Ação, feedback e progresso

```mermaid
flowchart LR
    A[Explorar e localizar pistas] --> B[Comparar épocas e formular hipótese]
    B --> C[Interagir, testar a ordem ou deslocar o objeto]
    C --> D{Condição atendida?}
    D -- Sim --> E[Animação, som e novo acesso]
    E --> F[Recuperar memória ou abrir novo desafio]
    F --> A
    D -- Ainda não --> G[Observar a recusa e consultar a pista]
    G --> B
```

No Depósito, o jogador interpreta a ligação entre carga, símbolo e vaga, empurra a caixa no Passado e verifica se o caminho abre no Presente. Na Administração, o mesmo ciclo opera com documentos: ler, comparar horários, testar uma sequência e sustentar uma conclusão. No Corredor, a lanterna pode tornar uma interação disponível, ao mesmo tempo que indica uma rota espacial.

### Fluxo de jogo

```mermaid
flowchart TD
    M[Menu Principal] --> N{Escolha}
    N -->|Novo Jogo| C[Confirmar, abrir a tomada inicial e ler o ingresso]
    N -->|Continuar| F[Capítulo pendente ou escolhido]
    N -->|Selecionar fase| F
    C --> A[Explorar a Cabine]
    F --> G[Explorar o capítulo escolhido]
    A --> P[Carrinho aciona placa e inicia 03:00]
    P -->|Chega a zero| D[Derrota e nova tentativa]
    D --> A
    P -->|Objetivos e saída| V[Vitória e memória da Cabine]
    V --> B[Bilheteria e capítulos seguintes]
    G --> B
    B --> L[Montar e projetar os rolos em A Última Sessão]
    L --> E[Epílogo e encerramento da campanha]
    E --> M
```

### Fluxo da campanha e da história

```mermaid
flowchart LR
    C[Cabine] --> B[Bilheteria] --> M[Manutenção] --> D[Depósito] --> R[Corredor de Serviço]
    R --> S[Sala 2] --> L[Saguão] --> A[Administração] --> Q[Arquivo Fechado] --> U[A Última Sessão]
```

## Controles

| Entrada | Ação |
|---|---|
| **W A S D** ou setas | Mover Lia. |
| **Mouse** | Olhar e mirar. |
| **Shift esquerdo**, segurado | Correr. |
| **Espaço** | Pular. |
| **C**, segurado | Agachar. Ao soltar, Lia só levanta se houver espaço. |
| **E** | Usar o alvo na mira. No projetor, alternar a época. Em leitura opcional, avançar ou sair. Sentada, levantar. |
| **Mouse ou contato**, conforme o alvo | Mirar precede o uso por E. Chave, fragmentos e placa da Cabine respondem a contato ou gatilho. |
| **1 a 5** | Equipar ou guardar o item no respectivo slot. |
| **Q** ou **0** | Voltar às mãos vazias. |
| **F** | Ligar ou desligar a lanterna equipada. |
| **J** | Consultar a pista já encontrada, quando a fase mostra o atalho. |
| **H** | Abrir ajuda contextual, quando o HUD mostra o atalho. |
| **Enter** | Confirmar a opção focada, avançar leituras da campanha ou pular sequências que mostram o atalho. |
| **Esc** | Pausar, retomar ou voltar no menu. |
| **PgUp / PgDn** | Navegar em Memórias, Conquistas e Coleção. |
| **Tab** no painel de Conquistas | Alternar Conquistas e Coleção. |

A tela de vídeo oferece resolução, janela ou tela cheia sem bordas, qualidade Padrão/Econômica e pós-processamento. Áudio usa Geral, Música, Efeitos e Ambiência. No início de um capítulo, Lia está de mãos vazias. A lanterna recolhida continua no primeiro slot das fases posteriores, pronta para equipar.

## Regras e estados

### Cabine, o recorte principal de apresentação

A abertura pulável termina na leitura do ingresso. O hall leva à ficha de ocorrência e ao projetor. No Passado, o acesso oeste permite recolher a chave e o primeiro fragmento. No Presente, o acesso leste dá acesso à porta técnica e ao carrinho. O carrinho tem Rigidbody, empurrão lateral pela cápsula, placa de pressão e reposição. Seu percurso útil até a placa mede 1,90 m. No layout ampliado, a folga disponível à direita mede 1,93 m na planta de prova.

A placa inicia 180 segundos e abre a grade. O programa e a placa da sala dão a ordem do painel. A sequência **Estrela → Círculo → Lua** abre o compartimento. Uma combinação errada limpa a sequência. O fragmento só aparece após a tampa sair do caminho. A saída exige os dois fragmentos e a restauração da projeção. O relógio aguarda a leitura e a pausa. Para demonstrar a derrota, acione a placa, deixe a exploração ativa e aguarde o relógio terminar. A opção de repetir recarrega a cena e restaura a tentativa.

| Estado de escala | Valor ou recurso |
|---|---|
| Auditório da Cabine | 24 poltronas em quatro fileiras de seis, hall de chegada e passagem técnica. |
| Bilheteria | 16,40 × 18,60 m, pé-direito de 4,65 m. |
| Manutenção | 16,20 × 19,00 m, pé-direito de 4,40 m. |
| Depósito | 18,40 × 20,00 m, pé-direito de 4,65 m. |
| Corredor | Entrada, posto de vigia, curva, grade e vestíbulo da saída lateral. |
| Sala 2 | 17,60 × 20,40 m, 18 poltronas, tela 16:9 com 7,04 m de largura. |
| Saguão | 18,40 × 20,00 m, pé-direito central de 6,00 m e Bomboniere de 33 m². |
| Administração | 16,20 × 19,00 m, pé-direito de 4,65 m. |
| Arquivo Fechado | 17,20 × 20,40 m, passagem mínima medida de 3,07 m entre estantes. |
| A Última Sessão | 20,80 × 29,40 m, 40 poltronas, palco de 48 cm, tela de 9,60 × 5,40 m. |

O tamanho das áreas descreve a planta de produção. As ações com contato, troca de época e alcance de interação são confirmadas com Collider 3D e cápsula no Editor. [Medições e capítulos](../Docs/STATUS.md)

### Progresso, ajuda e repetição

- **Memórias.** Uma conclusão grava a memória e permite abrir o próximo capítulo. O arquivo de Memórias registra o que Lia investigou. O menu usa a primeira memória ausente para decidir o destino de Continuar.
- **Tentativa.** Posição, sinais lidos, mecanismos, cronômetro e pontuação parcial vivem na cena. Abandonar uma fase reinicia esse estado ao voltar. O menu de pausa confirma a saída.
- **Novo Jogo.** A confirmação reinicia a campanha e o inventário da campanha. Coleção, conquistas e preferências permanecem no perfil.
- **Ajuda.** A série oferece até três níveis nas estações que anunciam H. As primeiras explicações orientam onde olhar, e as seguintes aproximam a resposta. Abrir ajuda naquela tentativa impede o marco Mente Brilhante.
- **Erros recuperáveis.** A ordem incorreta no quadro da Administração limpa a cronologia. Uma hipótese ruim na segunda etapa permite escolher novamente. A troca temporal negada informa onde é preciso abrir espaço. O jogador decide quando repetir a fase pelo menu.
- **Acessibilidade disponível.** Textos em português, indicador nominal de época, forma/símbolo além da cor, navegação de menu por teclado, ajuda contextual, pausa em leituras e sequências, controles de volume separados e opção de desligar o pós-processamento.

## História completa

Na última noite do Cine Aurora, a sessão incluía depoimentos de trabalhadores e frequentadores. A Administração ordenou substituir o trecho e recolher o rolo original. Helena manteve a exibição em andamento com uma cópia de reserva. Inês retirou o material pela passagem de serviço. A versão oficial atribuiu a interrupção a uma falha elétrica. Os horários do registro de manutenção, o trajeto de Inês e a ordem da Administração sustentam outra explicação.

Anos depois, Lia volta com o ingresso de Helena. As duas épocas permitem relacionar a aparência atual do cinema às decisões daquela noite. Cada memória acrescenta uma parte da rota ou da prova. No Arquivo, Lia encontra o segundo rolo. Em A Última Sessão, recupera a apresentação original e deixa os depoimentos ocuparem a tela. O epílogo volta ao ingresso e encerra a investigação.

| Personagem | Papel na investigação |
|---|---|
| Lia | Filha de Helena. Investiga a troca de filme e reúne as memórias. |
| Helena | Projecionista. Mantém a sessão rodando e deixa indicações no ingresso e na Cabine. |
| Inês | Bilheteira. Retira o material e deixa o canhoto e as marcas da rota. |
| Marta | Testemunha no Saguão. Sua descrição precisa ser comparada às outras fontes. |
| Raul e Davi | Técnico da Manutenção e segurança do Corredor. Contextualizam a oficina e o posto. |
| Orlando | Operador da Sala 2. Comenta o equipamento e o trabalho de projeção. |
| Joana e Nora | Atendente e espectadora. Situam a Bomboniere e a sala de espera. |
| Samuel | Assistente na Administração. Comenta os registros e a rotina do setor. |

Helena, Inês, Raul, Davi, Orlando, Joana, Nora e Samuel falam opcionalmente no Passado. Marta integra a investigação principal. Eles ficam parados em suas estações. Ao iniciar a conversa com E, o personagem se vira para Lia no próprio lugar e mantém a posição. O jogador pode pausar durante a leitura. Os assentos permitem olhar e levantar com E.

### Capítulos, puzzles e revelações

| Fase | Mecânica central e condição | Descoberta |
|---|---|---|
| 1. Cabine | Cruzar pistas, mover o carrinho, usar a grade e abrir o compartimento dentro do tempo. | A troca foi deliberada. O canhoto está na Bilheteria. |
| 2. Bilheteria | Cruzar o assento do canhoto com mapa, série e etiqueta para escolher a gaveta. | Inês recebeu a lata e o horário leva à Manutenção. |
| 3. Manutenção | Recuperar o módulo e usar o diagrama para identificar a conexão. Abrir a tampa e ler o registro. | O registro das 22h17 indica rede estável e condução pela saída de serviço. |
| 4. Depósito | Relacionar símbolos e códigos, acomodar duas caixas no Passado e atravessar no Presente. | A área integra a rota de transferência. As marcas levam ao Corredor. |
| 5. Corredor de Serviço | Pegar a lanterna no Passado. No Presente, iluminar e registrar as marcas na ordem da ficha e sair pela grade. | O registro das 22h19 aponta a Sala 2. |
| 6. Sala 2 | Cruzar a ficha, lente e fotograma no console. Observar o quadro revelado após o obturador. | A imagem da entrega indica a próxima testemunha. |
| 7. Saguão | Reunir programa, relatório e depoimento de Marta, então comparar na mesa do Presente. | Um curta tomou o lugar do documentário. A Administração tem a ordem. |
| 8. Administração | Colocar os eventos na ordem temporal, concluir que a retirada foi planejada e consultar a gaveta. | A ordem confirma a substituição e indica o Arquivo. |
| 9. Arquivo Fechado | Interpretar relações entre sinais e posição das estantes. Acertar o leitor e recolher o Rolo B após a tampa. | A metade retirada ficou guardada para preservar os depoimentos. |
| 10. A Última Sessão | Preparar o formato e a máscara nas épocas, instalar os rolos e acompanhar ou pular a exibição até o epílogo. | A sessão original volta à tela, encerrando a busca de Lia. |

## Percurso jogável e encadeamento das provas

Este capítulo contém soluções. Cada fase recebe uma pergunta da anterior, oferece uma forma de responder e encerra com uma evidência que aponta para o próximo setor. A coluna de recuperação descreve o que Lia pode tentar quando a hipótese falha.

| Fase e intenção | Ações e observação | Prova e recuperação |
|---|---|---|
| **1 · Cabine.** Ensinar a diferença material entre épocas e relacionar investigação a uma ação física. | No Passado, encontre o acesso oeste, a chave e o programa. No Presente, reconheça a placa da sequência, empurre o carrinho para o gatilho e acompanhe a abertura da grade. Os três minutos começam na placa. Os dois fragmentos e a projeção restaurada liberam a saída. | A chave persiste na tentativa. Um carrinho mal posicionado pode voltar pela estação de reposição. A leitura suspende o relógio. O tempo esgotado abre derrota, e a repetição volta à condição inicial. |
| **2 · Bilheteria.** Percorrer três níveis de classificação de um mesmo documento. | Leia o canhoto no Guichê 1 do Presente. Fila B, assento 04 identifica a série no mapa do turno, no Passado. Use a etiqueta da gaveta correspondente no Presente e aguarde o curso. As três frentes fechadas apresentam as mesmas formas. A pasta aparece após a abertura. | O registro fixa o recebimento da lata às 22h17. Se a gaveta escolhida estiver errada, verifique o mapa e a etiqueta separadamente. A correspondência entre as duas fontes identifica a gaveta. |
| **3 · Manutenção.** Usar o relógio como filtro de evidências. | Consulte o diagrama no Passado. A linha de 22h17 dá E2 → S3. No quadro do Presente, traduza para Cabine → Corredor e execute o teste. | A alimentação estava estável e o comando da cabine liberou o acesso de serviço. Uma configuração errada pode ser corrigida nos seletores. A leitura fica disponível após a abertura da tampa. |
| **4 · Depósito.** Ligar identificação de cargas a navegação espacial. | Use o mapa para traduzir símbolos em códigos. Empurre as caixas às respectivas vagas no Passado, observe o retorno dos encaixes e vá ao Presente para cruzar a rota. | A etiqueta de transferência liga a carga à passagem de serviço. A caixa incorreta não satisfaz a placa. Use reposição quando a manobra travar. |
| **5 · Corredor de Serviço.** Fazer da luz uma ferramenta de orientação e prova. | Pegue a lanterna e consulte a ficha no posto do Passado. No Presente, entre na ala escura e registre Duas faixas, Cruz e V. Retorne à curva iluminando o chão e atravesse a grade. | O registro das 22h19 aponta a Sala 2. Uma marca fora de ordem mantém o progresso anterior. A luz confirmada no rodapé funciona como referência para o retorno. |
| **6 · Sala 2.** Transformar uma pista narrativa em ajustes de máquina. | Cruze a saída às 22h19 com os dois minutos da ficha. As tabelas do console identificam a lente de conferência de 50 mm e associam 22h17 ao fotograma 17. Acione a projeção no Presente. | O obturador libera o fotograma da entrega. Reveja lente e índice se a imagem não for a esperada. Orlando ajuda a contextualizar a rotina de projeção. |
| **7 · Saguão.** Demonstrar que um relato precisa de fontes independentes. | Recolha programa e relatório. Ouça Marta e use a mesa do Presente para comparar o que estava anunciado, o que foi anotado e o que a plateia viu. | Um curta substituiu o documentário. Se a comparação estiver incompleta, volte à fonte omitida. Marta integra a investigação principal. Outras conversas podem ser ouvidas livremente. |
| **8 · Administração.** Separar a ordem dos fatos da hipótese usada para explicá-los. | Reúna a ordem assinada, o extrato e a comunicação oficial. Ordene os eventos e conclua que a retirada foi planejada. Aguarde a gaveta e leia a cópia do protocolo. | A ordem antecede a sessão. O extrato contradiz a alegação elétrica. A cronologia incorreta reinicia a seleção. Uma conclusão incorreta permite outra tentativa. |
| **9 · Arquivo Fechado.** Traduzir relações abstratas em posições visíveis. | Leia a ficha de Helena, confira a sequência do leitor e consulte as posições das estantes. Ajuste os sinais, aguarde a tampa e recolha o Rolo B. | O rolo retirado conservou depoimentos. A tampa em movimento mantém a coleta fechada, mesmo se Lia já conseguir ver parte do compartimento. |
| **10 · A Última Sessão.** Voltar a projetar para restituir os relatos, encerrando o arco de Lia. | Consulte a mesa do Presente, escolha a máscara no Passado e monte os rolos. Examine a projeção e acompanhe os depoimentos. | A sequência de encerramento pode ser pulada pelo fluxo indicado. O epílogo retorna ao ingresso, registra a conclusão e permite voltar ao menu. |

### A noite da troca

| Evidência | Onde Lia a liga às outras | Consequência para a narrativa |
|---|---|---|
| Ordem assinada às 21h40, sessão marcada para as 22h | Administração, depois da hipótese no Saguão | A ação planejada antecede a sessão e muda a interpretação do que Helena fez. |
| Lata entregue a Inês às 22h17 e rede estável | Bilheteria, Manutenção e fotograma da Sala 2 | Três sistemas registram a mesma janela. A rota teve origem na cabine e a projeção registra a entrega. |
| Interrupção atribuída a falha elétrica às 22h18 | Relatório e documentação administrativa | A versão divulgada descreve um acidente. A estabilidade no extrato e a ordem assinada permitem contestá-la. |
| Passagem lateral registrada às 22h19 e comunicado enviado às 22h26 | Corredor e Administração | O deslocamento documentado situa a retirada antes do relato público. O filme guardado pode ser recuperado. |

### Labirinto da ala de inspeção

A área central usa 30 células de 2,58 m em uma malha de **12,90 × 15,48 m**. Três ramais terminam em paredes. A rota exige mudar de direção, voltar de um ramal e reencontrar a curva da saída. O posto e o vestíbulo mantêm luz de referência. Entre eles, o espaço fica escuro sem o feixe da lanterna. A alvenaria fecha o acesso direto, com entrada e retorno separados na parede oeste do corredor antigo.

![Planta do labirinto com entrada, três marcas e retorno à grade](Figuras/Planta%20do%20Corredor.png)

| Trecho da planta | Células visitadas em ordem | O que Lia procura |
|---|---|---|
| Posto → primeira serpentina | A1 → B1 → C1 → C2 → B2 → A2 | Duas faixas no rodapé junto ao lado da entrada. |
| Serpentina → parede oeste | A2 → A3 → B3 → C3 → D3 → D2 → E2 → E3 | Cruz na parede externa. Um ramal em C3 leva a C4 e D4. |
| Parede oeste → fundo | E3 → E4 → E5 → E6 → D6 | V na parede norte. O ramal continua além da marca e termina em A5. |
| Fundo → retorno | D6 → E6 → E5 → D5 → C5 → B5 → B4 → A4 | Abertura para a curva, grade e vestíbulo da Sala 2. |
| Ramal junto à entrada | C1 → D1 → E1 | Caminho sem marca. O beco devolve Lia à entrada. |

Na planta, A fica junto ao corredor antigo, E é a coluna mais a oeste, e as linhas crescem em direção ao fundo. O caminho mínimo pelos centros até as três marcas e o retorno é de 59,34 m dentro da ala. A movimentação do posto, a busca pelos rodapés e a travessia até o registro somam distância a essa medida. A grade abre na terceira confirmação válida. A leitura no vestíbulo é o ponto que grava a memória.

O feixe revela a tinta no cone e dentro do alcance quando a parede não corta sua trajetória. Apontar para o símbolo com o feixe apagado deixa a tinta oculta e E não registra a marca. Confirmar acende uma luz fraca junto ao rodapé. O jogador pode voltar ao posto para rever a ficha com J, guardar a lanterna e equipá-la novamente. H dá uma orientação espacial mais precisa a cada nível de ajuda.

### Loops de orientação, erro e exploração

| Loop | Ação repetida | Feedback imediato | Resultado acumulado |
|---|---|---|---|
| Orientação em ambiente escuro | Varrer chão e paredes, andar até uma abertura e escolher o próximo trecho | Contorno do corredor, encontro de um beco ou descoberta de um símbolo | Forma mental do trajeto. As marcas já confirmadas fornecem pontos de retorno. |
| Correção de hipótese | Reler uma relação, operar um seletor e testar | Recusa do terminal ou etapa confirmada | Reduz a hipótese a uma fonte ou relação verificável. |
| Exploração opcional | Aproximar, mirar, conversar, ler, acionar ou sentar | Prompt, gesto, leitura, mudança de luz ou aviso de conquista | Contexto, acervo e marcos persistentes. Pode ser feito ao revisitar um capítulo liberado. |
| Fechar o caso | Recuperar o documento, ver a vinheta e seguir | Tela de resultado e capítulo desbloqueado | Uma das dez memórias e nova pergunta de investigação. |

### Critérios de experiência

- Na Cabine, uma pessoa deve conseguir explicar em que momento e por que o relógio começa. Use duas tentativas, uma de exploração livre e outra com pressão de tempo.
- No Corredor, uma pessoa deve perceber a função da lanterna pela diferença na visibilidade do próprio caminho, além da tinta. Registre onde ela se desorienta, em que ramal volta e se a luz de uma marca já confirmada ajuda no retorno.
- Na Administração e no final, peça que a pessoa relate o que contradiz o acidente e para que serve cada rolo. A tela de vitória comprova a solução, e a explicação da pessoa verifica se as provas foram compreendidas.

## Arte, áudio e interface

### Acabamento do Cine Aurora

A bomboniere estabelece a linguagem dos objetos do cinema. A silhueta vem primeiro e os detalhes indicam como cada peça funciona. O projetor tem carcaça, objetiva e carretéis, a luminária tem haste articulada e refletor, e as caixas de transporte têm cantoneiras e fechos. Na Cabine e na Bilheteria, o mobiliário organiza o trabalho da equipe. No Arquivo, as latas estampadas têm ficha e presilhas, enquanto as poltronas do Saguão delimitam a espera ao lado da bomboniere.

No Corredor, as tubulações acompanham a arquitetura e a sinalização de piso indica a entrada de serviço. O percurso escuro continua exigindo exploração e leitura de três marcas com a lanterna. Na Manutenção, a agulha de alinhamento fica na superfície da bancada iluminada, perto do abajur. A posição associa a relíquia ao trabalho de inspeção.

### O filme dentro do jogo

Na Sala 2, a projeção permite distinguir três resultados. O corredor vazio pertence a outro trecho. A entrega desfocada aponta para a lente errada. A lente de 50 mm e o fotograma 17 revelam Helena entregando a lata a Inês às 22h17. Marta, de casaco claro, observa atrás do visor. Lia consulta esse mesmo fotograma no Saguão para confirmar quem viu a troca.

Na sequência final, Orlando e Marta aparecem no rolo A. Inês e Helena completam o rolo B. São quatro planos de depoimentos com as falas já escritas. Cada plano associa a pessoa ao lugar que ocupa na história do cinema. A ordem mantém a revelação sobre a preservação do filme e encerra a investigação de Lia. Os planos foram encenados com o elenco do jogo e renderizados em preto e branco. [Produção e validação](../Docs/VALIDACAO_ARTE_V1_146.md)

O cenário usa proporções de cinema, baixo número de polígonos, formas legíveis e materiais Toon. Poltronas, pórticos, balcões, estantes e equipamentos ajudam a localizar setores. O Presente usa uma base fria. O Passado usa monocromia e contraste de iluminação. Placas, formas dos botões e etiquetas preservam a leitura entre as épocas.

Lia usa câmera em primeira pessoa com calça, botas, jaqueta e mangas da personagem visíveis ao olhar para baixo. Os braços acompanham o esqueleto animado. A lanterna fica presa à mão direita. Animações de movimento, empurrão, coleta e gestos dão feedback de ação. Portas, grade, gavetas, obturador e tampas têm clipes com keyframes. Eventos no fim dos clipes liberam conteúdo depois de o vão existir.

A trilha **Sala Vazia** acompanha a exploração. Cada capítulo tem duas ambiências. A troca de época cruza o volume em 0,85 s, com efeito do mecanismo na carcaça. Passo e aterrissagem respondem a madeira, concreto, passadeira e metal. A abertura, as passagens e a projeção final usam Timeline. A luz da tela cresce quando o projetor exibe o fotograma. As interfaces usam TextMeshPro, indicadores de foco e painéis editáveis. A logo criada por Igor aparece com o título no menu principal.

## Coleção e conquistas

| Tipo | Conteúdo |
|---|---|
| 6 relíquias | Ficha de cortesia, carimbo de sessão, agulha de alinhamento, placa de inventário, anel da objetiva e lata do prólogo. |
| 3 documentos | Bilhete da oficina, caderno de remessas e carta ao acervo. |
| 3 referências | O trem das onze, Janela das 22h e Ensaios do Aurora, criadas para o jogo. |

Os marcos de campanha são **Primeira Sessão**, **Primeira memória**, **Pelos bastidores**, **A Última Seção** e **Acervo completo**. **Além do balcão** registra a ficha. **O Investigador**, **Cinéfilo** e **Relicário** usam as três contagens de coleção. **Luz na Escuridão** exige as marcas e o registro do Corredor. **Curioso Demais** fica oculto até abrir a caixa de remessas. **Hora do Intervalo** reconhece o fim do encaixe no assento. **Mente Brilhante** exige vitória sem ajuda. **Entre Dois Tempos** exige concluir a fase após pelo menos uma troca aceita.

O painel mostra ícone, descrição, estado e progresso. A descoberta persiste uma vez por ID. A ficha das versões anteriores entra na contagem. A coleção fica no perfil quando a campanha recomeça. [Guia da coleção](../Docs/VALIDACAO_SEGREDOS_V1_141.md)

## Execução e entrega V2

1. Adicione ao Unity Hub a pasta que contém **Assets**, **Packages** e **ProjectSettings**. Abra com **Unity 6000.6.6f1**.
2. Abra `Assets/Scenes/Menu Principal.unity` e entre em Play Mode. Para o pacote Windows, extraia todo o ZIP e abra **The Last Section.exe**.
3. Demonstre Novo Jogo, a alternância de épocas, o carrinho e a grade, os dois fragmentos, a vitória e o avanço. Repita a Cabine e deixe o tempo expirar. Mostre que a tentativa seguinte restaura o estado.
4. No Inspector, mostre o Rigidbody e os Collider da placa e do carrinho, instâncias da poltrona, clipes, HUD e código. Para cada elemento, indique a entrada, a condição e o efeito.
5. A apresentação presencial consta no guia em **03/12/2026**. O projeto-fonte e o GDD devem estar à mão. A build é opcional para a avaliação. Os testes em execução apoiam a demonstração. A escuta, os controles e a clareza para pessoas presentes dependem do equipamento e da sessão.

O [Documento técnico](Documentacao_Tecnica.md) mapeia código, evidências da rubrica e perguntas de estudo. A nota é atribuída na conferência pela disciplina.

## Equipe, fontes e créditos

| Integrante | Responsabilidades registradas |
|---|---|
| Igor Filipi Teixeira de Oliveira (@oigorfilipi) | Game design, arte 3D, logo, animação, level design e áudio. |
| Heloisa (@heloisl) | Áudio, QA e programação. |
| Isaac (@Gorgommel) | QA e programação. |
| Amanda | Produção. |

| Recurso | Origem e localização |
|---|---|
| Cine Aurora, personagens, modelos e identidade | Produção do projeto. Fontes editáveis em `Arte/`. Logo em `Assets/Logos/`. |
| Trilha, efeitos, passos e ambiências | Geração por ferramentas de IA como experimentação acadêmica, com síntese e tratamento no projeto. Clipes em `Assets/Audio/` e fontes e geradores nas pastas documentadas em `Arte/` e `Docs/`. |
| Fonte Liberation Sans | Projeto Liberation Fonts, SIL Open Font License 1.1. Arquivos e licença em `Assets/Fonts/`. |
| Unity, C#, URP, Input System, uGUI, TextMeshPro e Timeline | Pacotes distribuídos com a configuração Unity. Consulte `Packages/manifest.json`, `Packages/packages-lock.json` e os avisos de cada pacote. |
| Referência de partida | Guia de Desenvolvimento da V2 e exemplo Plataforma3D da disciplina. A mecânica das duas épocas, a investigação, a cadeia carrinho–placa–grade e o cinema foram desenvolvidos para este jogo. |
| Arte e mídia externas | Consulte o inventário técnico de origem e as licenças junto dos recursos. O documento técnico aponta os arquivos cuja origem não está individualizada no histórico. |

O guia do professor define comportamentos observáveis e perguntas técnicas por integrante. [Guia de Desenvolvimento da V2](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html)

## Evolução das decisões

| Data ou período | Mudança no jogo |
|---|---|
| 12/11/2026 | Protótipo da Cabine, movimento, física e primeiro fluxo de objetivos. |
| 13–15/11/2026 | Campanha ganhou menu, dez fases, pistas, resultados, memórias e recursos audiovisuais. |
| 17–23/11/2026 | Auditoria, cápsula e colisões temporais, direção de arte e primeiras plantas de referência. |
| 24–30/11/2026 | Ampliação dos mapas, revisão dos puzzles e das dicas, modelagem e rig de Lia, mecanismos animados. |
| 01/12/2026 | Catálogo de conquistas, menus, áudio, validação do Windows e confirmação de saída na pausa. |
| 02/12/2026 | Atmosfera, narrativa, elenco e coleção finalizados. Registro da configuração jogável, hierarquias organizadas e documentação V2 atualizada. |

As decisões, as justificativas e os ensaios de cada versão estão registrados no [histórico técnico](Projeto.md), no [registro de decisões](../Docs/DECISOES.md) e nas tags do [repositório](https://github.com/oigorfilipi/Tha_Last_Section/tags).


## Apêndice de produção e teste dos capítulos

Os percursos abaixo contêm spoilers. Use os caminhos de cena do índice técnico para repetir cada verificação. Durante a apresentação, demonstre ao vivo o recorte da Cabine e escolha os demais exemplos de acordo com a pergunta.

### Cabine

Comece no hall. Leia o ingresso e a ficha de ocorrência. Mire no projetor à esquerda do corredor central. No Passado, atravesse o acesso oeste, localize a chave e recolha o fragmento visível por contato. Leia o programa de Helena. Volte ao Presente e use a chave na porta do lado técnico. Contorne o carrinho, empurre-o reto até a placa e teste a reposição se sair da rota. Cruze a correspondência programa–símbolos com a placa de operação. Depois da sequência correta, espere a tampa terminar o curso e recolha o fragmento restante. A saída comprova o estado final.

**Teste de desenho.** A passagem do som da trava à grade deve permitir perceber que há dois mecanismos independentes. Uma ida ao painel sem pistas deve incentivar a observar o cenário. Após a vitória, repita pelo mesmo menu e compare o estado inicial. [Roteiro da Cabine](../Docs/VALIDACAO_8_DICAS_CABINE.md)

### Bilheteria

Use a área de espera e o projetor para relacionar guichês, fila e arquivo de serviço. O canhoto das 22h identifica fila B e assento 04. O mapa no guichê do Passado relaciona a posição à série. Compare a série às etiquetas das gavetas e escolha a gaveta correspondente. Confira a recusa de uma etiqueta diferente e leia o conteúdo depois do clipe. O registro remete à Manutenção às 22h17. [Roteiro da Bilheteria](../Docs/VALIDACAO_8_DICAS_BILHETERIA.md)

### Manutenção e Depósito

Na Manutenção, entre na oficina no Passado e recolha o módulo. O diagrama e o registro de Inês relacionam o horário ao circuito. No Presente, instale o módulo e compare as placas do quadro antes de escolher entrada e saída. A ligação correta libera a tampa do registro. A agulha de reserva da Coleção usa outra prateleira e tem pista no bilhete opcional.

No Depósito, consulte o mapa e relacione cada símbolo ao código das duas vagas. No Passado, faça cada percurso de empurrão de 3,20 m e verifique a aceitação da vaga. A confirmação dos dois encaixes abre a rota do Presente. O caderno e o compartimento de remessas formam uma sequência opcional. Da esquerda para a direita, selecione **2, 1, 3** para obter a placa. [Manutenção](../Docs/VALIDACAO_8_DICAS_MANUTENCAO.md) · [Depósito](../Docs/VALIDACAO_8_DICAS_DEPOSITO.md)

### Corredor de Serviço e Sala 2

No posto do Passado, pegue a lanterna e leia a ficha de ronda. No Presente, equipe com 1 e use F se precisar acender. Os símbolos nos rodapés são duas faixas, cruz e V. Siga a ordem indicada pela ficha, confira uma recusa e atravesse a grade depois das três confirmações. O registro do vestíbulo fixa 22h19 e aponta a Sala 2.

Na Sala 2, deduza o horário 22h17, dois minutos antes da passagem pela saída lateral, e a lente de conferência pela ficha de Helena. O índice do rolo converte o horário em fotograma. Ajuste o console, espere abrir o obturador e consulte o registro. A poltrona A04 tem assento opcional. A lanterna pode revelar o anel numa prateleira baixa do lado direito. [Corredor](../Docs/VALIDACAO_8_DICAS_CORREDOR.md) · [Sala 2](../Docs/VALIDACAO_8_DICAS_SALA2.md)

### Saguão e Administração

No Saguão, compare programa, relatório e depoimento de Marta pelo conteúdo. Cruze as três fontes na mesa do Presente. A hipótese sustentada é que o curta entrou no lugar do documentário. A Bomboniere usa o recibo como pista para a ficha de cortesia do Passado. A área também tem ações de mobiliário e objetos de balcão.

Na Administração, leia a ordem assinada no Passado e compare o controle e o relatório no Presente. Distinga o horário de impressão do período medido. A sequência começa pela ordem, passa pela medição e termina no relatório. Depois, escolha a hipótese que explica a retirada intencional com a rede estável. A gaveta libera o protocolo ao fim do curso. [Saguão](../Docs/VALIDACAO_8_DICAS_SAGUAO.md) · [Administração](../Docs/VALIDACAO_8_DICAS_ADMINISTRACAO.md)

### Arquivo Fechado e A Última Sessão

Consulte a ficha de Helena e a ordem espacial das posições no leitor. Use a relação entre símbolos para decidir o que inserir em cada posição. A combinação correta leva à tampa do Rolo B. Espere a revelação ficar acessível e colete o rolo antes de avançar. A carta e a lata do prólogo formam uma descoberta independente.

Na Última Sessão, confronte a indicação de formato da mesa do Presente com a máscara do seletor no Passado. Faça a montagem das duas partes de acordo com o material recuperado. A exibição apresenta quatro depoimentos. Pause ou pule conforme a indicação. A conclusão abre o epílogo, registra a última memória e permite encerrar a campanha. [Arquivo Fechado](../Docs/VALIDACAO_8_DICAS_ARQUIVO.md) · [A Última Sessão](../Docs/VALIDACAO_8_DICAS_ULTIMA_SESSAO.md)

## Experiência, ritmo e escopo

O jogo alterna três ritmos. O primeiro é a investigação livre do espaço, em que Lia localiza superfícies legíveis, saídas, testemunhas e mecanismos. O segundo é a dedução, em que um código, uma peça ou um depoimento precisa ser comparado com outra fonte. O terceiro é a execução de uma ação concreta: deslocar, selecionar, alinhar, registrar ou sair. O relógio aparece como pressão local na Cabine. A escuridão e as voltas de reconhecimento tomam esse lugar no Corredor. A Última Sessão desacelera para devolver à plateia o resultado da investigação.

| Decisão de design | Efeito perceptível | Como avaliar |
|---|---|---|
| Cada época tem uma parte da solução | O mesmo espaço é reconhecível depois da mudança, e a volta tem uma finalidade. | O jogador deve poder explicar por que retornou à outra época e identificar a pista ou o caminho que procurava. |
| Cenário e pista compartilham linguagem | Números, formas, faixas e materiais reaparecem nas estações correspondentes. | Ler o posicionamento sem depender apenas de brilho ou cor. |
| Erro oferece retorno | Recusa do leitor, resposta incorreta, porta travada e troca negada dão motivos que indicam outra ação. | Exibir o erro, corrigir a condição e resolver na mesma tentativa onde a regra prevê recuperação. |
| Recompensa narrativa à medida da ação | A conclusão grava uma memória que costura o capítulo seguinte. O acervo aceita descobertas pequenas ao longo do caminho. | Chegar ao epílogo, abrir a décima memória e reconhecer o elo entre fatos sem ajuda externa. |

A edição inclui campanha linear, personagens, as duas épocas, coleção, conquistas, final e decoração editável. O mapa interligado foi excluído do escopo atual. A discussão sobre capítulos adicionais, novos tipos de puzzle ou mudança do salvamento pertence a uma produção posterior. O projeto mantém navegação por fases, sem exigir um mundo contínuo entre elas.

### Referências de linguagem

O trabalho parte do guia acadêmico e do exercício Plataforma3D como referência técnica. Para a proposta visual, o próprio Cine Aurora organiza as referências: hall, bilheteria, cabine, bomboniere, arquivo e auditório usam a arquitetura de um cinema de bairro. O relato projetado usa a linguagem de depoimento de acervo, com título por personagem, cartões em preto e branco e objetos ligados a cada função. No suspense, a ameaça é a lacuna entre o que se vê e o que se consegue provar. A documentação visual da produção registra composição, contraste e escala no [registro de arte](../Docs/VALIDACAO_ARTE_V1_146.md). O PDF de Onion serviu como referência de estrutura editorial, incluindo ficha, fluxograma, sistemas, tabelas e exemplos visuais.

## Direção sonora e transparência

**100% dos conteúdos sonoros do The Last Section foram gerados utilizando ferramentas de inteligência artificial.** A equipe declarou essa opção para experimentar, testar e avaliar o uso das ferramentas na produção sonora de jogos digitais em contexto acadêmico. O projeto conserva scripts de síntese e tratamento para grupos de ambiências e passos. A documentação recuperada não identifica com segurança o nome das ferramentas de geração, os modelos, prompts e condições de uso de cada arquivo. Essa lacuna está registrada no manual técnico e no inventário de áudio.

A proposta sonora combina a trilha **Sala Vazia** com ambiências distintas nas duas épocas. O som do mecanismo vem do projetor enquanto as ambiências se cruzam. A troca gradual evita um corte brusco no fundo sonoro e o efeito mecânico deixa a ação perceptível. Em exploração, passos diferentes dependem da superfície, enquanto portas, gavetas, botões e placas marcam ações que alteram o estado. No Corredor, o contraste entre fundo, deslocamento e acionamentos dá tensão à busca das marcas. Na exibição final, os depoimentos publicados aparecem como fotogramas e texto, com acompanhamento e efeitos da projeção.

A vantagem buscada foi ter material suficiente para experimentar variação, espacialização e iteração. A seleção e o tratamento precisam manter coerência de ganho, ritmo e textura. As medições de arquivo e a presença das referências no projeto permitem verificar duração e roteamento. A avaliação de emendas, volume percebido, qualidade e conforto depende da escuta em jogo.

## Galeria de produção

![Auditório da fase final, com fileiras e circulação lateral](Figuras/Entrega/Auditorio.png)

![Projeção do depoimento de Helena em A Última Sessão](Figuras/Entrega/Projecao-Helena.png)

![Modelos autorais da Bomboniere, organizados para exportação](../Docs/Modelos_Bomboniere_Blender.png)

O [manual técnico](Documentacao_Tecnica.md) relaciona as escolhas de design aos componentes da Unity. O [inventário de áudio](Inventarios/Audio.tsv), o [catálogo de modelos](Inventarios/Modelos.tsv) e os [clipes editáveis](Inventarios/Clipes.tsv) registram os caminhos exatos. Os detalhes de posicionamento e resultados de testes ficam no [relatório da entrega](../Docs/ENTREGA_OFICIAL.md).
