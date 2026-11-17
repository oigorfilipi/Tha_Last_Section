# Leitura e mecanismos — etapa 2B.2

Em 17/11/2026, a inspeção da Cabine confirmou que porta, grade e tampa contavam com BoxColliders desligados no comando de abertura. Os três colisores agora acompanham o filho `Folha` de cada mecanismo. As dimensões e a posição fechada conferem com a versão anterior. Porta e grade deixam espaço livre para a cápsula em pé ao concluir a subida.

A sequência correta no painel inicia a abertura. O clipe `AbrirCompartimento` chama `RevealFragment` no quadro 35 de 36, quando a borda inferior da tampa já passou da boca do compartimento. Até esse quadro o HUD pede que o jogador aguarde. O gatilho do fragmento já alcança cerca de 0,69 m à frente da base e a coleta ocorre por contato. O evento expõe o grupo de conteúdo. O fragmento coletado continua desativado mesmo que Lia troque de época.

No Depósito, a caixa com **quadrado** combina com a vaga esquerda, e a caixa com **círculo**, com a direita. Cada caixa traz a forma no tampo e na frente. As vagas têm a marca no chão, à frente do ponto de encaixe, visível com a caixa estacionada. O mapa e o objetivo do HUD descrevem as formas. As dez instâncias do prefab `Marcador de carga` usam uma placa escura e um símbolo claro, sem colisão. O encaixe continua associado ao Rigidbody e à vaga definidos no Inspector.

## Verificações executadas

- Compilação isolada de 93 scripts com 349 referências para Editor e Player.
- Leitura estruturada de 11 recursos Unity, incluindo cenas, clip, prefabs, pista e materiais.
- Seis verificações estáticas conferiram vínculos locais, caixas de colisão e deslocamentos das folhas, conexão do painel com o evento, alcance do gatilho, dez marcadores e associação de caixas e vagas. A diferença de luminância das cores-base dos materiais também foi conferida.
- A nova tentativa de executar uma cópia isolada da Unity 6000.6.6f1 ficou bloqueada pelo cliente de licenciamento antes de entrar em Play Mode. A aparência final dos símbolos e o comportamento físico em tempo real aguardam o teste abaixo.

## Roteiro em Play Mode

| Caso | Ação | Resultado esperado |
|---|---|---|
| Cabine · Porta técnica | No Presente, mire de frente na porta a até 3 m. Tente abrir antes de pegar a chave. Obtenha a chave no Passado, retorne e pressione E mantendo W. | A mira encontra a porta antes e depois da troca. Ela fica trancada até usar a chave. A passagem se libera à medida que a folha sobe. |
| Cabine · Grade | Empurre o carrinho até a placa. Encoste na grade enquanto ela sobe. | O relógio começa na placa. A grade bloqueia enquanto ocupa a altura do personagem e libera a passagem ao subir. |
| Cabine · Fragmento final | Leia o programa e resolva Estrela → Círculo → Lua. Aproxime-se pela frente do compartimento em pé. Repita em outra tentativa usando C. | O HUD indica que o compartimento está abrindo. O item aparece no fim e é recolhido por contato, sem entrar no móvel. O contador sobe uma vez. |
| Cabine · Estado após troca | Após abrir a porta e o compartimento, volte ao projetor e alterne Passado → Presente. Use a saída após reunir os dois fragmentos. | As folhas continuam abertas, o fragmento coletado segue ausente e a saída reconhece a conclusão. |
| Depósito · Alcance e leitura | Troque para o Passado e mire no mapa à esquerda da entrada. Pressione E e depois J para reabrir. Leia os marcadores e o objetivo. | O mapa pode ser lido e consultado novamente. As formas distinguem as caixas e vagas mesmo em visualização monocromática. |
| Depósito · Encaixe e reposição | Leve uma caixa à vaga da outra e confira o HUD. Depois use as vagas corretas e alterne para o Presente. Acione a reposição no Passado. | A vaga errada não conta. Os dois encaixes liberam o corredor no Presente e mantêm as marcas presas às caixas. A reposição restaura as posições e o contador. |

Para testar conclusões que gravam progresso, use uma cópia com dados isolados. Os percursos em tempo real das entregas anteriores ficam em [2A](VALIDACAO_2A.md) e [2B.1](VALIDACAO_2B1.md).
