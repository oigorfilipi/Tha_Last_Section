# Validação 4C · Kit Low-Poly na Bilheteria

A v1.68 integra o kit e o contraste temporal na cena `Assets/TheLastSection/Scenes/Bilheteria.unity`.

| Área | Peças e função |
|---|---|
| Espera | Duas poltronas e um cartaz junto à parede da entrada, nas duas épocas. |
| Guichês | Pórtico entre os balcões e placa **Arquivo da fila B** sobre o coroamento. |
| Arquivo | Rebobinadeira sobre o armário no Presente. Os colisores da peça ficam desativados nessa instância. |
| Épocas | Materiais Toon compartilhados, luzes frias no Presente e o mesmo passe monocromático da Cabine no Passado. |

## Verificações executadas

- A cena passou na leitura estrutural. A comparação confirmou os 70 renderers e os 42 slots de prefabs existentes que receberam materiais Toon, as referências da câmera e a presença do passe monocromático nos dois renderers.
- A simulação em grade de 5 cm encontrou os mesmos caminhos de acesso à fila e ao arquivo nas duas épocas. As áreas ocupadas pelas novas poltronas foram a única perda de espaço alcançável. A mira do projetor, do canhoto, do mapa, das gavetas e do registro passou na simulação.
- Os 95 scripts compilaram para Player e Editor.
- A inspeção confirmou o encaixe depois do ajuste da escala X para `2.18`. Os batentes ficam dentro da projeção dos tampos. A abertura tem cerca de 2,69 m de altura. A placa fica à frente do coroamento e a rebobinadeira está apoiada sobre o armário, fora do movimento da gaveta.

## Play Mode pendente

O Unity em modo de lote apresentou erro de licença no ambiente de desenvolvimento. A confirmação em jogo segue os passos abaixo.

1. Em `Bilheteria`, percorra a fila pelo centro e pelas duas laterais. Confira as poltronas junto à entrada e a leitura da placa **Arquivo da fila B**.
2. No Presente, leia o canhoto no guichê esquerdo. Acione o projetor e confira o mapa no guichê direito do Passado. Compare o Presente azulado e o Passado em preto e branco com os efeitos opcionais ligados e desligados, nas qualidades **Padrão** e **Econômica**.
3. Passe pelo pórtico e volte ao Presente. Confira as placas das gavetas, abra a central e confirme que dá para ler o registro abaixo da rebobinadeira. [Roteiro completo da fase](VALIDACAO_3B_BILHETERIA.md)

A próxima fase prevista da integração é a Manutenção, após a validação da Bilheteria e nova autorização.
