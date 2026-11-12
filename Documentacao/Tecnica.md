# Documentação técnica

## Ambiente

| Item | Configuração |
|---|---|
| Editor | Unity 6000.6.6f1 |
| Plataforma-alvo | Windows x64 |
| Configuração da versão | The Last Section 1.0.0, janela inicial 1280 × 720 |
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
| `Prefabs` | Jogador, projetor, carrinho, poltrona, fragmento e chave |
| `Materials` | Materiais URP de cores sólidas |
| `Fonts` | Liberation Sans e licença SIL OFL 1.1 |
| `Animations` | Controllers Grade e PortaTecnica, com os clips AbrirGrade e AbrirPortaTecnica |
| `Audio` | Trilha Sala Vazia e efeito Troca de Rolo em WAV |
| `Scripts` | Componentes de jogador, cinema e UI |

Na Hierarchy, **Cenário compartilhado** contém geometria e colisões fixas. **Versões do cinema → Passado** contém a chave e o primeiro fragmento. **Presente** contém a porta técnica, o carrinho, a placa, o segundo fragmento e a saída. **Objetos interativos** reúne projetor, grade e estado da partida.

## Componentes e fluxo

| Componente | Entrada ou condição | Efeito |
|---|---|---|
| `FirstPersonController` | Move e Look do mapa Player | Aplica movimento, gravidade e rotação da câmera |
| `PlayerInteraction` | Projetor ou porta técnica na mira e E pressionado | Exibe a ação e chama o `CinemaInteractable` encontrado |
| `CinemaProjector` | Interação válida | Alterna os grupos de época e reproduz o efeito sonoro |
| `KeyPickup` | Jogador entra no trigger da chave | Registra a chave na tentativa e esconde o objeto |
| `TechnicalDoor` | Interação com a chave obtida | Libera a colisão e aciona o Animator da porta |
| `PushRigidbody` | Contato do jogador contra um Rigidbody dinâmico | Aplica força horizontal |
| `CartPressurePlate` | Collider do carrinho configurado entra no trigger | Muda a cor da placa, libera a colisão e aciona o Animator da grade |
| `FilmFragment` | Jogador toca o trigger durante a partida | Registra a coleta e desativa a instância |
| `ExitZone` | Jogador entra no trigger | Solicita vitória ao estado da partida |
| `CinemaRun` | Coleta, saída ou fim do cronômetro | Controla a chave, a pontuação, o tempo e o resultado |
| `CinemaHud` | Estado da partida | Exibe época, objetivo, pontuação, tempo e resultado |
| `SceneFlow` | Clique em Jogar, Tentar novamente ou Voltar ao menu | Carrega a cena correspondente e recria o estado ao reiniciar |

## Edição e manutenção

- Ajuste velocidade, sensibilidade e alcance de interação no prefab **Jogador**.
- Na instância **Projetor**, confira **Present Set**, **Past Set** e **Initial Era**. O AudioSource da troca pertence ao prefab.
- Em **Estado da partida**, edite **Duration Seconds** e use **Required Fragments** de acordo com o número de fragmentos na fase.
- Nas instâncias de **Fragmento de filme**, vincule **Estado da partida**. O trigger usa Rigidbody cinemático para detectar o personagem.
- No prefab **Carrinho de rolos**, ajuste massa e amortecimento. A força por contato fica no prefab **Jogador**.
- Em **Placa de pressão**, confira o carrinho aceito, o Animator, o BoxCollider da grade e a superfície da placa. O clip **Abrir Grade** move o filho **Folha**.
- Na instância **Chave da cabine**, vincule **Estado da partida**. Em **Porta técnica**, confira o Animator, o BoxCollider e o estado da partida.
- Atribua **LiberationSans** no campo **Font** ao criar um texto Unity UI nas cenas. A referência à fonte local é serializada no componente Text.
- Mantenha os `.meta` junto dos assets.

## Keyframes na Unity

Selecione **Porta técnica** ou **Grade do corredor técnico** na Hierarchy. Abra **Window → Animation → Animation** e selecione **AbrirPortaTecnica** ou **AbrirGrade**. A trilha **Folha → Position** tem três keyframes. Os clips usam 60 FPS.

| Clip | Quadros | Altura local da folha |
|---|---|---|
| `AbrirPortaTecnica` | 0, 9 e 39 | 1,15 → 1,35 → 3,57 |
| `AbrirGrade` | 0, 15 e 51 | 1,24 → 1,57 → 3,82 |

O Animator aciona o estado **Abrir** após o evento de jogabilidade. A posição inicial do objeto **Folha** corresponde ao primeiro keyframe.

## Execução e build

Abra `MenuPrincipal` e use **Play**. O [README](../README.md#instalação-e-execução) tem o percurso de teste.

Para compilar, abra **File → Build Profiles**, selecione **Windows** e a arquitetura **Intel 64-bit**. Confira a ordem das cenas com `MenuPrincipal` em primeiro lugar e `CinemaPrototipo` em seguida. Use **Build And Run** e salve em `Builds/Windows/TheLastSection.exe`. Mantenha a pasta de saída completa da Unity e confira o percurso, os áudios e os reinícios no executável.

O projeto-fonte da apresentação inclui `Assets`, `Packages`, `ProjectSettings`, os `.meta`, o README e os três documentos. A pasta de saída da build fica separada do código-fonte.
