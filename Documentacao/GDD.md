# Game Design Document

## Identidade

**The Last Section** é um quebra-cabeça de exploração 3D em primeira pessoa para Windows. Destina-se a jogadores que gostam de mistério ambiental e de puzzles resolvidos observando mudanças no espaço. A campanha possui dez fases ligadas por memórias e desbloqueios. O jogador pode avançar ao concluir a fase ou retomar pelo menu. O escopo inicial de uma fase curta foi ampliado durante o desenvolvimento.

## Revisão Passado e Presente — 17/11/2026

A entrega documental `v1.38` audita a base jogável `v1.37.1`. A história abaixo e os textos de cada fase descrevem o conteúdo existente; não foram substituídos por um enredo novo. A campanha não foi percorrida em Play Mode nesta auditoria. O [diagnóstico](../Docs/AUDITORIA.md) e o [roadmap](../Docs/ROADMAP.md) distinguem implementação, riscos e propostas.

Direção aprovada para as próximas entregas: Low-Poly Stylized trabalhado, Cel Shading, Presente azulado/acolhedor com detalhes inquietantes e Passado integralmente preto e branco/opressivo, com exceções cromáticas somente se justificadas na narrativa. O foco evolui para terror psicológico e mistério, com pistas ambientais, sem depender de sustos gratuitos. A apresentação atual ainda usa passado âmbar e presente frio/fechado.

A justificativa narrativa desse novo contraste precisa ser proposta e aprovada antes de alterar fatos sobre Lia, Helena, Inês e a retirada dos depoimentos. O plano preserva a investigação e suas recompensas, ampliando exploração e consequências espaciais. Cada mapa terá introdução, objetivo, puzzle temporal, descoberta, recompensa e encerramento documentados antes da sua revisão. Não há autorização nesta etapa para implementar a reformulação.

Corpo completo, animações de locomoção/interação, introdução cinematográfica pulável, novas ambiências, segredos e conquistas são metas futuras. A câmera atual permanece em primeira pessoa; corpo completo não implica troca automática de perspectiva. Puzzles baseados em cor precisam de símbolos/formas antes da monocromia, especialmente o Depósito.

## História do jogo

Lia volta ao Cine Aurora, fechado desde a última sessão, com o ingresso que a mãe, Helena, guardou. Helena trabalhava na projeção e deixou uma anotação sobre uma troca de filme naquela noite. Lia quer recuperar o trecho original e entender por que a mãe nunca contou o que aconteceu na cabine.

Na última noite do Aurora, a sessão incluía um filme curto com depoimentos de trabalhadores e frequentadores. Uma ordem da administração mandava substituir esse trecho e recolher o original. Helena manteve a sessão rodando com um rolo de reserva enquanto Inês, da bilheteria, retirava o original pela passagem de serviço. As duas deixaram registros separados entre a cabine, a bilheteria e o arquivo. A versão oficial atribuiu a interrupção a uma falha elétrica.

O projetor permite que Lia percorra o cinema como era naquela noite e como está depois do fechamento. No passado, ela vê a programação, os objetos em uso e os vestígios das decisões tomadas. No presente, encontra os caminhos que essas decisões deixaram. Cada fase recupera uma parte do registro até que Lia possa projetar a sessão original e ouvir o que o público deveria ter ouvido.

Na v1.139, dois cartões e uma tomada da Cabine introduzem a história antes de Lia ler o verso do ingresso. Quadros de aviso e registros de trabalho alternam com a época. A projeção final retoma o ingresso depois de reunir as duas partes do filme. [Mapa das revelações e vestígios](../Docs/VALIDACAO_NARRATIVA_V1_139.md)

A coleção opcional mostra a rotina do Aurora antes do fechamento. A ficha, o carimbo e as peças de projeção documentam usos do cinema. A equipe deixou anotações junto aos locais de trabalho. Cartões de filmes fictícios completam a programação. As pistas ambientais levam ao compartimento de remessas e à peça que só aparece sob a lanterna. [Coleção e condições](../Docs/VALIDACAO_SEGREDOS_V1_141.md)

### Personagens

| Personagem | Papel na história |
|---|---|
| Lia | Protagonista e filha de Helena. Investiga o destino do filme e reconstrói a última sessão. |
| Helena | Projecionista do Aurora. Usa o rolo de reserva para manter a sessão e ganhar tempo para salvar o original. |
| Inês | Funcionária da bilheteria. Transporta o original e deixa um registro que permite seguir a rota de retirada. |

Helena e Inês conversam opcionalmente com Lia no Passado da Cabine e da Bilheteria. A v1.140 também apresenta Raul na Manutenção, Davi no posto do Corredor, Orlando na Sala 2, Joana e Nora no Saguão e Samuel na Administração. A equipe e o público comentam o cotidiano do Aurora. [Elenco e interações](../Docs/VALIDACAO_NPCS_V1_140.md)

### História de cada fase

A tabela registra o arco da campanha. A cabine está jogável desde a `v1.3`, a bilheteria desde a `v1.4`, a manutenção desde a `v1.5`, o depósito desde a `v1.6`, o corredor de serviço desde a `v1.7`, a Sala 2 desde a `v1.8`, o saguão desde a `v1.9`, a Administração desde a `v1.10`, o Arquivo Fechado desde a `v1.11` e A Última Sessão desde a `v1.12`.

| Fase | O que acontece | O que Lia descobre |
|---|---|---|
| 1 · Cabine da última sessão | Lia chega com o ingresso de Helena, cruza as marcas do programa com a ordem do painel e reúne os fragmentos. | O rolo original foi trocado de propósito. A bilheteria guardou o canhoto que permite rastrear o material. |
| 2 · Bilheteria | Lia cruza o canhoto com o mapa de assentos e localiza a gaveta usada para guardar os registros da noite. | Inês assinou o recebimento de uma lata durante a sessão. O horário da entrega leva ao registro da manutenção. |
| 3 · Manutenção | Um circuito incompleto impede a leitura do quadro de registros. Lia recupera um componente no passado e restaura o circuito no presente. | O quadro não registra a falha elétrica apontada na versão oficial. O acesso de serviço foi liberado da cabine. |
| 4 · Depósito | Lia muda a disposição de caixas no passado para alcançar, no presente, o trecho fechado da rota de transporte. | O caminho ligava a bilheteria ao depósito. Uma marca nas caixas indica a passagem usada por Inês. |
| 5 · Corredor de serviço | Com uma lanterna, Lia segue marcas baixas de manutenção até uma antiga saída lateral. | Inês desviou da saída principal e levou a lata em direção à segunda sala. |
| 6 · Segunda sala de exibição | Lia ajusta a projeção para recuperar uma imagem que ficou registrada em um trecho do filme. | A imagem mostra Helena entregando a lata a Inês. O horário situa a entrega antes da interrupção oficial. |
| 7 · Saguão | Lia confronta o registro do presente com o depoimento de alguém que acompanhou a sessão. | O público viu a projeção voltar com outro filme. O trecho omitido reunia depoimentos sobre o cinema e seu fechamento. |
| 8 · Administração | Lia ordena os documentos das duas épocas e compara a instrução de recolhimento com o relatório final. | A administração já havia ordenado a troca antes da sessão. A alegação de falha elétrica encobriu a retirada do original. |
| 9 · Arquivo fechado | Lia combina a posição de objetos no passado com um mecanismo de acesso no presente e recupera a parte que faltava. | Inês e Helena dividiram o material entre dois locais para que a sessão pudesse ser reconstruída. |
| 10 · A última sessão | Lia recupera a ordem original, recompõe a projeção e exibe o trecho completo no Aurora. | Helena usou a troca para preservar as vozes que seriam retiradas da sessão. Lia termina a investigação com o registro recuperado. |

### Fase 1 · Textos jogáveis da v1.1

**CINE AURORA · O ingresso de Helena**

> Voltei ao Cine Aurora com o ingresso que minha mãe, Helena, guardou da última sessão. Ela era a projecionista. No verso, escreveu que trocaram o filme antes do fim.
>
> Quero recuperar o trecho original e entender por que ela guardou esse ingresso. Vou começar pelo projetor.

Na chegada à Cabine, a tela escura revela o cartão e a sala ao fundo em pouco mais de um segundo. **Continuar** ou **Enter** inicia a exploração assim que o jogador quiser.

#### Percurso da Cabine

| Trecho | Orientação e função |
|---|---|
| Chegada | O tapete termina diante do projetor. Lia usa o ingresso de Helena como ponto de partida e aprende a alternar a época. |
| Sala de projeção | A sinalização distingue a tela dos acessos ao fundo. No Passado, **Cabine** leva ao programa, à chave e ao primeiro fragmento. No Presente, **Registros** indica onde procurar a ficha opcional. |
| Área técnica | No Presente, **Acesso técnico** identifica a porta da chave. A placa do carrinho abre o **Corredor técnico**. Lia reproduz a sequência do programa, recupera o segundo fragmento e segue pela **Saída**. |

A descoberta é a confirmação de que o filme foi trocado deliberadamente. Vencer guarda a memória da sessão e libera a Bilheteria. A ficha opcional complementa a memória. A contagem de três minutos começa na placa.

Na ampliação da Cabine, a sala de projeção deve orientar Lia até a chave no Passado. No Presente, a área técnica deve oferecer espaço para contornar o carrinho e empurrá-lo até a placa antes de seguir pelo corredor liberado. [Percurso de referência](../Docs/VALIDACAO_7_CABINE.md)

**Programa da última sessão na v1.1**

> 1. Abertura · Estrela
> 2. Filme principal · Círculo
> 3. Encerramento · Lua
>
> Há uma anotação de Helena no rodapé.
> «O painel segue esta ordem.»

A investigação começa no projetor. O programa fica em um suporte na cabine do Passado e permanece consultável com **J** durante a tentativa. No Presente, Lia aciona a placa de pressão com o carrinho. O painel libera o segundo fragmento quando recebe a sequência certa. O HUD mostra o avanço da sequência e confirma a abertura. A vitória arquiva a ficha opcional se Lia a leu durante a tentativa. A primeira memória fica disponível no resultado e no menu **Memórias**.

Na v1.102, o programa de Helena lista as marcas dos rolos fora da ordem de operação. A placa no painel técnico do Presente dá a sequência das partes da sessão. Lia leva o programa de uma época para a outra e cruza os registros no painel. [Puzzles e dicas da Cabine](../Docs/VALIDACAO_8_DICAS_CABINE.md)

### Fase 1 · Ficha e memória recuperadas na v1.3

**Ficha de ocorrência**

> Às 22h17, a cabine informou a troca de rolo. A bilheteria separou um canhoto dos demais ingressos. O relatório entregue à administração registrou falha elétrica.

**Memória 01 · A sessão interrompida**

> A imagem salta para outro filme. A voz de Helena confirma que a troca foi deliberada. Antes do corte, ela deixa uma indicação. «Procure o canhoto na bilheteria.»

A memória revela o próximo passo da investigação e indica a bilheteria. A vitória repetida conserva a mesma entrada. Lia pode voltar à cabine e completar a ficha em outra tentativa.

### Fase 2 · Bilheteria e registro de Inês na v1.4

Lia leva a indicação de Helena à bilheteria. O canhoto ficou no balcão esquerdo do presente, enquanto o mapa estava exposto no guichê direito no passado. O canhoto localiza a sessão, a fila e o assento. O mapa mostra qual gaveta recebia os registros daquele trecho da fila B.

#### Percurso da Bilheteria

Na v1.94, a fila leva ao projetor num salão com guichês envidraçados. A passagem central leva ao arquivo de serviço e às gavetas da fila B. O canhoto no guichê esquerdo do Presente e o mapa no guichê direito do Passado apontam para o registro de Inês na gaveta central. [Bilheteria ampliada](../Docs/VALIDACAO_7_BILHETERIA.md)

| Trecho | Orientação e função |
|---|---|
| Fila | Dois divisores demarcam a chegada e deixam espaço para alcançar o projetor e contornar o atendimento pelos dois lados. |
| Guichês | Os guichês têm números fixos. No Presente, o guichê 1 à esquerda indica o **Canhoto**. No Passado, o guichê 2 à direita indica o **Mapa da fila B**. |
| Arquivo da fila B | A travessa e o piso marcam a passagem para o arquivo. No Presente, cada gaveta tem uma etiqueta de série. Lia associa o assento do canhoto à série do mapa e procura essa etiqueta no arquivo. |

O registro de Inês revela a retirada da lata às 22h17. Encontrá-lo registra a memória e libera a Manutenção.

**Bilheteria do Cine Aurora**

> Na cabine, Helena deixou a referência a um canhoto. Se Inês o guardou com os recebimentos daquela noite, o arquivo da bilheteria pode dizer por onde a lata passou.

**Pistas da versão atual.** A v1.103 identifica as gavetas por série. Os trechos abaixo registram o canhoto e o mapa da versão original. [Pistas e dicas da Bilheteria](../Docs/VALIDACAO_8_DICAS_BILHETERIA.md)

**Canhoto da última sessão**

> Cine Aurora · Sessão das 22h
> Fila B · Assento 04
>
> No verso, Inês anotou «Arquivar no corredor correspondente à fila B.»

**Mapa de assentos**

> Arquivo da fila B · Sessão das 22h
>
> Assentos 01 e 02 · Gaveta esquerda
> Assentos 03 e 04 · Gaveta central
> Assentos 05 e 06 · Gaveta direita

A série **C-42** corresponde ao assento 04 e identifica a gaveta central. A interação é oferecida quando Lia conhece as duas pistas. Uma escolha incorreta mantém a gaveta fechada e sugere consultar as pistas com **J**. Ao fim da abertura, Lia pode ler a pasta apoiada na bandeja. A leitura conclui a fase e libera a entrada no arquivo de memórias.

**Registro de retirada**

> Inês recebeu uma lata lacrada da cabine às 22h17, durante a projeção. Uma anotação de Helena pede que o quadro da manutenção seja conferido nesse mesmo horário.

A descoberta direciona Lia para a manutenção. A investigação da bilheteria avança pela leitura das pistas e pela escolha da gaveta. O jogador pode consultar as duas pistas com **J** e tentar outra gaveta depois de um erro.

### Fase 3 · Manutenção e registro de continuidade na v1.5

Lia vai à manutenção para verificar o horário indicado no registro de Inês. No Passado, Lia encontra um módulo reserva na bancada e o diagrama do circuito na área de consulta. O módulo viaja com Lia ao presente. Ela o instala no quadro, liga a origem **Cabine** ao destino **Corredor** e testa a continuidade. O resultado abre o compartimento. O HUD pede que Lia aguarde a tampa subir. Quando a tampa para, a folha das 22h17 aparece dentro do nicho à direita do quadro.

Na v1.95, a entrada de serviço leva à bancada no lado oeste e à consulta no lado leste. A área de consulta guarda o diagrama no Passado. Ao fundo, o conduíte do quadro conduz ao registro. [Manutenção ampliada](../Docs/VALIDACAO_7_MANUTENCAO.md)

#### Percurso da Manutenção

| Trecho | Orientação e função |
|---|---|
| Entrada e passagem de serviço | As faixas no piso levam do projetor às duas áreas de trabalho. O corredor central fica disponível nas duas épocas. |
| Bancada e consulta | No Passado, os rótulos identificam o **Módulo reserva** à esquerda e o **Diagrama** à direita. Lia pode consultar a pista antes ou depois de pegar o módulo. |
| Quadro e registro | No Presente, **Encaixe**, **Origem**, **Destino** e **Teste** identificam os comandos. O conduíte liga visualmente o quadro ao compartimento. Após o teste correto, **Linha ativa** confirma a energização. |

O registro de 22h17 confirma que a linha de serviço recebeu o comando da cabine. Lia guarda a confirmação e segue para o Depósito.

Na v1.104, Lia usa o horário das 22h17 para selecionar um ensaio do diagrama. As placas do quadro traduzem os códigos para os comandos. Os trechos de abertura e diagrama abaixo registram a versão original. [Pistas e dicas da Manutenção](../Docs/VALIDACAO_8_DICAS_MANUTENCAO.md)

**Quadro da manutenção**

> O registro de Inês marca 22h17. Vou recuperar um módulo no passado, alimentar o quadro do presente e conferir o que a cabine comandou naquele horário.

**Diagrama do circuito de serviço**

> Use o módulo reserva da bancada para alimentar o quadro.
>
> Origem · Cabine
> Destino · Corredor
>
> Ajuste os dois seletores e execute o teste de continuidade.

**Registro de continuidade · 22h17**

> Alimentação estável às 22h17. Um comando da cabine liberou o acesso de serviço ao depósito. Lia agora pode seguir o caminho que Inês usou para retirar a lata.

A leitura confirma a descoberta e salva o registro no arquivo de memórias. O texto aponta para o depósito como próximo ambiente da investigação.

### Fase 4 · Depósito e etiqueta de transferência

O registro da Manutenção leva Lia ao depósito. No Presente, duas caixas bloqueiam a passagem de serviço. No Passado, Lia lê o mapa da triagem e cruza os símbolos das caixas com os códigos nas placas das vagas. O HUD conta as caixas posicionadas e distingue uma caixa incompatível de uma obstrução no encaixe. A reposição traz as duas caixas de volta ao ponto de partida. **H** oferece ajuda opcional para a meta atual. [Pistas e dicas do Depósito](../Docs/VALIDACAO_8_DICAS_DEPOSITO.md)

Na v1.96, a triagem a oeste concentra o mapa e a reposição. As estantes numeradas guardam latas de filme aos lados da área de manobra. No Presente, a passagem de transferência conduz às marcas de Inês. [Depósito ampliado](../Docs/VALIDACAO_7_DEPOSITO.md)

#### Percurso do Depósito

| Trecho | Orientação e função |
|---|---|
| Triagem | Ao lado da chegada, o piso marca a área do mapa e da reposição. As duas estações ficam disponíveis no Passado. |
| Manobra e estoque | As faixas transversais marcam as duas fileiras. Lia observa os símbolos nas caixas e lê os códigos nas placas elevadas junto às estantes. |
| Passagem de serviço | No Presente, a entrada leva às duas marcas de Inês e à etiqueta. As caixas bloqueiam o percurso até Lia estacionar as duas no Passado. |

**Depósito do Cine Aurora**

> O quadro da manutenção indica que a cabine liberou o acesso ao depósito às 22h17. Vou seguir a rota de Inês e procurar a marca que ela deixou junto das caixas.

**Mapa de carga da triagem**

> Caixa com círculo · Vaga D-07
>
> Caixa com quadrado · Vaga D-12
>
> As placas indicam onde a carga era guardada. Depois de acomodar as duas caixas, confira a passagem no Presente.

**Etiqueta de transferência · 22h17**

> Lata lacrada encaminhada pela passagem de serviço. Inês marcou a rota com duas faixas no rodapé. A próxima pista está no corredor de serviço.

As caixas estacionadas no passado assumem as mesmas posições no presente. Quando as duas saem da passagem, Lia encontra as faixas no rodapé e lê a etiqueta ao fundo. A leitura salva a memória do depósito e dá a Lia um ponto de partida para investigar o corredor de serviço.

### Fase 5 · Corredor de Serviço e registro da saída lateral

A etiqueta do Depósito leva Lia ao corredor. No Passado, o posto de vigia guarda a lanterna e a ficha com a ordem da ronda. A porta principal está fechada. Lia leva a informação e a lanterna para o Presente. [Pistas e dicas do Corredor](../Docs/VALIDACAO_8_DICAS_CORREDOR.md)

A partir dessa descoberta, a lanterna acompanha Lia nas fases seguintes. O primeiro dos cinco slots é reservado à ferramenta. Lia começa cada fase de mãos vazias e pode equipar a lanterna quando precisar investigar um lugar escuro. Os rodapés do corredor apresentam esse uso antes de liberar a saída para a Sala 2.

Na v1.97, o posto de vigia antecede dois trechos em penumbra. A luz de emergência e a curva orientam a busca das marcas. A saída lateral abre para o vestíbulo da Sala 2, onde a ficha das 22h19 confirma o trajeto de Inês. [Corredor ampliado](../Docs/VALIDACAO_7_CORREDOR.md)

#### Percurso do Corredor de Serviço

| Trecho | Orientação e função |
|---|---|
| Posto de vigia | Um piso distinto marca a bancada à esquerda da chegada. As placas **Lanterna** e **Ficha de ronda** indicam as duas interações no Passado. |
| Curva de serviço | No Presente, a faixa faz a curva à direita. As placas identificam a curva e a saída principal interditada. Lia ilumina os rodapés e compara os símbolos com a ficha. |
| Saída lateral | A grade abre após registrar as três marcas. Atrás dela, Lia encontra o registro que indica a porta de serviço da Sala 2. |

**Corredor de Serviço**

> A etiqueta de Inês menciona duas faixas no rodapé. A luz do corredor mal alcança o chão. Se ela deixou um caminho para a saída lateral, preciso descobrir como enxergá-lo.

Lia consulta a **Ficha de ronda · Inês** com **J** depois da primeira leitura. A ordem anotada é duas faixas, cruz e V. O registro começa no rodapé direito antes da curva, retorna ao rodapé esquerdo perto do posto e termina depois da curva. A lanterna destaca os símbolos dourados no Presente e **E** registra a marca iluminada. As confirmações ficam verdes. A terceira abre a grade. **H** oferece ajuda opcional.

**Registro da saída lateral · 22h19**

> Saída principal interditada. Inês saiu pela grade lateral com a lata lacrada e entrou pela porta de serviço da Sala 2. O último rolo daquela sala ainda pode guardar uma imagem da entrega.

A leitura salva o registro no arquivo de memórias. Lia passa a procurar a imagem da entrega na segunda sala de exibição.

### Fase 6 · Sala 2 e o fotograma da entrega

Lia chega à sala pela pista deixada na saída lateral. No Passado, a ficha de Helena registra quando a entrega aconteceu em relação à saída de Inês e o tipo de lente usado na conferência. No Presente, as duas tabelas do console permitem deduzir os ajustes. [Pistas e dicas da Sala 2](../Docs/VALIDACAO_8_DICAS_SALA2.md)

Na v1.98, Lia encontra a ficha no posto de consulta à direita. Ao entrar no auditório, o console fica a oeste e a passadeira central leva ao melhor ponto para ver a tela inteira. O registro da entrega fica à direita da tela. [Sala 2 ampliada](../Docs/VALIDACAO_7_SALA2.md)

#### Percurso da Sala 2

| Trecho | Orientação e função |
|---|---|
| Consulta | No Passado, a faixa à direita da entrada leva à mesa de Helena. Lia lê a ficha e pode reabri-la com **J** junto ao console. |
| Console | No Presente, a tabela de lentes associa os nomes aos valores em milímetros. O índice do rolo relaciona os horários aos fotogramas. Os três comandos testam a combinação na tela. |
| Inspeção | A área mais larga no corredor central dá um ponto para observar a imagem. Após a revelação correta, a faixa e a placa do registro aparecem à direita. A leitura revela a testemunha que Lia deve procurar no Saguão. |

**Sala 2 · O último rolo**

> Inês entrou aqui com a lata lacrada. O último rolo ainda está no projetor, mas a lente e o fotograma foram trocados. Vou procurar no passado a ficha de ajuste que Helena usava.

**Ficha de projeção de Helena**

> A entrega ficou no rolo dois minutos antes da saída de Inês, registrada às 22h19.
>
> Usei a lente de conferência para rever a imagem. As tabelas do console registram as lentes e o índice do rolo.

No Presente, Lia cruza a ficha com as duas tabelas. Um fotograma incorreto mostra o corredor vazio. Com o fotograma da entrega e a lente incorreta, a imagem fica desfocada. **H** oferece ajuda a pedido. Os rolos giram e o obturador desliza antes de a imagem surgir. Quando os ajustes estão corretos, o registro fica disponível à direita da tela depois de completar a revelação. O fotograma mostra Helena passando a lata a Inês, com o relógio marcado às 22h17. Pela janela da porta, uma espectadora de casaco claro olha na direção da cabine.

**Fotograma 17 · 22h17**

> Helena entrega a lata lacrada a Inês antes da interrupção registrada. Ao fundo, uma espectadora de casaco claro olha para a cabine. Talvez alguém no saguão se lembre do que passou na tela depois da troca.

A imagem e a leitura são guardadas juntas em **Memórias**. A espectadora vista no fotograma orienta a próxima busca de Lia, no saguão.

### Fase 7 · Saguão e depoimento de Marta

Lia segue a pista da Sala 2 até o Saguão. A programação descreve os filmes. O relatório no Presente registra a versão comunicada ao público. No Passado, Marta, a espectadora de casaco claro, está perto dos bancos. O fotograma pode ser consultado com **J**. [Pistas e dicas do Saguão](../Docs/VALIDACAO_8_DICAS_SAGUAO.md)

Na v1.92, o salão de 18,40 × 20,00 m separa a espera de Marta a oeste e a galeria do relatório a leste. A comparação fica no eixo central antes do acesso administrativo. A Bomboniere tem fachada na galeria leste. Sua área de atendimento é proposta como complemento opcional à investigação, com um registro da retomada do atendimento após a troca do filme. [Saguão e Bomboniere](../Docs/VALIDACAO_7_SAGUAO.md)

Na v1.93, Lia pode cruzar a Bomboniere pelas duas passagens da galeria leste. No Passado, a segunda via da caixa menciona uma cliente que procurava as entrevistas após o reinício da projeção. Essa leitura complementa a investigação. [Bomboniere jogável](../Docs/VALIDACAO_7_BOMBONIERE.md)

#### Percurso do Saguão

| Trecho | Orientação e função |
|---|---|
| Recepção | O balcão à esquerda marca a chegada. O totem à direita apresenta os filmes nas duas épocas. A passadeira central liga o projetor às áreas de consulta. |
| Mural e espera | No Presente, uma faixa sai para o mural, do lado direito. No Passado, a faixa à esquerda leva aos bancos e a Marta. A foto ainda permite reconhecer o casaco claro. |
| Comparação e Administração | A mesa fica no eixo central, diante do acesso reservado. A porta identifica o setor. Depois de arquivar a contradição entre as fontes, Lia avança para lá pelo resultado. |

**Saguão · Duas versões**

> No fotograma da Sala 2, uma espectadora de casaco claro olha pela janela da porta. Vou procurar essa testemunha no Saguão e comparar o que ela viu com o registro da sessão.

**Fotograma da Sala 2**

> A testemunha de casaco claro aparece na janela à direita.

**Relatório ao público**

> A projeção voltou após uma falha elétrica. O documentário anunciado prosseguiu.

No Passado do Saguão, Marta mostra o ingresso dobrado ao conversar com Lia. O casaco claro retoma a pista visual do fotograma da Sala 2. [Marta no Saguão](../Docs/VALIDACAO_9_MARTA.md)

**Marta · Espectadora da Sala 2**

> A música voltou igual. Na primeira imagem depois da pausa, vi poltronas vazias sob a luz de emergência.

**Programa do Cine Aurora**

> Vozes do Aurora · entrevistas sobre o fechamento.
>
> Luzes do Aurora · curta que abre com a sala vazia sob a luz de emergência.

Na mesa do Presente, Lia cruza as três fontes e decide se o documentário continuou, a projeção terminou ou o curta entrou em seu lugar. Uma escolha incorreta permite reler as fontes e tentar de novo. **H** oferece ajuda opcional na mesa e durante a exploração.

**Depoimento de Marta · A troca de filme**

> Marta descreveu a abertura de Luzes do Aurora. O relatório dizia que o documentário continuou. O fotograma mostra a lata passando para Inês antes da interrupção. Na Administração, vou procurar a ordem de recolhimento.

O depoimento é guardado em **Memórias**. O próximo destino é a Administração, onde Lia poderá procurar a instrução de recolhimento do rolo.

### Fase 8 · Administração e a ordem de recolhimento

O depoimento de Marta leva Lia ao escritório. A ordem assinada antes da sessão fica sobre a mesa no Passado. No Presente, o controle da rede e o relatório de encerramento contam versões incompatíveis da interrupção. **J** abre os documentos consultados, inclusive no quadro. [Pistas e dicas da Administração](../Docs/VALIDACAO_8_DICAS_ADMINISTRACAO.md)

Na v1.99, a recepção leva ao salão dos dois documentos do Presente. No Passado, a mesa do escritório guarda a ordem de recolhimento. O quadro orienta a consulta e o pórtico leva ao gabinete de protocolos. [Administração ampliada](../Docs/VALIDACAO_7_ADMINISTRACAO.md)

#### Percurso da Administração

| Trecho | Orientação e função |
|---|---|
| Recepção | O mesmo modelo de balcão do Saguão identifica a área de chegada. A passadeira mantém o projetor no eixo do escritório. |
| Escritório | No Passado, a faixa à direita leva à decisão tomada antes da sessão. No Presente, duas faixas separam a prova de que a rede ficou estável e a versão entregue à Administração. |
| Cronologia e protocolo | No quadro ao fundo, Lia cruza o que foi decidido, o que aconteceu e o que foi relatado. A faixa à direita aparece junto à cópia revelada e orienta a leitura no armário. A nota de Inês indica o Arquivo Fechado. |

**Administração · A ordem de recolhimento**

> Marta reconheceu a abertura do curta que entrou no lugar das entrevistas. Os papéis da Administração podem esclarecer quando a retirada foi decidida e o que aconteceu com a rede elétrica.

**Ordem de recolhimento**

> Assinada às 21h40, antes da sessão das 22h. A cabine deve retirar o rolo de depoimentos e usar o reserva após o sinal de troca.

**Controle da rede**

> Extrato impresso às 22h31. A rede ficou estável das 22h17 às 22h19. O controle registrou a abertura da passagem de serviço às 22h17.

**Relatório de encerramento**

> Enviado às 22h26. Atribui a interrupção das 22h18 a uma falha elétrica e afirma que a mesma projeção voltou após o reparo.

No quadro **O que aconteceu primeiro?**, Lia distingue o período medido do horário de impressão. A cronologia reúne a ordem assinada, a medição e o relatório enviado. Uma escolha fora da sequência reinicia a ordenação. Depois dos três acertos, **O que os documentos sustentam?** pede a conclusão. A retirada foi planejada e a rede ficou estável. Uma hipótese incompatível conserva a cronologia. A hipótese sustentada pelos documentos aciona a gaveta. A pilha de protocolos se move com a bandeja. Ao fim da abertura, a faixa indica a posição de leitura. **J** consulta as fontes e **H** oferece ajuda opcional.

**Cópia do protocolo · Arquivo fechado**

> A ordem de retirada já existia antes da sessão. A rede estava estável durante a interrupção atribuída à falha elétrica. No protocolo, Inês deixou uma anotação: «Guardei a outra parte no arquivo fechado. Helena sabe onde procurar.»

O protocolo fica em **Memórias**. A anotação de Inês direciona Lia ao Arquivo Fechado.

### Fase 9 · Arquivo Fechado e a metade guardada

A anotação de Inês leva Lia ao arquivo. No Passado, a ficha de Helena na bancada à esquerda descreve relações entre os símbolos. No Presente, o leitor mostra a sequência das posições numeradas. [Pistas e dicas do Arquivo Fechado](../Docs/VALIDACAO_8_DICAS_ARQUIVO.md)

Na v1.100, Lia passa pelos fichários e encontra a ficha de Helena na mesa a oeste. As latas de matrizes e os estojos das cópias identificam os dois acervos. A estação de conservação ao fundo preserva o material separado por Inês. [Arquivo Fechado ampliado](../Docs/VALIDACAO_7_ARQUIVO.md)

#### Percurso do Arquivo Fechado

| Trecho | Orientação e função |
|---|---|
| Catálogo | No Passado, uma faixa sai da passadeira à esquerda e termina na bancada com a ficha de Helena. |
| Corredor de estantes | As estantes distinguem matrizes e cópias. No armário, os números identificam as posições que Lia compara entre as épocas. Os símbolos mudam de posição quando ela troca dois porta-rolos. |
| Leitor e compartimento | No Presente, a faixa à esquerda leva ao leitor. Quando a tampa libera o rolo, a faixa à direita e a placa Rolo B aparecem juntas. A lata guarda a segunda parte do filme, que segue para a projeção final. |

**Arquivo Fechado · A metade guardada**

> Inês deixou a outra parte do filme no Arquivo Fechado. Helena conhecia o procedimento de conferência do armário. Uma anotação dela pode explicar como liberar o compartimento.

**Ficha do armário · Anotação de Helena**

> Na leitura do armário, a barra fica entre as outras duas marcas. O círculo é lido antes do triângulo.
>
> Veja na placa do leitor em que ordem ele percorre as posições numeradas.

No Passado, Lia seleciona dois porta-rolos para trocá-los de posição. Uma luz verde indica a primeira seleção, que pode ser cancelada com **E** sobre o mesmo porta-rolos. A disposição aparece nas duas épocas. No Presente, o leitor verifica as posições **2, 3 e 1**. A leitura aceita **Círculo, Barra e Triângulo** nessa sequência. A tampa sobe pelas guias do compartimento. Quando ela para, Lia vê a faixa de aproximação e pode recolher o rolo B.

**Rolo B · A outra metade**

> «Lia, deixei o começo na cabine e Inês guardou aqui o resto. Juntos, os dois trechos devolvem a fala a quem estava na tela. Na última sessão, passe primeiro o rolo da cabine e depois este.» — Helena

A coleta registra o rolo B e a anotação de Helena em **Memórias**. A ordem dos dois rolos prepara a remontagem da projeção na Última Sessão.

### Fase 10 · A Última Sessão na v1.12

A última fase começa na sala principal do Aurora. Lia já tem o rolo B guardado no Arquivo Fechado. A anotação de Helena, consultável com **J**, indica que o rolo A deve ser exibido primeiro. No Passado, Lia recolhe o rolo A na bancada e escolhe a máscara que corresponde ao formato indicado no Presente. Em seguida instala os dois rolos e inicia a projeção. [Pistas e dicas de A Última Sessão](../Docs/VALIDACAO_8_DICAS_ULTIMA_SESSAO.md)

Na v1.101, o vestíbulo separa a chegada da preparação dos rolos. A passadeira, as cinco fileiras e os balizadores levam ao palco com cortinas e ao letreiro que identifica o cinema durante os depoimentos. [A Última Sessão ampliada](../Docs/VALIDACAO_7_ULTIMA_SESSAO.md)

#### Percurso de A Última Sessão

| Trecho | Orientação e função |
|---|---|
| Entrada da sala principal | O pórtico marca a passagem do projetor temporal para a área de preparação. A passadeira segue até a tela do Cine Aurora. Os corredores laterais permitem contornar a mesa e chegar à frente da sala. |
| Preparação no Passado | As faixas levam ao painel de alinhamento à esquerda e à bancada do rolo A à direita. Lia recupera o início do filme e usa a tabela de máscaras para configurar o feixe. |
| Montagem no Presente | A mesa identifica os encaixes, o comando de exibição e o formato dos depoimentos. A anotação de Helena dá a ordem A e B. O letreiro acima da tela identifica o cinema durante a exibição dos depoimentos recuperados. |

**A Última Sessão · Cine Aurora**

> O Arquivo Fechado guardava a segunda parte dos depoimentos. Falta o começo do filme. Vou buscar o primeiro rolo e levar os dois à mesma tela.

A exibição apresenta 23 segundos de leitura, com quatro fotogramas low poly e legendas. A câmera se move entre as fileiras voltada para a tela. A imagem de Orlando aparece aos poucos enquanto o obturador abre. O jogador pode pular ao epílogo.

**Rolo A · Orlando, operador**

> «Quando o motor engasga, a gente conta os quadros pelo som. Trabalhei vinte e três anos naquela cabine.»

**Rolo A · Marta, espectadora**

> «Meu pai me trazia aqui no domingo. Quando fechar, eu queria que alguém ainda pudesse ver como era.»

**Rolo B · Inês, bilheteira**

> «Pediram para recolher as entrevistas. Guardei a outra metade para que o depoimento de todo mundo chegasse até o fim.»

**Rolo B · Helena, projecionista**

> «Deixei o rolo de reserva rodando enquanto Inês levava a lata. A sessão de hoje termina com as vozes de vocês.»

**A Última Sessão · Projeção restaurada**

> Quando a luz da sala volta, Lia guarda o ingresso de Helena junto ao registro completo. As vozes que Helena e Inês preservaram voltam a fazer parte da história do Aurora.

Ao final da projeção, Lia guarda a memória ilustrada em **Memórias**. O depoimento de Helena revela como a cabine manteve a sessão em andamento enquanto Inês retirava o original. A exibição recomposta encerra a história da campanha. O epílogo oferece retorno ao menu e repetição da fase. O teclado começa com **Encerrar campanha** em foco.

## Jogabilidade

Desde a v1.40, se uma parede, móvel ou caixa da outra época ocupar o espaço de Lia, o projetor mantém a época atual. O aviso orienta o jogador a se afastar antes de tentar novamente.

Na Cabine, o objetivo distingue a inspeção do programa com **E** da coleta por contato. Depois de obter a chave ou o primeiro fragmento, aponta somente o item restante. O HUD indica que a tampa ainda está abrindo após a sequência correta. Lia recolhe o fragmento por contato pela frente do compartimento quando a tampa termina de subir.

O jogador explora a sala, identifica um caminho bloqueado, volta ao projetor, muda de época e usa o caminho disponível. O projetor é compartilhado entre os cenários. Cada estado do cinema pode mudar o que o jogador vê e por onde passa.

| Desafio | Ações planejadas |
|---|---|
| Cabine | Trocar para o passado, buscar a chave e o primeiro fragmento e usar a chave no presente para abrir o corredor técnico. |
| Corredor técnico | Contornar o carrinho pela direita e empurrá-lo até a placa. Atravessar a grade e reproduzir Estrela, Círculo e Lua no painel. Recolher o segundo fragmento do compartimento e alcançar a saída. |

A pontuação sobe uma vez por fragmento. Na fase de teste, ajustar o painel e reunir os dois fragmentos permite concluir a tentativa. A contagem regressiva começa quando o carrinho aciona a placa e pausa durante a leitura. Seu esgotamento causa derrota. A nova tentativa restaura posição, época, objetos, pista, pontuação e tempo.

Na `v0.3`, a cabine do passado contém a chave e o primeiro fragmento. A chave permanece com o jogador ao voltar ao presente e abre o acesso alternativo ao corredor. O carrinho e a saída estão no presente. O cronômetro começa em três minutos para acomodar a ida e a volta ao projetor.

A curva vai do cruzamento de pistas da Cabine até a comparação de fontes da Administração. O Arquivo pede uma dedução espacial, e A Última Sessão combina a preparação temporal com a montagem dos rolos. Os percursos em Play Mode passaram com e sem ajuda. [Curva e progressão das dez fases](../Docs/VALIDACAO_8_PROGRESSAO_CAMPANHA.md)

## Controles e interface

O progresso persistente registra conclusões e memórias. No menu principal, Continuar abre a primeira fase pendente pelo início, conforme o aviso exibido desde a v1.42. A seleção de fases exige a sequência anterior completa. Uma tentativa abandonada recomeça com seus objetos e pistas iniciais. A ficha opcional da Cabine já recuperada permanece nas memórias ao repetir a fase. O jogador pode avançar a partir do resultado de vitória, repetir a fase ou voltar ao menu. A Última Sessão encerra a investigação no epílogo já apresentado depois da projeção. Checkpoints dentro da fase serão avaliados após definir a duração dos mapas ampliados.

WASD ou setas movimentam o jogador. **Shift esquerdo** corre enquanto pressionado, **Espaço** pula e **C** agacha enquanto pressionado. O mouse controla a câmera. **E** troca o rolo quando a mira está sobre o projetor ou usa a chave na porta técnica. **Esc** abre o menu de pausa nas dez fases. Durante a pausa, a partida, o cronômetro e a projeção final ficam suspensos. **Continuar** retoma a atividade em curso. **Voltar ao menu principal** pede confirmação. **Cancelar** ou **Esc** devolve o foco à pausa. Confirmar encerra a tentativa atual e mantém as descobertas já salvas em **Memórias**. Em **Configurações**, o jogador pode escolher a resolução e alternar entre janela e tela cheia sem bordas, antes de iniciar uma fase ou durante a pausa. O jogo começa em Full HD, na qualidade **Padrão** com pós-processamento ligado. A qualidade **Econômica** reduz o custo de renderização. O jogador pode desligar bloom e vinheta em qualquer uma das duas qualidades. **Aplicar** guarda as escolhas. A mesma página permite ajustar de 0% a 100% o volume geral, o da trilha e o dos efeitos.

O HUD da fase exibe época atual, missão, próximo objetivo, pista, mira, ação disponível, pontuação e cronômetro. **J** consulta o programa depois da descoberta. **Enter** ou **Continuar** fecha a leitura. No menu principal, **Continuar** indica e abre a primeira fase ainda não concluída. **Selecionar fase** abre a grade das dez fases, indica os requisitos de desbloqueio e permite repetir as fases disponíveis. **Esc** fecha a grade e retorna à ação que a abriu. A campanha segue o progresso registrado em **Memórias**. **Novo Jogo** apresenta o efeito da confirmação no perfil. A partida confirmada começa com um plano pelo Cine Aurora e abre a leitura do ingresso de Helena. Enter pula o plano e Esc abre a pausa. **Cancelar** ou **Esc** fecha a confirmação e conserva o progresso. As telas de resultado permitem tentar novamente ou voltar ao menu. Na Cabine, a ação selecionada leva à Bilheteria após a vitória ou reinicia a tentativa após a derrota. Os HUDs, documentos e resultados usam Liberation Sans em TextMeshPro nas dez fases. No menu principal, **Créditos** apresenta a equipe e suas funções. Em **Memórias**, **PgUp** e **PgDn** trocam de página e **Esc** volta ao menu. **Configurações** reúne uma coluna de vídeo e outra de áudio. **Sair** encerra o jogo.

## Direção de arte e som

### Direção para a próxima revisão

O Presente deve ter a aparência de um cinema acolhedor. A paleta proposta usa tecidos vinho, madeira quente, latão e luz de marquise junto aos azuis de destaque. Cada ambiente deve revelar sua função pela arquitetura, pelo mobiliário e pelos objetos que as pessoas deixariam ali. A sinalização acompanha a circulação do público e da equipe. No Passado, a mesma arquitetura continua reconhecível em preto e branco por silhueta, textura, contraste e iluminação. A Cabine será a primeira proposta de composição para avaliação. [Revisão visual](../Docs/ROADMAP.md#revisão-visual-e-de-interface--retorno-do-jogador)

A reestruturação prevê uma Bomboniere com circulação própria, a ampliar junto ao Saguão quando as relações espaciais e narrativas forem definidas. O Corredor de Serviço será o trecho de terror em que a lanterna é necessária para ler o espaço e encontrar pistas. Objetivos comunicarão o que Lia precisa alcançar, com dicas opcionais graduais. As histórias já registradas das dez fases são a base para adaptar pistas, rotas e desafios.

Na v1.91, Lia chega por um hall com a ficha de ocorrência no balcão. O projetor fica junto à última fileira da sala de 24 poltronas. O acesso esquerdo do Passado leva ao programa, à chave e ao primeiro fragmento. O acesso direito do Presente leva ao carrinho. A grade separa a área de manobra do painel e do compartimento de Helena. [Cabine ampliada na campanha](../Docs/VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha)

### Lia

Lia usa jaqueta terracota com um emblema de latão, calça azul-ardósia e botas de trabalho. O cabelo curto assimétrico e a gola de malha definem a silhueta. Em primeira pessoa, os punhos da jaqueta e as mãos identificam a personagem junto aos objetos que ela manipula. A oscilação acompanha a marcha e diminui em repouso. A mão que segura a lanterna tem amplitude menor. Os gestos mostram o alcance de um controle, a reação à coleta e o manuseio da ferramenta. [Gestos e ferramentas de Lia](../Docs/VALIDACAO_9_GESTOS_LIA.md). [Locomoção de Lia](../Docs/VALIDACAO_9_LOCOMOCAO_LIA.md). [Ficha visual e modelo](../Docs/VALIDACAO_9_LIA.md)

### Direção implementada

Na v1.138, a luz de percurso indica os pontos de consulta e de trabalho nas dez fases. O Passado mantém o preto e branco, com penumbra no Depósito e na Manutenção. O Corredor de Serviço combina luz de emergência, fumaça e marcas reveladas pela lanterna. O relé do projetor e os próprios equipamentos dão sinais de funcionamento. [Validação e capturas](../Docs/VALIDACAO_ATMOSFERA_V1_138.md)

Na Cabine da v1.65, o Presente usa azuis luminosos com detalhes claros nos controles. O Passado usa tons de cinza, sombras bem definidas e névoa mais próxima. O cartão de entrada do Passado acompanha essa paleta. Os dois períodos usam cel shading com três faixas. A chave e os fragmentos se distinguem pelas formas e pelos tons. Estrela, círculo e lua continuam sendo os símbolos do painel. A prova visual usa o percurso e os acontecimentos já escritos para Lia.

O kit do Cine Aurora estabelece silhuetas facetadas, frisos metálicos e detalhes de latão. O coroamento do pórtico e a moldura de cartaz compartilham formas escalonadas. O estofado e os braços da poltrona definem a silhueta das fileiras. As bobinas abertas identificam a máquina na bancada. Na aplicação aos mapas, a forma e o contraste precisam identificar cada peça também em preto e branco.

Na Cabine, o pórtico marca a passagem aberta no Passado. No Presente, a estrutura caída continua visível no acesso e uma rebobinadeira antiga sobre o armário reforça que o local guardava registros da projeção. O cartaz da chegada e as três fileiras de poltronas aparecem nas duas épocas.

Na Bilheteria, o cartaz e as duas poltronas identificam a área de espera junto à entrada. A passadeira conduz aos guichês e o pórtico com a placa **Arquivo da fila B** indica o espaço de consulta ao fundo. A rebobinadeira sobre o armário do Presente distingue a área em que os registros eram guardados.

Na Manutenção, o pórtico e as faixas no piso levam à bifurcação entre a bancada e o diagrama. O cartaz na parede direita identifica a área de equipamentos. A rebobinadeira aparece ao lado do módulo na bancada do Passado, e o quadro de continuidade recebe luz fria no Presente.

No Depósito, o cartaz marca a entrada e a rebobinadeira sobre a estante esquerda reforça o uso antigo do espaço para guardar rolos. No Passado em preto e branco, quadrado e círculo identificam as caixas e as placas codificam as vagas. No Presente, o pórtico marca o começo da passagem para a etiqueta de transferência.

No Corredor de Serviço, o cartaz marca a entrada e a rebobinadeira situa a bancada do vigia no Passado. No Presente, as luzes frias acompanham a curva e o pórtico enquadra a saída lateral. As marcas junto ao piso continuam reveladas pela lanterna.

Na Sala 2, o pórtico e o cartaz anunciam a sala de exibição. As três fileiras usam as poltronas Aurora. A rebobinadeira sobre a mesa do Presente reforça o uso da sala para conferência dos filmes, e a passadeira conduz da área do console à observação do fotograma.

No Saguão, o pórtico anuncia a entrada, e o cartaz e as poltronas da direita situam a área de espera. No Passado, a rebobinadeira no balcão lembra o movimento dos rolos entre as salas. O foco sobre Marta destaca o casaco claro que aparece no fotograma. No Presente, o relatório e a mesa de comparação recebem focos azulados.

Na Administração, o pórtico marca o ponto em que o jogador reúne as três fontes da cronologia. No escritório do Passado, a rebobinadeira aproxima o trabalho burocrático da rotina de recolhimento de filmes. A gaveta no Presente encerra a investigação com a cópia do protocolo, que conduz ao Arquivo Fechado.

No Arquivo Fechado, o pórtico dá entrada às estantes de matrizes e cópias. A rebobinadeira na bancada situa a ficha de Helena entre os instrumentos usados para preservar os filmes. Triângulo, Círculo e Barra continuam sendo as referências para montar a ordem em preto e branco. O foco azulado do nicho destaca a lata quando a tampa abre no Presente.

Em A Última Sessão, o pórtico e as fileiras de poltronas retomam os elementos do Cine Aurora do início da campanha. No Passado em preto e branco, a rebobinadeira marca a preparação do rolo A. No Presente, a iluminação azul indica a mesa que recompõe a sessão, e a tela preserva o foco nos quatro depoimentos.

Ao trocar o rolo, **PASSADO** aparece em cinza na Cabine e em âmbar nas demais fases. **PRESENTE** aparece em azul sobre fundo frio. O título ocupa o centro da tela por cerca de 1,45 segundo e desaparece com uma redução gradual de opacidade. O HUD mantém a indicação da época durante a exploração. Pistas, resultados e a exibição final ficam livres do aviso.

Low poly com silhuetas geométricas, materiais de cor sólida e pouca textura. Nas fases que ainda usam a direção original, o Passado tem preenchimento âmbar e focos nas áreas em uso. O Presente usa focos frios e localizados para destacar os pontos de investigação. As sombras dos focos ajudam a distinguir o relevo dos objetos. Na Cabine, a tela muda com a época, e o projetor dourado e o carrinho ciano indicam onde interagir. No Corredor de Serviço, o foco frio ilumina a saída lateral, enquanto as marcas baixas dependem do feixe da lanterna.

Nos mapas com a paleta original, a imagem do Passado mantém bordas quentes e discretas, com névoa mais distante. No Presente, a vinheta azul-escura é mais marcada e a névoa fria aparece mais perto para separar os planos do cenário. O bloom reforça os pontos mais luminosos nas duas épocas. Os efeitos foram dosados para favorecer a leitura de pistas próximas e da projeção final.

A trilha Sala Vazia acompanha a fase em loop. No Passado, o pulso do motor e o ruído da película dão a sensação de uma cabine em funcionamento. No Presente, o ar atravessa a sala fechada. Cada fase tem seu próprio par de ambiências. A Manutenção usa um ronco elétrico mais presente, o Corredor de Serviço usa ar mais áspero e o Saguão tem uma textura mais aberta. O som de uma época cede lugar ao da outra em 0,85 s. O volume de Ambiência pode ser ajustado em Configurações durante o jogo ou no menu principal. A troca de rolo reproduz um efeito curto a partir da carcaça e faz os dois rolos girarem em sentidos opostos. As marcas de referência nas faces ajudam a acompanhar a posição, a aceleração e a parada. Na Cabine, o estalo da fechadura confirma o uso da chave e o raspar metálico acompanha a porta técnica. Com o carrinho sobre a placa, a grade sobe com uma sequência de batidas mais pesadas. Esse som também marca a abertura da saída lateral no Corredor de Serviço. As duas animações têm início, movimento intermediário e posição aberta definidos por keyframes. A trilha, o efeito de troca, as ambiências e os sons de abertura foram sintetizados para o projeto. Na Sala 2 e em A Última Sessão, a luz nas primeiras fileiras cresce com a imagem e ajuda a mostrar que a projeção entrou em funcionamento.

Lia usa calçados que batem de forma seca no piso do cinema. A corrida aumenta o ritmo e a intensidade dos passos, enquanto agachar deixa o som mais baixo. Cada superfície usa quatro variações curtas. Madeira, passadeira e metal mudam o timbre quando Lia atravessa uma área marcada. O concreto usa a batida seca do conjunto original. A impulsão do salto tem um atrito breve, e o retorno ao chão tem uma batida mais grave. Quedas mais rápidas produzem um impacto mais forte.

Um tilintar metálico confirma que Lia pegou a chave. Os fragmentos têm um clique seguido de um tom suave e usam a mesma assinatura sonora nas duas épocas.

No painel da Cabine, notas graves e descendentes acompanham o reinício de uma sequência incorreta. Três notas ascendentes marcam a restauração da projeção e a abertura do compartimento. Ao sair com o trecho recuperado, Lia ouve uma frase mais longa que resolve em acorde. Quando o tempo acaba, as notas descendem até uma batida grave.

## Relíquia do Saguão

A Bomboniere guardava fichas de cortesia para quem voltava ao balcão em dias de sessão. No Passado, uma anotação no recibo informa onde ficou uma delas. A ficha é opcional e rende a conquista oculta **Além do balcão**. A investigação de Marta continua a exigir as mesmas três fontes. A descoberta é registrada no perfil. O mesmo painel reúne os marcos Primeira memória, Pelos bastidores, A Última Seção e Acervo completo, com o melhor progresso de cada um.

## Equipe

| Integrante | Responsabilidades |
|---|---|
| Igor Filipi Teixeira de Oliveira | Game design, arte 3D, animação, level design e áudio |
| Heloisa | Áudio, QA e programação |
| Isaac | QA e programação |
| Amanda | Produção |

## Referências e decisões

- Base técnica e visual do protótipo: template Universal 3D da Unity. A adaptação do projeto é a troca de época que muda a passagem disponível dentro de uma mesma fase.
- 12/11/2026 · `v0.1`. Primeira pessoa, duas épocas e uma sala de cinema para validar a mecânica. Direção low poly definida.
- 12/11/2026 · `v0.2`. Dois fragmentos, dois minutos e um carrinho que libera a grade animada.
- 12/11/2026 · `v0.3`. Percurso da chave e do carrinho integrado, três minutos por tentativa e clips editáveis para a porta e a grade.
- 12/11/2026 · `v1.0`. Escopo fechado após o retorno positivo sobre a beta. Os dois desafios, a direção low poly e as animações de porta e grade integram a versão oficial.
- 12/11/2026 · `v1.1`. Introdução de Lia e Helena, arco narrativo das dez fases e primeira pista consultável no protótipo.
- 12/11/2026 · `v1.2`. A ordem do programa passa a abrir o compartimento de Helena no presente. A primeira exploração fica livre do cronômetro até a placa energizar o painel.
- 12/11/2026 · `v1.2.1`. Corrida, salto e agachamento integrados. O fragmento de Helena pode ser alcançado pela frente da caixa após a abertura.
- 12/11/2026 · `v1.3`. Vitória libera a memória da sessão e o menu permite consultar o arquivo. A ficha de ocorrência acrescenta o horário da troca e o relato oficial de falha elétrica.
- 12/11/2026 · `v1.4`. A memória da cabine libera a bilheteria. O canhoto e o mapa levam à gaveta central e ao registro de Inês.
- 12/11/2026 · `v1.5`. O registro de Inês libera a manutenção. O circuito recomposto esclarece o comando da cabine às 22h17 e indica o depósito.
- 12/11/2026 · `v1.6`. O depósito mostra como deslocar objetos em uma época altera o percurso na outra. A etiqueta de Inês aponta para o corredor de serviço.
- 12/11/2026 · `v1.7`. Lia segue as marcas de Inês com a lanterna e encontra o registro que aponta para a Sala 2.
- 12/11/2026 · `v1.8`. A projeção da Sala 2 recupera a entrega às 22h17 e indica uma testemunha para a investigação no saguão.
- 12/11/2026 · `v1.9`. O depoimento de Marta confirma a troca da projeção e indica a Administração como próxima etapa.
- 12/11/2026 · `v1.10`. Os documentos da Administração situam a ordem de retirada antes da sessão e levam Lia ao Arquivo Fechado.
- 12/11/2026 · `v1.11`. Lia recupera o segundo rolo e descobre a ordem de projeção deixada por Helena.
- 13/11/2026 · `v1.12`. Lia reúne os dois rolos, exibe os depoimentos e encerra a campanha no Cine Aurora.
- 13/11/2026 · `v1.12.1`. A navegação por teclado fica restrita às páginas e aos controles de Memórias enquanto o arquivo está aberto.
- 13/11/2026 · `v1.13`. A troca de rolo recebe um título animado e cores distintas nas dez fases.
- 13/11/2026 · `v1.14`. As luzes quentes e frias do cenário passam a acompanhar a troca de rolo nas dez fases.
- 13/11/2026 — `v1.15`. Vinheta, bloom e névoa reforçam a identidade de cada época nas dez fases.
- 13/11/2026 — `v1.16`. Os rolos do projetor temporal passam a girar a cada troca de época.
- 13/11/2026 — `v1.17`. A entrada gradual da imagem marca a recuperação do fotograma na Sala 2.
- 13/11/2026 — `v1.18`. A entrada gradual do primeiro fotograma marca o início da exibição final.
- 13/11/2026 — `v1.19`. O menu de pausa passa a acompanhar as dez fases.
- 13/11/2026 — `v1.20`. A pausa recebe ajustes de resolução e modo de exibição persistentes.
- 13/11/2026 — `v1.21`. A qualidade gráfica e o pós-processamento passam a ter controles independentes.
- 13/11/2026 — `v1.22`. As configurações passam a ter volumes geral, de música e de efeitos separados.
- 13/11/2026 — `v1.23`. O menu principal e o de pausa passam a oferecer a mesma página de configurações.
- 13/11/2026 — `v1.24`. O menu principal ganha um atalho para a próxima fase da campanha.
- 13/11/2026 — `v1.25`. O jogador pode reiniciar a investigação pelo botão **Novo Jogo**.
- 13/11/2026 — `v1.26`. O menu principal passa a exibir os créditos e a oferecer uma saída do jogo.
- 13/11/2026 — `v1.27`. A abertura nomeia o Cine Aurora e apresenta a motivação de Lia antes da exploração.
- 13/11/2026 — `v1.28`. Cada época recebe uma ambiência própria, compartilhada pela campanha.
- 15/11/2026 — `v1.29`. Sons mecânicos reforçam a abertura de passagens na Cabine e no Corredor de Serviço.
- 15/11/2026 — `v1.30`. A caminhada, a corrida e o agachamento passam a ter cadências e intensidades próprias.
- 15/11/2026 — `v1.31`. Lia ganha sons distintos de impulsão e aterrissagem.
- 15/11/2026 — `v1.32`. Chave e fragmentos ganham confirmações sonoras de coleta na Cabine.
- 15/11/2026 — `v1.33`. O painel de projeção sinaliza por som a ordem incorreta e a solução.
- 15/11/2026 — `v1.34`. O desfecho da Cabine recebe sons distintos para vitória e derrota.
- 15/11/2026 — `v1.37.1`. O empurrão por contato segue a direção em que o jogador tenta andar.
- 17/11/2026 — `v1.38`. Auditoria documental; escopo atual corrigido para dez fases e nova direção artística/narrativa registrada como planejamento. Histórias e comportamentos existentes preservados; testes em Unity pendentes.
- [Guia de Desenvolvimento 3D com Unity — UNITRI](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html)
- [Créditos e instruções de execução](../README.md)
