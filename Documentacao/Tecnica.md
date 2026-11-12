# Documentação técnica

## Ambiente

| Item | Configuração |
|---|---|
| Editor | Unity 6000.6.6f1 |
| Plataforma-alvo | Windows |
| Renderização | URP 17.6.0 |
| Entrada | Input System 1.20.0 |
| Interface | Unity UI 2.6.0, Canvas, EventSystem e Input System UI Input Module |
| Código | C# |
| Física | CharacterController, BoxCollider e Rigidbody 3D |

As dependências ficam em `Packages/manifest.json` e no arquivo de lock. O mapa `Player` do template fornece os controles. `ProjectSettings/EditorBuildSettings.asset` registra `MenuPrincipal` como cena inicial e `CinemaPrototipo` como fase.

## Organização

| Local em `Assets/TheLastSection` | Uso |
|---|---|
| `Scenes` | Menu e fase editáveis |
| `Prefabs` | Jogador, projetor, carrinho, poltrona e fragmento |
| `Materials` | Materiais URP de cores sólidas |
| `Fonts` | Liberation Sans e licença SIL OFL 1.1 |
| `Animations` | Controller Grade e clip Abrir Grade |
| `Audio` | Trilha Sala Vazia e efeito Troca de Rolo em WAV |
| `Scripts` | Componentes de jogador, cinema e UI |

Na Hierarchy, **Cenário compartilhado** contém geometria e colisões fixas. **Versões do cinema** contém os grupos **Presente** e **Passado**. **Objetos interativos** reúne projetor, carrinho, fragmentos, grade, placa, saída e estado da partida. A interface e a trilha têm grupos próprios.

## Componentes e fluxo

| Componente | Entrada ou condição | Efeito |
|---|---|---|
| `FirstPersonController` | Move e Look do mapa Player | Aplica movimento, gravidade e rotação da câmera |
| `PlayerInteraction` | Projetor no alcance da mira e E pressionado | Solicita troca de época |
| `CinemaProjector` | Interação válida | Alterna os grupos de época e reproduz o efeito sonoro |
| `PushRigidbody` | Contato do jogador contra um Rigidbody dinâmico | Aplica força horizontal |
| `CartPressurePlate` | Collider do carrinho configurado entra no trigger | Muda a cor da placa, libera a colisão e aciona o Animator da grade |
| `FilmFragment` | Jogador toca o trigger durante a partida | Registra a coleta e desativa a instância |
| `ExitZone` | Jogador entra no trigger | Solicita vitória ao estado da partida |
| `CinemaRun` | Coleta, saída ou fim do cronômetro | Controla pontuação, tempo e resultado |
| `CinemaHud` | Estado da partida | Exibe época, objetivo, pontuação, tempo e resultado |
| `SceneFlow` | Clique em Jogar, Tentar novamente ou Voltar ao menu | Carrega a cena correspondente e recria o estado ao reiniciar |

## Edição e manutenção

- Ajuste velocidade, sensibilidade e alcance de interação no prefab **Jogador**.
- Na instância **Projetor**, confira **Present Set**, **Past Set** e **Initial Era**. O AudioSource da troca pertence ao prefab.
- Em **Estado da partida**, edite **Duration Seconds** e use **Required Fragments** de acordo com o número de fragmentos na fase.
- Nas instâncias de **Fragmento de filme**, vincule **Estado da partida**. O trigger usa Rigidbody cinemático para detectar o personagem.
- No prefab **Carrinho de rolos**, ajuste massa e amortecimento. A força por contato fica no prefab **Jogador**.
- Em **Placa de pressão**, confira o carrinho aceito, o Animator, o BoxCollider da grade e a superfície da placa. O clip **Abrir Grade** move o filho **Folha**.
- Atribua **LiberationSans** no campo **Font** ao criar um texto Unity UI nas cenas. A referência à fonte local é serializada no componente Text.
- Mantenha os `.meta` junto dos assets.

## Execução e build

Abra `MenuPrincipal` e use **Play**. O [README](../README.md#instalação-e-execução) tem o percurso de teste. Para gerar uma build, abra **File → Build Profiles**, selecione Windows, confira as duas cenas e use **Build and Run**. Preserve a pasta de saída completa da Unity.
