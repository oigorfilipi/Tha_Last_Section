# Circulação da Cabine jogável

Verificação de referência da etapa 7 da reestruturação, registrada em 24/11/2026. O mapa verificado é `Assets/TheLastSection/Scenes/CinemaPrototipo.unity`, a primeira fase da campanha.

As medidas da planta anterior correspondem à tag `v1.90`. Na versão atual, o comando verifica a [Cabine ampliada na campanha](#cabine-ampliada-na-campanha).

## Resultado da inspeção

| Trecho | Resultado em simulação |
|---|---|
| Chegada e projetor | A cápsula de 1,78 m de altura e 0,34 m de raio chega à frente do equipamento nas duas épocas. |
| Passado | A rota pela sala de projeção chega ao volume de coleta da chave da cabine. |
| Presente e porta técnica | A porta fechada impede o acesso por esse vão. Na posição final do clip, a cápsula alcança a área técnica e passa atrás do carrinho. |
| Carrinho e placa | A folga horizontal entre o carrinho e a parede direita é de aproximadamente 1,06 m na posição inicial. O volume do carrinho percorre 1,90 m em linha reta até sobrepor o gatilho da placa. |
| Grade e saída | A grade fechada bloqueia o corredor. Aberta, permite atravessar do lado técnico até o gatilho de saída. |

A inspeção resolveu posições, ativações e colisores de caixa da cena e dos prefabs. O ensaio amostrou os trajetos em passos de até 5 cm. A rota escolhida da grade até a saída tem folga lateral mínima estimada de 7 cm além da cápsula. Esse valor descreve a rota amostrada e deve ser conferido durante a ampliação.

## Como repetir no Unity Editor

1. Com o Play Mode desligado, execute **The Last Section → Cabine jogável → Validar circulação**.
2. O menu usa uma cópia temporária de `CinemaPrototipo`, alterna os conjuntos das épocas e amostra os clips de abertura vinculados aos Animators. Ele verifica a sobreposição dos colisores nos pontos do trajeto. A cena aberta para edição e os dados da campanha ficam intactos.
3. O Console e `Logs/CirculacaoCabine.log` mostram `CABINE_CIRCULACAO_OK` quando as verificações passam. Em caso de falha, o registro identifica o trecho, o colisor quando aplicável e a posição da amostra.

O código compilou com as referências da Unity 6000.6.6f1 e o assembly de gameplay do projeto. O usuário executou o comando em 24/11/2026 e confirmou o resultado. O Console e `Logs/CirculacaoCabine.log` registraram `CABINE_CIRCULACAO_OK` e o deslocamento de 1,90 m.

## O que conferir em Play Mode

Em 24/11/2026, o log da Unity registrou a abertura de `CinemaPrototipo` e a entrada em Play Mode. O jogador confirmou que empurrou o carrinho, abriu a grade e passou. A conclusão pela saída e a checagem detalhada de câmera, mira e reposição ficam para o roteiro abaixo.

1. No Editor, abra a cena **CinemaPrototipo** e entre em Play Mode. Alcance o projetor, troque para o Passado e recolha a chave.
2. Volte ao Presente, aproxime-se da porta técnica, use a chave e atravesse depois da abertura. Confira se a câmera acompanha a personagem ao agachar e se há espaço para voltar a ficar em pé.
3. Dê a volta pelo lado direito do carrinho e empurre-o à esquerda até a placa. Confirme a mira na caixa e nas bordas, a abertura da grade e o início do cronômetro. Antes de ativar a placa, teste a reposição com o carrinho encostado na parede direita e também no fundo.
4. Após ativar a placa, atravesse a grade, complete o puzzle e chegue à saída. Registre qualquer ponto de bloqueio, o período e o controle usado.

A simulação e o comando do Editor verificam o espaço geométrico. A execução em jogo estabelece a referência da v1.90 para comparação durante o primeiro blockout.

## Cabine ampliada na campanha

A v1.91 integra a [planta da Cabine ampliada](Planta_Cabine_Ampliada.png) à primeira fase. Abra `Assets/TheLastSection/Scenes/CinemaPrototipo.unity` ou comece pela Cabine no menu. Na Hierarchy, **Cenário compartilhado** contém a chegada, a sala de projeção, a área técnica e as coberturas. **Versões do cinema** reúne os acessos e objetos de cada época.

- O hall leva ao projetor, à esquerda do corredor central. A ficha de ocorrência fica no balcão da chegada. A sala tem quatro fileiras de seis poltronas.
- No Passado, o acesso esquerdo leva ao programa, à chave e ao primeiro fragmento. O retorno ao projetor permite trocar de época.
- No Presente, a porta à direita da tela leva à área de manobra. A folga lateral direita é de 1,93 m na posição inicial do carrinho. O deslocamento nominal até o centro da placa é de 1,90 m.
- Depois da grade, o painel fica junto à divisória. O compartimento de Helena fica próximo, e a saída está sinalizada junto à parede do fundo. A v1.91 reaproveitou os clipes de abertura. A v1.117 revisou a porta e a grade com seis chaves cada. [Aberturas da Cabine](VALIDACAO_9_PORTA_GRADE_CABINE.md)

### Verificações executadas

- A inspeção da cena conferiu 24 poltronas, 66 GUIDs externos e os vínculos locais. A simulação em passos de até 5 cm confirmou a circulação e o movimento nominal do carrinho.
- A Unity 6000.6.6f1 abriu o blockout em uma cena temporária na cópia Windows. A checagem encontrou cinco grupos de raiz, um jogador e os scripts referenciados.
- O comando **The Last Section → Cabine jogável → Validar circulação** registrou `CABINE_CIRCULACAO_OK` na cena da campanha. A checagem nativa usou a cápsula do jogador, as poses finais dos clips e os volumes de gatilho.
- O ensaio em Play Mode numa cópia Windows com perfil próprio registrou `CABINE_PLAY_OK`. Passaram a mira da ficha, do projetor, do programa, da porta e dos três botões, as coletas por contato, o empurrão físico pelo controlador, a reposição, o gatilho do carrinho, as sequências incorreta e correta, a memória e o carregamento da Bilheteria. Ao carregar novamente a Cabine, o relógio voltou a 03:00, os fragmentos a 0/2 e o carrinho voltou à posição inicial. O ensaio posicionou o jogador nos pontos de interação e usou a física real nos contatos e no empurrão.
- As capturas nativas em Direct3D 11, a 960 × 540, mostraram o Presente azulado e o Passado em preto e branco nos perfis PC e Mobile. As imagens gravadas são do perfil PC. [Presente](Cabine_Ampliada_Presente.png) · [Passado](Cabine_Ampliada_Passado.png)
- O Editor registrou uma exceção no indexador de busca da cópia temporária durante a partida. A fase continuou e o roteiro automatizado chegou ao fim. O percurso contínuo com teclado e mouse, a escuta e a build Windows seguem para a validação de jogo.

### Roteiro de Play Mode

1. Troque o rolo, passe pelo acesso oeste e leia o programa. Se estiver junto à base do suporte, faça a leitura pelo corredor à direita dele. Colete a chave e o primeiro fragmento, volte ao projetor e retorne ao Presente.
2. Abra a porta com a chave. Contorne o carrinho pela direita, teste a reposição antes da placa e empurre-o até abrir a grade. Confira o início do cronômetro.
3. Teste uma sequência incorreta e depois siga o programa. Colete o segundo fragmento e chegue à marca de saída. Confira a memória e o botão da Bilheteria.
4. Volte à Cabine para conferir 03:00, 0/2 e o carrinho na sua posição inicial. Em ambas as épocas, confira a legibilidade das placas, o som e a orientação do jogador.

A leitura do programa e a operação do painel receberam a revisão de pistas da v1.102. Consulte o [roteiro de puzzles e dicas da Cabine](VALIDACAO_8_DICAS_CABINE.md).
