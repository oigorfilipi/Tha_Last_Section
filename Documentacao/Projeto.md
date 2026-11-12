# Documento completo do projeto

## Objetivo e escopo

The Last Section é o jogo 3D da equipe para a V2 de Projeto de Jogos Digitais II da UNITRI. O escopo aprovado é uma fase curta com troca de épocas, dois desafios, começo e resultados verificáveis. A entrega acadêmica inclui o projeto Unity inspecionável, o GDD atualizado, créditos e apresentação presencial.

## Etapas

| Data | Versão | Entrega |
|---|---|---|
| 12/11/2026 | `v0.1` | Greybox jogável, primeira pessoa, projetor, teste de física, chegada na cabine e documentos iniciais |
| 19/11/2026 | `v0.2` | Menu e fase, pontuação, cronômetro, estados finais, prefabs, animação e áudio integrados |
| 26/11/2026 | `v0.3` | Dois desafios completos, playtest com outra pessoa, correções priorizadas e teste dos reinícios |
| 03/12/2026 | `v1.0` | Conferência final, apresentação presencial, projeto-fonte e documentação. Build recomendada |

## Histórico e situação

### 12/11/2026 · v0.1

- Criada a cena do cinema no projeto Unity existente com a direção low poly, quatro prefabs e materiais por função.
- Implementados movimento, mira, troca de época, colisões, empurrão no carrinho, zona de chegada e HUD de protótipo.
- Criados README, GDD, documentação técnica e checklist.
- A verificação de execução depende do Play Mode no Editor com a licença disponível. O ambiente isolado de validação não se conectou ao cliente de licenciamento da Unity.

### 12/11/2026 · v0.2

- Integradas as cenas de menu e fase, as duas instâncias do fragmento e o fluxo de coleta, vitória, derrota e reinício.
- O Rigidbody do carrinho passou a participar da progressão, acionando a grade animada. Foram incluídos trilha e efeito sonoro do projetor.
- O ciclo completo de Play Mode deve ser conferido pelo roteiro do README no Editor com a licença disponível.

### 12/11/2026 · v0.2.1

- Após o relato de textos ausentes, os 13 componentes Text das duas cenas foram vinculados a uma fonte local. O arquivo da fonte e sua licença passaram a integrar o projeto.

### 12/11/2026 · v0.3

- Fechado o percurso dos dois desafios. O jogador obtém a chave no passado e volta ao presente para abrir a porta técnica e resolver o desafio do carrinho.
- Incluídos dois Animation Clips com keyframes de posição editáveis na Unity. O tempo inicial passou para três minutos.
- O playtest presencial com outra pessoa e a revisão em Play Mode ficam pendentes de execução no Editor.

## Roteiro de playtest da beta

Peça a uma pessoa que abra o menu e jogue usando as instruções na tela. Anote etapa, ação, resultado esperado e resultado observado. Priorize bloqueios de progressão e falhas de reinício.

| Verificação | Resultado esperado |
|---|---|
| Tentar abrir a porta técnica no presente antes de obter a chave | O caminho continua bloqueado e a mira informa que falta a chave |
| Trocar para o passado e buscar a chave e o fragmento | A cabine fica acessível, a chave é registrada e o HUD mostra 1/2 |
| Voltar ao presente e abrir a porta com E | A porta usa o clip de abertura e permite chegar ao carrinho |
| Empurrar o carrinho até a placa | A placa fica verde e a grade sobe |
| Recolher o segundo fragmento e chegar à saída | O HUD mostra 2/2 e aparece o resultado de vitória |
| Deixar o tempo acabar | Aparece o resultado de derrota |
| Usar Tentar novamente após cada resultado | A tentativa volta ao presente com chave pendente, 0/2, 03:00 e os objetos e obstáculos nas posições iniciais |

A `v1.0` ficará voltada a correções do playtest, validação no Editor e preparação da apresentação.

## Checklist da V2

Cada item corresponde a uma verificação da rubrica. Marque após demonstrar o comportamento no jogo ou no Inspector.

### Mecânicas e C#

- [ ] Movimentar o jogador com os controles informados.
- [ ] Trocar o rolo e liberar o caminho para a cabine.
- [ ] Mostrar uma interação em C# que altera o estado do jogo.
- [ ] Coletar um fragmento, atualizar a pontuação em C# e confirmar que a coleta não pontua duas vezes.

### Física, colisões e prefabs

- [ ] Confirmar que o chão e um obstáculo sólido bloqueiam a passagem.
- [ ] Atravessar um trigger que altera o estado do jogo.
- [ ] Demonstrar o carrinho reagindo fisicamente ao empurrão.
- [ ] Inspecionar pelo menos duas instâncias de um prefab usado no jogo.

### Cenas, interface e resultados

- [ ] Fazer a transição entre menu e fase.
- [ ] Iniciar a partida pelo botão do menu em Canvas.
- [ ] Conferir pontuação e cronômetro atualizando no HUD.
- [ ] Demonstrar os resultados de vitória e derrota.

### Animação, áudio e leitura visual

- [ ] Ouvir a música de fundo durante a fase.
- [ ] Ouvir o efeito sonoro ao trocar o rolo e repetir a ação.
- [ ] Acionar a animação da porta e inspecionar o clip no Animator.
- [ ] Distinguir personagem, obstáculos e objetos interativos durante o percurso.

### Game design e jogabilidade

- [ ] Demonstrar como a troca de época muda a decisão do jogador e localizar a adaptação no GDD.
- [ ] Resolver os dois desafios distintos.
- [ ] Completar uma tentativa sem bloqueios ou erros que interrompam a partida.
- [ ] Reiniciar após vitória e derrota e conferir posição, pontuação e demais estados sem duplicação.

### Materiais e apresentação

- [ ] Abrir o projeto-fonte com `Assets`, `Packages`, `ProjectSettings` e `.meta`.
- [ ] Conferir o GDD atualizado, instruções e créditos com as condições de uso dos recursos externos.
- [ ] Preparar a demonstração presencial com o jogo em execução.
- [ ] Cada integrante localizar e explicar a condição e o efeito das funcionalidades em que trabalhou.

## Ferramentas e referências

- [Versões, dependências e manutenção](Tecnica.md)
- [Escopo criativo e decisões](GDD.md)
- [Critérios de avaliação — UNITRI](https://ead.unitri.edu.br/pluginfile.php/308379/mod_assign/intro/guia_projeto_jogos_3d_unity_v2.html#avaliacao)
