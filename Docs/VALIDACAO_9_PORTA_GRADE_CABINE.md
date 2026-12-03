# Cabine · Abertura da porta técnica e da grade

Na revisão local de 02/12/2026, a peça móvel da porta técnica passou a se chamar **Porta**. O clipe de abertura aponta para esse nome e mantém as chaves, os 0,90 s de duração e o evento de áudio. O ensaio na Cabine local recolheu a chave no Passado, abriu a porta no Presente e conferiu o vão de 2,42 m e a passagem da cápsula.

A v1.117 revisa as duas folhas verticais do Presente. A porta destranca com a chave da cabine. A placa registra o carrinho, muda de material, abre a grade e inicia os 180 s no mesmo contato.

| Mecanismo | Chaves a 60 fps | Duração | Evento 3D |
|---|---|---:|---:|
| [Porta técnica](../Assets/TheLastSection/Animations/AbrirPortaTecnica.anim) | 0, 4, 12, 27, 43, 54 | 0,90 s | 4 |
| [Grade](../Assets/TheLastSection/Animations/AbrirGradeCabine.anim) | 0, 6, 15, 31, 48, 66 | 1,10 s | 6 |

As curvas em **Folha → Position.y** têm repouso inicial, aceleração contínua e desaceleração antes do fim do curso. Cada folha leva o próprio BoxCollider ao subir. O efeito de áudio 3D é disparado no mesmo quadro em que a folha começa a sair do repouso. A Cabine usa [GradeCabine.overrideController](../Assets/TheLastSection/Animations/GradeCabine.overrideController), e o Corredor de Serviço usa **Grade** com o clipe de 0,85 s.

O objetivo do HUD mostra **Porta técnica abrindo** ou **Grade do corredor subindo** enquanto a borda inferior do BoxCollider estiver abaixo de **1,82 m**. Essa referência inclui a altura de 1,78 m da cápsula em pé e uma margem de 4 cm. A passagem é determinada pela física da cápsula e da folha. O painel responde ao estado do puzzle e à mira.

[Prévia da grade durante a subida](Cabine_Grade_Subindo.png)

## Verificação na Unity

- A inspeção amostrou os dois clipes a intervalos de 1/240 s e conferiu a subida monotônica, as cotas finais e os eventos. O teste geométrico cobriu as duas épocas, o trajeto entre mecanismos e os **1,90 m** nominais do carrinho até a placa.
- Em Play Mode, a porta recusou a ação sem chave. A cápsula bateu nas duas folhas durante a subida e atravessou em pé após a liberação. O HUD mudou na amostra de **0,533 s** para a porta, com **1,867 m** de vão, e de **0,633 s** para a grade, com **1,832 m**.
- O teste conferiu os dois AudioSources tocando durante a subida. **Esc** congelou a pose e suspendeu o áudio. Durante a abertura da grade, o relógio também parou. A troca de época preservou a pose e o estado do Animator e retomou o movimento ao voltar ao Presente.
- O carrinho acionou a placa por contato físico. A cápsula sozinha deixou a placa inativa. Reabrir a fase restaurou as folhas fechadas, **03:00** e **0/2**.
- Com e sem dicas, os dois percursos completos chegaram ao epílogo com **Memórias 10/10**. Também passaram o painel e a saída da Cabine e a grade original do Corredor de Serviço.

## Build Windows

A build Windows x64 empacotou **11 cenas**, com **zero erros** e **128.463.286 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Abra a Cabine, tente acionar a porta sem chave e vá ao Passado. Recolha a chave e o fragmento, leia o programa e volte ao Presente.
2. Use a chave, mantenha **W** ao se aproximar da folha e atravesse após ganhar espaço. Pause durante a subida e retome. Confira se o efeito começa junto ao movimento.
3. Contorne o carrinho pela direita e empurre até a placa. Confira o relógio iniciando enquanto a grade sobe, atravesse e conclua a sequência do painel.
4. Reinicie para conferir os dois vãos fechados, **03:00** e **0/2**. A escuta e o controle com teclado e mouse no executável seguem para conferência manual.
