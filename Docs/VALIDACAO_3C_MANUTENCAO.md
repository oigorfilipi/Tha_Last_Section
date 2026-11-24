# Validação 3C · Mapa da Manutenção

## Resultado na v1.57

As ramificações no piso marcam as áreas da bancada e do diagrama. No Passado, as duas pistas têm rótulos. No Presente, as placas do quadro identificam **Encaixe**, **Origem**, **Destino** e **Teste**. O conduíte alcança a parte de trás do compartimento e a placa **Registro** fica acima da posição final da tampa.

**Linha ativa** aparece com o indicador de energia depois do teste correto. O registro fica disponível perto do fim da animação da tampa. A planta, a descoberta e a recompensa constam do [GDD](../Documentacao/GDD.md#percurso-da-manutenção).

| Verificação | Resultado |
|---|---|
| Cena | 494 objetos serializados conferidos. A inspeção verificou a ligação visual, o cabeçalho acima da tampa e o vínculo de Linha ativa ao indicador de energia. |
| Rótulos | Oito instâncias do prefab Placa de orientação verificadas. O texto mais largo mediu 331 px em teste de fonte externo à Unity, para uma área de 392 × 74 px. |
| Circulação e mira | Os BoxColliders e as áreas alcançáveis em grade de 5 cm coincidiram com a v1.56 nas duas épocas. Há pontos de mira a até 3 m do projetor, das duas pistas, dos quatro comandos e do registro revelado. |
| Código | Os 93 scripts compilaram. Passaram 28 verificações isoladas da Manutenção e a regressão da campanha, incluindo 1.024 combinações de progresso. |
| Play Mode | Pendente. A leitura em movimento, o aparecimento do indicador, a abertura renderizada e a transição ao Depósito dependem do Editor. |

## Validação em jogo

Abra **Manutenção** pelo menu ou pela conclusão da Bilheteria. Os estados do módulo, do teste e da animação podem ser conferidos pelo [roteiro de lógica](VALIDACAO_2C3_MANUTENCAO.md).

| Caso | Como testar e o que esperar |
|---|---|
| Chegada e alternância | Siga a faixa principal até o projetor. Alterne nas duas direções e caminhe pelas ramificações. As marcas de piso ficam nas duas épocas. |
| Pistas | No Passado, procure **Módulo reserva** à esquerda e **Diagrama** à direita. Use **E** e confirme as duas ordens de coleta. |
| Quadro | Leve a peça ao Presente. Identifique os quatro comandos pelas placas. Instale o módulo e teste uma ligação errada. A indicação Linha ativa deve ficar escondida. |
| Ligação de serviço | Ajuste **Cabine → Corredor** e confirme. **Linha ativa** deve aparecer. Siga o conduíte até o **Registro** e confira que a tampa sobe sem encobrir seu rótulo. |
| Conclusão | Leia o registro após a abertura. **Próxima fase** deve carregar o **Depósito**. Em outra tentativa, reinicie para verificar o retorno do módulo e o indicador apagado. |
| Legibilidade | Confira os rótulos em **Padrão** e **Econômica**, de frente e ao passar pelo quadro. |

A revisão seguinte foi registrada no [roteiro do mapa do Depósito](VALIDACAO_3D_DEPOSITO.md).

A v1.95 amplia a planta e valida a circulação e a investigação no [ensaio nativo atualizado](VALIDACAO_7_MANUTENCAO.md).
