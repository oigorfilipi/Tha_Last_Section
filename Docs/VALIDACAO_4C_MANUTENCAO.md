# Validação 4C · Kit Low-Poly na Manutenção

A v1.69 integra o kit em `Assets/TheLastSection/Scenes/Manutencao.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Passagem de serviço | Pórtico antes da bifurcação, nas duas épocas. | Cerca de 2,74 m sob a verga. A passagem central e as duas laterais ficaram acessíveis na simulação em grade de 5 cm. |
| Bancada no Passado | Rebobinadeira apoiada no tampo, à direita do módulo reserva. | A geometria fica separada da pista e do suporte traseiro da bancada. |
| Parede direita | Cartaz de equipamentos entre duas vigas, nas duas épocas. | A moldura fica no plano interno da parede e abaixo do duto. |
| Contraste temporal | Materiais Toon e luz fria no Presente. Câmera monocromática e foco na bancada no Passado. | 60 MeshRenderers da cena e 32 slots de prefabs passaram na inspeção. A câmera referencia o projetor da cena e o passe está registrado nos dois renderers. |

A simulação confirmou mira a até 3 m para o projetor, o módulo, o diagrama, os quatro comandos e o registro revelado. As oito placas e a ligação do conduíte também passaram na inspeção. Os 95 scripts compilaram para Player e Editor.

## Play Mode pendente

O ambiente de desenvolvimento apresentou erro de licença ao iniciar o Unity em modo de lote. A renderização e o percurso em jogo seguem para confirmação no Editor.

1. Em `Manutencao`, siga a faixa pela passagem central e contorne o pórtico por ambos os lados.
2. Troque para o Passado e examine o **Módulo reserva** e o **Diagrama**. Confira a leitura das pistas em preto e branco e a separação entre a rebobinadeira e o módulo.
3. Volte ao Presente, instale o módulo e ajuste **Cabine → Corredor**. Teste uma combinação errada e depois a correta. Confira o indicador **Linha ativa**, a abertura da tampa e o acesso ao **Registro**.
4. Compare as qualidades **Padrão** e **Econômica**, com efeitos opcionais ligados e desligados. Confirme que **Próxima fase** carrega o Depósito.

O [roteiro do mapa da Manutenção](VALIDACAO_3C_MANUTENCAO.md) detalha as interações. A próxima integração do kit é no Depósito, após nova autorização.
