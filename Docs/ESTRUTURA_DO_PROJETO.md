# Estrutura editável do projeto

Etapa 2 da reestruturação, Unity 6000.6.6f1. A leitura passou por 7.379 documentos serializados em 12 cenas e 29 prefabs. Onze cenas entram no build, incluindo o menu. KitCinema serve para inspecionar as quatro peças de cenário.

| Parte do jogo | Onde encontrar e o que editar |
|---|---|
| Cena e épocas | Abra `Assets/TheLastSection/Scenes/CinemaPrototipo.unity`. Na Hierarchy, encontre **Presente**, **Passado**, **Iluminação compartilhada** e **Interface da partida**. Expanda a época da peça para editar posição, materiais e luzes. |
| Jogador, interação e câmera | Abra `Assets/TheLastSection/Prefabs/Jogador.prefab`. O prefab guarda cápsula, PlayerInput, câmera, pivô, corpo Humanoid de Lia e os antebraços e a empunhadura da primeira pessoa. [Modelo e rig de Lia](VALIDACAO_9_LIA.md). Use os ajustes dos componentes no Inspector para revisar alcance, controle e colisão. |
| Mecanismos e puzzles | Projetor, carrinho, caixas, gavetas, lanterna e painel têm prefabs. Porta técnica, grade e compartimento de Helena ficam organizados na cena da Cabine. Inspecione o Animator, o Collider e as referências para a pista ou o objeto do puzzle. |
| Menu e HUD | MenuPrincipal e as fases têm Canvas e painéis na Hierarchy. Configurações, pausa e transição de época têm prefabs reutilizados. As ações dos botões são editáveis no Inspector. Os scripts só atualizam conteúdo e estado dos painéis já existentes. |
| Conteúdo, modelos e som | Procure dados das fases em assets de ScriptableObject e as malhas do kit em `Arte/KitCinema` e em seus prefabs. Em `Assets/TheLastSection/Audio` estão os WAV e o mixer. Ajustes de importação e identidade dos recursos ficam nos respectivos arquivos .meta. |

## Estrutura em uso a partir da v1.143

A cena de entrada é `Assets/Scenes/Menu Principal.unity`. As dez fases estão em `Assets/Scenes/Campanha`. O documento técnico reúne os destinos atuais e o índice das hierarquias. Os caminhos históricos de Assets/TheLastSection nesta e nas outras notas podem ser localizados pelo mapa de migração. [Documento técnico](../Documentacao/Tecnica.md) · [Mapa dos caminhos](../Documentacao/Inventarios/Migracao.tsv)

## O que muda durante o Play Mode

- O projetor alterna a visibilidade dos grupos Presente e Passado que já existem nas cenas. Teste a troca com e sem espaço livre no destino.
- A lanterna e o módulo de manutenção ajustam a relação de seus modelos com a câmera ao iniciar. Os objetos e os modelos estão disponíveis nos arquivos. A produção futura pode usar pontos de encaixe nomeados no prefab de Lia para tornar visível onde cada ferramenta fica na mão.
- O movimento real depende de CharacterController, raycast, Rigidbody e colisão. Os scripts alternam estados, imagens, legendas e painéis conforme a ação. A busca pelos padrões de criação de GameObjects, Instantiate, AddComponent e primitivas nos 95 scripts próprios não encontrou chamadas de construção do cenário ou dos menus em execução.
- A exibição final usa duas câmeras colocadas na cena. As imagens e durações vêm dos dados de A Última Sessão. A inspeção não encontrou PlayableDirector nas cenas ou nos prefabs atuais.

## Convenções para os próximos assets

1. Mantenha na cena grupos fáceis de localizar para geometria compartilhada, Presente, Passado, iluminação, puzzles/interações e interface. O nome do objeto deve indicar a função dentro da sala.
2. Use prefabs para peças repetidas e variants ou overrides de cena quando a variante conservar a função da peça. Use objetos filhos com pivôs claros para folhas, eixos, mãos e suportes de ferramenta.
3. Ao trocar malhas de mecanismos, conserve os nomes e caminhos usados nas curvas ou religue os clips. Confira referências dos scripts, colisão, escala e materiais na cena antes de aplicar a mudança a outras fases.
4. Vincule componentes e pontos de interação pelo Inspector. Configure o comportamento nos scripts e nos dados das fases. Verifique o prefab aberto sem Play Mode e faça uma tentativa completa da mecânica após integrá-lo.

O [inventário de animações](ANIMACOES.md) registra cada clip, o objeto alvo, os eventos e os testes de sincronização.
