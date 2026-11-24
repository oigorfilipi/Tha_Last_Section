# Circulação da Cabine jogável

Verificação de referência da etapa 7 da reestruturação, registrada em 24/11/2026. O mapa verificado é `Assets/TheLastSection/Scenes/CinemaPrototipo.unity`, a primeira fase da campanha.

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
