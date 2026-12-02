# The Last Section · NPCs e interações opcionais v1.140

O Passado ganhou oito personagens conversáveis. A projeção, o atendimento, a oficina e a ronda têm gestos e assuntos ligados aos setores onde acontecem. As conversas opcionais são em texto. O depoimento de Marta continua na investigação do Saguão.

## Elenco no Passado

| Fase | Personagem | Comportamento |
|---|---|---|
| Cabine | Helena, projecionista | Alterna entre dois pontos de trabalho e confere a lata. |
| Bilheteria | Inês, bilheteira | Aguarda no guichê e manuseia o canhoto. |
| Manutenção | Raul, técnico | Percorre um trecho perto da oficina e confere a ferramenta. |
| Corredor de Serviço | Davi, segurança | Faz uma ronda curta no posto da chegada e confere as chaves. |
| Sala 2 | Orlando, operador | Circula perto dos equipamentos e confere a objetiva. |
| Saguão e Bomboniere | Nora, espectadora, e Joana, atendente | Nora caminha pela área de espera. Joana alterna entre pontos do balcão. |
| Administração | Samuel, assistente | Circula perto da recepção e consulta o protocolo. |

Cada personagem tem um prefab com Animator, caixa de interação, páginas de conversa e, quando se desloca, um segundo ponto de rotina. A aproximação de Lia pode interromper o deslocamento. Conversar mantém o ator no lugar, volta seu rosto para Lia e aciona o gesto. Encerrar devolve o ator à rotina.

As seis fontes novas em `Arte/Personagens/Elenco` reutilizam o rig da Lia. As variações têm proporções, roupas e acessórios próprios. Orlando usa fones, Raul tem capacete, Joana veste avental, Davi usa quepe, Samuel tem óculos e Nora usa cachecol. Helena e Inês usam suas fontes existentes. Os FBX e os controles de animação editáveis estão no projeto Unity.

## Interações e controles

- **Conversar e examinar.** Mire no personagem, no pôster, na lata ou no documento e pressione **E**. Use **E** para avançar ou **Encerrar** para voltar à exploração. **Esc** abre a pausa e preserva a página atual.
- **Sentar e levantar.** O banco junto às salas do Saguão e a poltrona A04 da Sala 2 têm ponto de encaixe, altura de olhos e saída configuráveis nas duas épocas. Lia acompanha a curva de entrada e o clipe corporal de sentar. Use o mouse para olhar em volta e **E** para levantar. Se uma saída estiver ocupada, a ação procura o ponto de aproximação original.
- **Acender e apagar.** Na Manutenção, a luminária avulsa combina uma fonte de luz local, vidro aceso, som e alavanca animada.
- **Abrir e fechar.** As gavetas de apoio da Bilheteria e da Administração deslizam. A porta do armário de triagem do Depósito gira na dobradiça. O som começa dentro do clipe de movimento.
- **Continuar a campanha.** A coleta, a troca de época e os puzzles usam seus caminhos habituais. As 21 ações ficam disponíveis durante a exploração. A campanha grava as memórias nas descobertas principais.

## Edição no Unity

Os prefabs das dez cenas ficam em `Assets/TheLastSection/Opcionais/Cenas`. Abra o capítulo desejado e selecione o grupo **Presente**, **Passado** ou **Assentos das duas épocas**. O alvo de mira usa um colisor de gatilho ligado ao componente da ação. Nos personagens, o ponto **Estação da rotina** define o outro extremo do trajeto.

Os clipes em `Assets/TheLastSection/Opcionais/Animações` guardam os gestos, o encaixe corporal e os movimentos mecânicos. O prefab **Jogador** tem a referência ao painel e a curva da câmera usada para sentar e levantar. [Cópia de recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-ao-elenco-v1140)


## Blender e Windows

As seis fontes reabriram no Blender com 51 ossos, quatro malhas deformáveis, acessórios e o gesto próprio de cada personagem. Os dois executáveis compilaram as onze cenas na Unity 6000.6.6f1.

| Ensaio por preset | Padrão | Econômica |
|---|---:|---:|
| Conversas opcionais com avanço de página e retorno ao controle | 8 | 8 |
| Exames de pôster, objeto e documento | 7 | 7 |
| Banco e poltrona com encaixe e retorno à passagem | 2 | 2 |
| Gavetas e armário com medida de curso ou ângulo | 3 | 3 |
| Luminária com luz e indicador | 1 | 1 |
| Depoimento original de Marta acionado pela mira | ✓ | ✓ |

O ensaio usou a mira e **E** no executável. A caminhada de Raul e Joana foi medida nos dois presets. As conversas esperaram a retomada para voltar a aceitar comandos. Ao abandonar o Saguão enquanto Lia estava sentada no Passado, o menu abriu com tempo e áudio restaurados. As ações opcionais mantiveram o perfil de ensaio em zero memórias.

## Capturas do Windows

| Cabine | Bomboniere |
|---|---|
| ![Conversa com Helena](NPC140-Helena.png) | ![Conversa com Joana](NPC140-Joana.png) |

| Depoimento da investigação | Assento opcional |
|---|---|
| ![Marta no Saguão](NPC140-Marta.png) | ![Vista sentada na poltrona da Sala 2](NPC140-Poltrona-A04.png) |

| Depósito | Manutenção |
|---|---|
| ![Armário aberto](NPC140-Armário-de-triagem.png) | ![Luminária acesa](NPC140-Luminaria.png) |

## Campanha e reabertura

Duas passagens automatizadas chegaram ao epílogo com **10/10 memórias**, em Padrão sem dicas e em Econômica com dicas. Outro processo reabriu a conclusão e confirmou as dez fases liberadas. O ensaio percorreu os puzzles com comandos e componentes reais e posicionou Lia entre algumas estações. A percepção dos diálogos e o conforto ao sentar integram o polimento presencial. [Estado da campanha](STATUS.md#quanto-falta-na-reestruturação)


## Pacotes locais

- `Builds/TheLastSection-v1.140-Windows.zip` contém o jogo. Extraia e abra **The Last Section.exe**.
- `Builds/TheLastSection-v1.140-Ensaio-Windows.zip` contém **Abrir ensaio.cmd**, com acesso aos dez capítulos em um perfil independente.
- `Builds/TheLastSection-v1.140-Fonte.zip` reúne cenas, animadores, prefabs, documentação e as fontes dos personagens no Blender.

Cada entrada dos ZIPs Windows foi comparada por SHA-256 com a saída da compilação e com o arquivo distribuído.

| Pacote | Arquivos | Bytes | SHA-256 |
|---|---:|---:|---|
| `TheLastSection-v1.140-Windows.zip` | 227 | 60159151 | `fedb0facf9094e51d44b475dd528fd08900640cb77e2fc2f704f863c2ff17afa` |
| `TheLastSection-v1.140-Ensaio-Windows.zip` | 228 | 60195476 | `c08280c50b818fe93ac0738f0ec83ae76880de96c2fcbceb1d418851a302d5c9` |
