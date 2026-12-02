# The Last Section · Segredos, relíquias e conquistas v1.141.1

O Cine Aurora tem **12 descobertas opcionais** e **14 conquistas**. Use **E** ao mirar para examinar ou recolher. No menu principal, abra **Conquistas** e selecione **Coleção** ou pressione **Tab**. **Page Up** e **Page Down** mudam de página. O catálogo revela o nome e a imagem depois da descoberta. As pistas ficam nos ambientes e nas mudanças de época.

## Coleção

| Relíquias | Documentos | Referências cinematográficas |
|---|---|---|
| Ficha de cortesia, carimbo de sessão, agulha de alinhamento, placa de inventário, anel da objetiva e lata do prólogo | Bilhete da oficina, caderno de remessas e carta ao acervo | O trem das onze, Janela das 22h e Ensaios do Aurora |

O bilhete da oficina indica onde a equipe deixou a peça de reserva. O caderno do Presente registra a ordem das rodas de um compartimento no Passado do Depósito. A lanterna revela o anel da objetiva da Sala 2 quando o feixe alcança a peça. Os cartões cinematográficos foram criados para o Aurora.

## Conquistas

As cinco conquistas anteriores preservam a ordem e o progresso. A ficha de cortesia encontrada em versões anteriores já aparece na Coleção.

| Nova conquista | Condição |
|---|---|
| Primeira Sessão | Iniciar uma campanha pelo botão Novo Jogo. |
| O Investigador | Ler os três documentos secretos. |
| Luz na Escuridão | Seguir as marcas com a lanterna e ler o registro do Corredor de Serviço. |
| Cinéfilo | Examinar as três referências cinematográficas. |
| Relicário | Reunir as seis relíquias. |
| Curioso Demais | Abrir o compartimento de remessas do Depósito. Fica oculta até a descoberta. |
| Hora do Intervalo | Concluir o movimento para sentar no banco ou na poltrona. |
| Mente Brilhante | Concluir o puzzle de uma fase sem abrir as dicas naquela tentativa. |
| Entre Dois Tempos | Concluir o puzzle de uma fase depois de alternar a época nessa tentativa. |

Cada leitura ou coleta conta uma vez. Novo Jogo reinicia as memórias e preserva a Coleção e as conquistas. A migração dos marcos da campanha usa as memórias já gravadas. O jogo registra as condições de dica, época, luz e assento a partir da ação em jogo. Os avisos usam o Animator e os keyframes existentes, entram em fila e acompanham a pausa.

## Edição no Unity e no Blender

- As definições editáveis ficam em `Assets/TheLastSection/Segredos/Definições`. Os índices do menu estão em `Resources/Conquistas.asset` e `Resources/Colecao.asset`. Mantenha os IDs ao alterar descrições, ícones, posições ou títulos.
- Cada fase com novos segredos tem um prefab em `Assets/TheLastSection/Segredos/Cenas`. O componente **StoryProps** ativa o grupo da época. Os prefabs das cinco novas relíquias ficam em **Relíquias** e referenciam os FBX da pasta **Arte**.
- O compartimento usa três **SecretDial**, o componente **SecretCache** e um clipe nativo. O evento **FinishOpening** libera a placa quando a tampa já saiu da abertura.
- Os cinco arquivos `.blend` editáveis e o gerador estão em `Arte/Segredos/Relicario`. A [cópia de recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-à-coleção-v1141) preserva o estado da v1.140.

<details>
<summary>Roteiro de descoberta com spoilers</summary>

| Fase | Época | Descoberta |
|---|---|---|
| Cabine | Presente | O trem das onze, na parede esquerda do hall. |
| Bilheteria | Passado | Carimbo de sessão, no apoio junto à parede esquerda do atendimento. |
| Manutenção | Passado e Presente | Bilhete da oficina e agulha de alinhamento. A prateleira baixa fica no lado esquerdo. |
| Depósito | Presente e Passado | Caderno e compartimento na parede esquerda. Da esquerda para a direita, use **2, 1, 3**. |
| Sala 2 | Presente | Aponte a lanterna para a prateleira baixa na parede direita do acesso. |
| Saguão | Presente e Passado | Programa Janela das 22h no lado direito da circulação e ficha de cortesia atrás da Bomboniere. |
| Arquivo Fechado | Passado e Presente | Carta ao acervo e lata do prólogo. A lata fica no apoio do lado esquerdo da entrada. |
| A Última Sessão | Passado | Ensaios do Aurora, na parede esquerda do acesso. |

</details>


## Validação

Os cinco arquivos Blender reabriram com 36 malhas ao todo, materiais e câmera de renderização. Os FBX importaram na escala de 13 a 22 cm de largura.

| Ensaio Windows com mira e E | Padrão | Econômica |
|---|---:|---:|
| Relíquias recolhidas | 6/6 | 6/6 |
| Documentos abertos | 3/3 | 3/3 |
| Referências examinadas | 3/3 | 3/3 |
| Recusa de código e liberação após o clipe | ✓ | ✓ |
| Anel oculto sem feixe e atrás de um anteparo | ✓ | ✓ |
| Coleção e conquistas paginadas | ✓ | ✓ |

O aviso animado apareceu depois da leitura, congelou na pausa e se recolheu ao retomar. A releitura do bilhete conservou a contagem. Outro processo conferiu as doze descobertas e preservou a coleção depois de Novo Jogo. A migração recuperou a ficha sem repetir o aviso.

No Play Mode, a campanha terminou com **10/10 memórias** nas rotas com e sem dicas. O teste confirmou a vitória após troca de época, a diferença entre as tentativas com e sem dicas e a conquista da lanterna depois da saída lateral. O perfil reaberto conservou as fases desbloqueadas e o epílogo. O percurso automatizado usou os componentes do jogo e posicionou Lia entre estações. A facilidade de encontrar os segredos em uma partida humana integra o polimento presencial.

A revisão v1.141.1 fecha a interface opcional com segurança quando a cena descarrega. O ensaio voltou ao menu enquanto Lia estava sentada no Passado. O mesmo executável repetiu os dois percursos de coleta e a reabertura da coleção.

### Capturas

| Coleção | Conquista |
|---|---|
| ![Coleção com o anel da objetiva](Segredos141-Colecao.png) | ![Relicário e progresso](Segredos141-Conquistas.png) |

| Compartimento | Lanterna |
|---|---|
| ![Rodas com a combinação selecionada](Segredos141-Compartimento.png) | ![Anel no feixe da lanterna](Segredos141-Anel.png) |

## Pacotes locais

- `Builds/TheLastSection-v1.141.1-Windows.zip` contém o jogo. Extraia e abra **The Last Section.exe**.
- `Builds/TheLastSection-v1.141.1-Ensaio-Windows.zip` inclui o atalho **Abrir ensaio.cmd**, com seleção das dez fases em um perfil independente.
- `Builds/TheLastSection-v1.141.1-Fonte.zip` reúne o projeto Unity, a documentação e as fontes Blender.

Os dois executáveis compilam as onze cenas. A comparação SHA-256 confere cada entrada Windows com a compilação e cada entrada da fonte com o projeto local.
