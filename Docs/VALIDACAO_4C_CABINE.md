# Validação 4C · Kit Low-Poly na Cabine

A v1.67 aplica as quatro peças em `Assets/TheLastSection/Scenes/CinemaPrototipo.unity`.

| Onde | O que foi integrado | Verificação fora do Editor |
|---|---|---|
| Sala de exibição, nas duas épocas | 12 instâncias de **Poltrona Aurora** nas três fileiras. | Transformações, camada e BoxColliders equivalentes aos da v1.66. |
| Passagem da Cabine no Passado | Pórtico no lugar dos batentes decorativos e placa **Cabine** acima do coroamento, apoiada em um suporte na verga. | Vão estrutural de 2,165 × 2,56 m livre. A placa fica à frente do pórtico para manter a leitura durante a aproximação. Colisores do prefab desativados na instância. |
| Parede esquerda da chegada | Cartaz nas duas épocas, antes dos painéis acústicos. | Limites da malha conferidos em relação à parede, aos painéis e ao teto. |
| Registros no Presente | Rebobinadeira sobre o armário de Helena. | Base apoiada no tampo e volume fora da trajetória da tampa. Colisores do prefab desativados na instância. |

A comparação confirmou a preservação dos objetos de gameplay, luzes, volumes estruturais e eventos de interação. Os 95 scripts compilaram nas configurações Editor e Player. A importação e o Play Mode não foram executados. A tentativa anterior em modo de lote foi interrompida pelo sistema de licenças da Unity.

## Teste no Editor

1. Abra `CinemaPrototipo` e entre em **Play Mode**. Na chegada, localize o cartaz na parede esquerda e percorra os corredores entre as poltronas.
2. Acione o projetor com **E** para ir ao Passado. A placa **Cabine** deve aparecer acima do pórtico. Atravesse em pé e recolha a chave e o fragmento.
3. Volte ao Presente e destranque o **Acesso técnico**. Empurre o carrinho até a placa, siga para a grade e abra o compartimento. Confira o movimento completo da tampa e recolha o fragmento abaixo da rebobinadeira.
4. Compare **Padrão** e **Econômica** com efeitos ativados e desativados. Confira a leitura das pistas e das placas no Presente azulado e no Passado em preto e branco. [Roteiro visual 4A](VALIDACAO_4A_CABINE.md)

O percurso completo, incluindo as interações da Cabine e o acesso à saída, está no [roteiro 3A](VALIDACAO_3A_CABINE.md).
