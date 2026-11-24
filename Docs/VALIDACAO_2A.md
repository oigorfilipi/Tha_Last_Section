# Validação 2A — Cabine e Depósito

Registro de 17/11/2026. Base de gameplay `098c42d` (`1.37.1`), com a auditoria `0bd7360` (`v1.38`). Escopo autorizado: movimento, colisões, carrinho e placa da Cabine, caixas, vagas e reposição do Depósito. Os resultados do Play Mode da v1.76.1 estão na seção a seguir.

## Retorno da Cabine em v1.76.1

Em 23/11/2026, no projeto principal, o jogador chegou à Cabine e relatou que o carrinho não saía do lugar ao tentar empurrá-lo para a placa. O prefab recebeu o material físico **Rolagem do carrinho** no BoxCollider. Ele usa atrito estático de 0,12, atrito dinâmico de 0,10 e combinação pelo menor valor. A causa exata da falha ainda precisa ser confirmada em jogo.

A inspeção comparou o prefab com a v1.76 e confirmou a referência do material, o Rigidbody dinâmico, a massa e o vínculo da placa com aquele carrinho. Uma estimativa com contato contínuo verificou margem de força para o percurso. Os 95 scripts compilaram para Editor e Player. Passaram os 36 ensaios isolados da Cabine, os 28 do Depósito e as asserções de regressão da campanha.

No reteste de 23/11/2026, o jogador confirmou que o carrinho se moveu e a grade abriu. O Editor importou o material físico antes da sessão que carregou a Bilheteria. Em outro teste manual, o jogador deixou o cronômetro zerar e confirmou **03:00** e **0/2** após selecionar **Tentar novamente**. A posição do carrinho, o estado da grade após repetir e a reposição no Depósito ainda precisam ser conferidos. [Registro da campanha](VALIDACAO_CAMPANHA_V1_76.md#sessão-em-play-mode)

## Regressão da Cabine na v1.85

A inspeção conferiu as entradas WASD/setas, mouse, Shift esquerdo, Espaço, C e E vinculadas ao prefab do jogador. A mira mantém alcance de 3 m. A relação entre o Rigidbody do carrinho e o trigger da placa foi conferida novamente. Os 36 ensaios isolados da Cabine passaram, incluindo ordem de coleta, resultado, derrota, repetição e avanço. A configuração da Cabine e os scripts de controle e empurrão foram preservados. A execução física dessa versão continua pendente. [Correção da Bilheteria](VALIDACAO_2C3_BILHETERIA.md#sincronização-da-gaveta-na-v185)

## Recuperação e mira na v1.86

O jogador reproduziu o encurralamento ao empurrar o carrinho contra as paredes do fundo e da direita. A simulação da geometria confirmou a posição aproximada de X 5,43 m e Z 6,91 m, com as duas faces de empurrão inacessíveis à cápsula. O carrinho tem **[E] Repor carrinho** depois de sair da posição inicial. A ação exige espaço livre no destino, zera as velocidades, conserva a tentativa e fica indisponível depois de acionar a placa.

O jogador confirmou a primeira reposição e relatou pontos sem resposta ao mirar. O BoxCollider sólido tem 0,89 m de altura e a caixa de filme alcança 1,02 m. A cena ganhou uma área de interação configurável de 1,02 × 1,08 × 0,90 m. A mira compara a distância da área com o primeiro impacto sólido. A placa usa o collider físico do carrinho para disparar a grade e o cronômetro.

| Caso | Procedimento e resultado esperado |
|---|---|
| Repor depois de encurralar | No Presente, pressione W para empurrar o carrinho para o canto do fundo à direita. Aponte para a caixa de filme de cima ou para a lateral. Use **E** e confira o retorno à posição inicial. |
| Destino ocupado | Com o carrinho deslocado, fique sobre a posição inicial. Mire e tente repor. O carrinho permanece onde está e o aviso pede para se afastar. Livre o destino e repita. |
| Proteção da interação | No Passado, a área fica inativa. Uma parede sólida na frente do carrinho bloqueia a mira. Quando a placa dispara, a opção de reposição desaparece. O relógio começa e a grade abre como na rota original. |

Passaram 11 verificações isoladas de reposição e placa, nove da mira, 36 da Cabine e 53.367 asserções da campanha. Foram conferidas a regulação do alcance de 3 m, as referências da cena e a compilação dos 96 scripts. A mira ampliada e a ativação física da placa ainda precisam ser confirmadas em Play Mode na versão final da correção.

## Agachamento e colisões na v1.87

O prefab `Jogador` configura cápsula de 1,78 m em pé, 1,06 m agachada, raio de 0,34 m e margem de colisão de 0,04 m. A consulta anterior atingia 1,74 m na vertical. O ensaio reproduziu a tentativa de levantar sob um obstáculo a 1,76 m. Também reproduziu o pivô da câmera acima da cápsula no primeiro quadro ao agachar.

O `FirstPersonController` verifica até o topo da cápsula em pé, com a folga lateral da margem de colisão. A consulta desconsidera triggers, colliders da própria personagem e pares ignorados pela configuração de colisão. O pivô baixa junto com a cápsula até seu limite superior e volta gradualmente à altura normal ao levantar.

Os 96 scripts compilaram para Editor e Player. O ensaio isolado, com o controlador real e a física simulada, passou de 6 para 12 casos aprovados. Incluiu caminhada, corrida, salto, pés na mesma altura ao alternar postura, impedimento sob o obstáculo, liberação após sair e retorno da câmera.

Também passaram 11 casos de reposição e placa, nove da mira, 12 da gaveta da Bilheteria, 36 da Cabine e 53.367 asserções da regressão isolada da campanha.

### Validação pendente no Play Mode

1. Abra `Assets/TheLastSection/Scenes/CinemaPrototipo.unity` e clique em **Play**. Em área livre, teste WASD, Shift esquerdo, Espaço e C. Segure C enquanto se move. A câmera baixa, a caminhada desacelera e Espaço fica sem efeito nessa postura.
2. Durante o Play Mode, abra a pausa com Esc. Na Hierarchy, use **GameObject → 3D Object → Cube**. Deixe o cubo na raiz, com o BoxCollider padrão. No Inspector, use Scale **(2, 0.2, 2)**, Position Y **1.86** e posicione X/Z sobre um trecho livre do piso perto da personagem. A face inferior fica a 1,76 m do piso.
3. Retome a partida. Segure C, vá até o centro sob o cubo e solte C. A personagem deve permanecer agachada. Saia para a área livre e confira se ela levanta e a câmera sobe. Encerre o Play Mode para descartar o cubo.
4. No Presente, empurre o carrinho, confira **[E] Repor carrinho** mirando a caixa de filme e as bordas, depois leve o carrinho à placa. A grade deve abrir e o cronômetro deve iniciar. Confira o Console após o teste.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Integridade da base | 101 arquivos relevantes conferidos por SHA-256 contra o inventário da auditoria, sem diferença. Inclui scripts, as duas cenas, os prefabs envolvidos, ações de entrada e configurações de física/tempo. |
| Compilação C# | Roslyn compilou 91 scripts próprios com 349 referências da instalação da Unity, nas configurações Player e `UNITY_EDITOR`. |
| Entrada do jogador | Mapa Player ligado ao prefab Jogador. Conferidos WASD, Shift esquerdo, Espaço, C e E, além da configuração de cápsula, velocidades e salto. |
| Carrinho e placa | O carrinho tem Rigidbody dinâmico e collider sólido. A placa é trigger, aponta para a instância correta do carrinho e tem referências à grade, ao Animator e à tentativa de 180 s. A folga nominal inicial entre carrinho e parede direita é de 1,06 m, com cápsula de 0,68 m de diâmetro. Essa medida vale para a posição inicial serializada. |
| Caixas e reposição | Cada vaga é trigger e aponta para seu próprio Rigidbody no Passado e para a contraparte no Presente. As caixas começam nas mesmas posições nas duas épocas e seus indicadores começam desligados. O botão de reposição tem collider sólido para a mira e aciona as duas vagas pelo estado do Depósito. |
| Inicialização Unity 6000.6.6f1 | Em uma cópia com nome de produto próprio para isolar os dados de teste, o Editor em linha de comando registrou conexão recusada com o cliente de licenciamento. Uma tentativa mais longa registrou `Timed-out after 60.00s, waiting for Licensing to initialize`. O Editor não chegou a abrir uma cena. |

A compilação e as verificações acima cobrem configuração e código. Caminhada, agachamento, resposta dos Rigidbodies, gatilhos e conclusão das fases aguardam execução. A sessão não determinou a causa da indisponibilidade do serviço de licenciamento. Nenhum defeito de gameplay foi reproduzido e não houve correção de código, cena ou prefab nesta entrega. Os relatos de empurrão e de possível encurralamento continuam abertos para reprodução.

## Roteiro manual na Unity

Abra o projeto no Unity Hub com a versão **6000.6.6f1**. Para os testes que gravam conclusão, use uma cópia de teste com `Product Name` diferente, por exemplo `TLS-2A-Teste`. As pastas `Assets` (com `.meta`), `Packages` e `ProjectSettings` são suficientes para abrir a cópia. Mantenha o save pessoal fora dos ensaios de vitória e Novo Jogo.

Abra `Assets/TheLastSection/Scenes/CinemaPrototipo.unity` e pressione Play. Feche o cartão inicial e clique na aba Game para capturar o mouse. Para o Depósito, abra `Assets/TheLastSection/Scenes/Deposito.unity` diretamente no Editor e feche a leitura inicial. O passo a passo narrativo está no [README](../README.md).

| Caso | Ação na aba Game | Resultado esperado | Registro desta entrega |
|---|---|---|---|
| 2A-01 · Movimento | Caminhe com WASD, segure Shift esquerdo e pressione Espaço em piso livre. Segure C ao caminhar, solte C e tente pular enquanto agachado. | Corrida anda mais rápido, salto termina no chão, agachamento abaixa câmera e cápsula e reduz velocidade. A ação de pular fica indisponível enquanto agachado. | Pendente de Play Mode |
| 2A-02 · Colisão | Caminhe contra a parede e salte perto dela. Agache junto a um obstáculo baixo, solte C e saia para uma área livre. Se não houver um vão baixo adequado na cena, faça esse caso com um cubo de teste só na cópia. | Jogador fica do lado correto da parede, pousa no piso, permanece agachado sob o bloqueio e se levanta ao sair. | Pendente de Play Mode |
| 2A-03 · Porta e placa | Leia o programa e pegue chave e fragmento no Passado. No Presente, abra a porta técnica com E. Caminhe e pule sobre a placa sem o carrinho. | A porta exige a chave. Apenas o carrinho ativa a placa, a grade e o relógio. | Pendente de Play Mode |
| 2A-04 · Empurrão | No Presente, fique entre o carrinho ciano e a parede direita, vire para a placa e pressione W contra ele. Faça tentativas separadas com caminhada e corrida. | O carrinho responde ao contato, alcança a placa, abre a grade e inicia a contagem uma vez. A grade permanece aberta após retirar o carrinho, conforme a regra atual. | O jogador confirmou movimento e abertura da grade na v1.76.1. Caminhada versus corrida e retirada ainda pendentes. |
| 2A-05 · Recuperação | Antes da ativação da placa, encurrale o carrinho no canto do fundo à direita. Mire na caixa de cima e depois na lateral. Use E para repor. | A opção aparece nas faces visíveis e o carrinho volta à posição inicial se houver espaço. A seguir, complete o empurrão à placa. | Encurralamento e primeira reposição confirmados pelo jogador. Mira ampliada pendente. |
| 2A-06 · Caixas e vagas | No Passado do Depósito, empurre as caixas pelas laterais. Em uma tentativa, leve uma à vaga da outra. Reponha e leve cada caixa à vaga correta. | A errada não conta. As corretas encaixam, ficam fixas e atualizam o painel uma vez cada. Com 2/2, a troca para o Presente mostra os volumes fora da passagem. | Pendente de Play Mode |
| 2A-07 · Reposição | No Passado, mire no comando à esquerda da entrada e pressione E após mover uma caixa e novamente após estacionar as duas. Troque para o Presente após repor. | A mira mostra `[E] Repor as duas caixas`. O painel volta a 0/2, as caixas retornam às posições iniciais, os indicadores apagam e as contrapartes bloqueiam a passagem novamente. É possível empurrar e encaixar outra vez. | Pendente de Play Mode |
| 2A-08 · Vitória e reinício | Passe pela grade, tente uma sequência errada e faça Estrela → Círculo → Lua. Recolha o fragmento pela frente do compartimento, confira 2/2 e atravesse a saída. Em seguida, use Tentar novamente. | Vitória, pontuação sem duplicação, memória e desbloqueio da Bilheteria no save de teste. Ao reiniciar: 0/2, relógio em 03:00 parado, carrinho na posição inicial, grade fechada e pistas a descobrir. | Pendente de Play Mode |
| 2A-09 · Derrota e reinício | Ative a placa em outra tentativa, abra a leitura com J, confirme a pausa e feche. Aguarde a contagem chegar a zero e use Tentar novamente. | A leitura congela a contagem. Ao esgotar o tempo, aparece derrota. Reiniciar restaura os mesmos estados iniciais do caso anterior. | Derrota e retorno a **03:00** e **0/2** confirmados pelo jogador na v1.76.1. Pausa da leitura e estado físico pendentes. |

Em caso de falha, anote a cena, o caso, a sequência de ações, o esperado e o observado. Para carrinho ou caixas, inclua época, ângulo do empurrão e posição no Inspector. Guarde a primeira mensagem de erro associada do Console, se houver.

O resultado dos casos em jogo determina se há correção a aplicar à etapa 2A. A próxima tarefa do Roadmap é **2B.1 · Segurança temporal**, condicionada à validação de 2A e à autorização do usuário.
