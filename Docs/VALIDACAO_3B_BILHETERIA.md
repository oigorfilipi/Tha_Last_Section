# Validação 3B · Mapa da Bilheteria

O [roteiro da Bilheteria ampliada](VALIDACAO_7_BILHETERIA.md) registra a planta e os testes da v1.94.

## Resultado na v1.56

Dois divisores demarcam a fila antes do projetor. A passadeira termina no atendimento. A travessa e o piso de madeira identificam o **Arquivo da fila B** além dos guichês. Oito placas distinguem as áreas e as pistas. Os nomes das gavetas indicam posição, e os intervalos de assentos continuam no mapa.

A planta, a descoberta e a recompensa constam do [GDD](../Documentacao/GDD.md#percurso-da-bilheteria).

| Verificação | Resultado |
|---|---|
| Cena e prefabs | 504 objetos serializados da cena conferidos. Dois divisores reutilizam um prefab com três BoxColliders cada. Oito placas reaproveitam o prefab da Cabine e ficam separadas por época. |
| Placas | Posição e montagem conferidas. O texto mais largo mediu 337 px em teste de fonte externo à Unity. A área disponível mede 392 × 74 px. |
| Circulação | Na grade de 5 cm, as únicas posições acessíveis perdidas eram ocupadas pelos novos colliders da fila e sua margem de contato. Foram encontrados caminhos pelo centro e pelos dois lados em ambas as épocas. |
| Mira | A inspeção de BoxColliders encontrou pontos alcançáveis a até 3 m do projetor, do canhoto no Presente, do mapa no Passado, das três gavetas e do registro revelado. |
| Código | 93 scripts compilados. Passaram 44 verificações isoladas da Bilheteria e os ensaios de regressão da campanha, incluindo 1.024 combinações de progresso. |
| Play Mode | Pendente. A leitura em movimento, os contatos físicos, a animação da gaveta e o carregamento da próxima fase dependem do Editor. |

## Validação em jogo

Abra **Bilheteria** pelo menu ou pela conclusão da Cabine. Teste a partir de uma tentativa nova e use o [roteiro de lógica](VALIDACAO_2C3_BILHETERIA.md) para concluir e repetir.

| Caso | Como testar e o que esperar |
|---|---|
| Chegada | Caminhe entre os divisores, contorne-os pelos dois lados e mire no projetor. A saída da fila deve permitir escolher qualquer guichê. |
| Orientação por época | No Presente, procure o **Canhoto** no guichê esquerdo. Vá ao Passado e procure o **Mapa da fila B** no guichê direito. Os dois números de guichê e o nome do arquivo devem permanecer visíveis durante as trocas. |
| Arquivo | Passe sob a travessa até o piso de madeira e confira os rótulos **Esquerda**, **Central** e **Direita** no Presente. Consulte **J** para confirmar onde o assento foi arquivado. |
| Conclusão | Tente uma gaveta lateral. Ela deve continuar fechada. Abra a gaveta central, leia o registro de retirada e use **Próxima fase**. A tela deve levar à **Manutenção**. |
| Legibilidade | Confira os rótulos em **Padrão** e **Econômica**, de frente e ao passar pelos guichês. Observe contraste, recorte da fonte e possíveis obstáculos perto da fila. |

A [revisão da Manutenção](VALIDACAO_3C_MANUTENCAO.md) foi autorizada e entregue em v1.57. Os casos da Bilheteria acima continuam pendentes no Editor.
