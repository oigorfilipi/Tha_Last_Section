# Documentação técnica

## Ambiente

| Item | Configuração |
|---|---|
| Editor | Unity 6000.6.6f1 |
| Plataforma-alvo | Windows |
| Renderização | URP 17.6.0 |
| Entrada | Input System 1.20.0 |
| Interface | Unity UI 2.6.0, Canvas e Text |
| Código | C# |
| Física | CharacterController, BoxCollider e Rigidbody 3D |

As dependências ficam em `Packages/manifest.json` e no arquivo de lock. O mapa `Player` do asset de Input System que já vinha no template fornece os comandos do protótipo. A cena do cinema está selecionada em `ProjectSettings/EditorBuildSettings.asset`.

## Organização

| Local | Uso |
|---|---|
| `Assets/TheLastSection/Scenes` | Cena editável `CinemaPrototipo` |
| `Assets/TheLastSection/Prefabs` | Jogador, projetor, carrinho de rolos e poltrona |
| `Assets/TheLastSection/Materials` | Materiais low poly URP para cenário, iluminação visual e pontos de interesse |
| `Assets/TheLastSection/Scripts` | Componentes de jogador, cinema e UI separados em pastas |
| `Assets/Settings` | Assets de renderização do projeto existente |

Na Hierarchy, o **Cenário compartilhado** contém geometria e colisões fixas. **Versões do cinema** contém os objetos exclusivos de **Presente** e **Passado**. O projetor fica em **Objetos interativos**, junto do carrinho e do marcador da cabine. A UI e a iluminação compartilhada têm grupos próprios.

## Componentes e fluxo

| Componente | Entrada ou condição | Efeito |
|---|---|---|
| `FirstPersonController` | Ações Move e Look do mapa Player | Aplica movimento, gravidade e rotação da câmera do prefab |
| `PlayerInteraction` | Projetor dentro do alcance do raycast e tecla E pressionada | Chama `CinemaProjector.SwitchEra()` |
| `CinemaProjector` | Interação válida | Alterna os dois GameObjects de época e informa a época atual ao HUD |
| `PushRigidbody` | Jogador anda em direção a um Rigidbody dinâmico | Aplica força horizontal, com limite de velocidade na direção do empurrão |
| `BoothCheckpoint` | Collider do jogador entra na área de chegada | Marca a chegada e mostra o indicador visual |
| `PrototypeHud` | Época, estado da chegada e alcance do projetor | Atualiza os textos no Canvas |

## Edição e manutenção

- Abra o prefab **Jogador** para ajustar velocidade, sensibilidade, pivô da câmera e distância de interação.
- Selecione o **Projetor** na cena para editar a época inicial e conferir as referências de Presente e Passado. Essas referências pertencem à instância porque apontam para grupos da cena.
- Edite os obstáculos específicos em **Versões do cinema**. Mantenha o projetor e o espaço onde o jogador interage disponíveis nas duas épocas para evitar sobreposição de colisores na troca.
- Abra o prefab **Carrinho de rolos** para ajustar massa e amortecimento. A força de empurrão fica no prefab **Jogador**.
- Mantenha os arquivos `.meta` junto dos assets ao mover ou versionar o projeto.

## Execução e build

Para executar no Editor, abra `CinemaPrototipo` e clique em **Play**. O [README](../README.md#instalação-e-execução) contém o roteiro de teste. Para gerar uma build, abra **File → Build Profiles**, selecione Windows, confira a cena incluída e use **Build and Run**. Mantenha a pasta completa gerada pela Unity.
